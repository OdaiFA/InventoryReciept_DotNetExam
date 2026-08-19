using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.FakeData;

namespace InventoryManagement.Infrastructure.Services;

public class FakeInventoryReceiptService : IInventoryReceiptService
{
    private readonly List<InventoryReceipt> _receipts;
    private readonly IReferenceDataService _referenceDataService;
    private int _nextId;

    public FakeInventoryReceiptService(IReferenceDataService referenceDataService)
    {
        _referenceDataService = referenceDataService;
        _receipts = FakeInventoryReceipts.GetAll();
        _nextId = _receipts.Count + 1;
    }

    public async Task<InventoryReceiptDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var receipt = _receipts.FirstOrDefault(r => r.Id == id);
        if (receipt == null) return null;

        return await MapToDtoAsync(receipt, cancellationToken);
    }

    public async Task<PaginatedResult<InventoryReceiptDto>> GetListAsync(
        ReceiptListQuery query, CancellationToken cancellationToken = default)
    {
        var queryable = _receipts.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var search = query.SearchTerm.Trim().ToLower();
            queryable = queryable.Where(r =>
                r.DocumentNumber.ToLower().Contains(search) ||
                r.ReferenceNumber != null && r.ReferenceNumber.ToLower().Contains(search));
        }

        if (query.Status.HasValue)
            queryable = queryable.Where(r => r.Status == query.Status.Value);

        if (query.SupplierId.HasValue)
            queryable = queryable.Where(r => r.SupplierId == query.SupplierId.Value);

        if (query.WarehouseId.HasValue)
            queryable = queryable.Where(r => r.WarehouseId == query.WarehouseId.Value);

        if (query.CurrencyId.HasValue)
            queryable = queryable.Where(r => r.CurrencyId == query.CurrencyId.Value);

        if (query.DateFrom.HasValue)
            queryable = queryable.Where(r => r.DocumentDate >= query.DateFrom.Value);

        if (query.DateTo.HasValue)
            queryable = queryable.Where(r => r.DocumentDate <= query.DateTo.Value);

        queryable = query.SortBy.ToLower() switch
        {
            "documentnumber" => query.SortDescending
                ? queryable.OrderByDescending(r => r.DocumentNumber)
                : queryable.OrderBy(r => r.DocumentNumber),
            "supplier" => query.SortDescending
                ? queryable.OrderByDescending(r => r.SupplierId)
                : queryable.OrderBy(r => r.SupplierId),
            "grandtotal" => query.SortDescending
                ? queryable.OrderByDescending(r => r.GrandTotal)
                : queryable.OrderBy(r => r.GrandTotal),
            "status" => query.SortDescending
                ? queryable.OrderByDescending(r => r.Status)
                : queryable.OrderBy(r => r.Status),
            _ => query.SortDescending
                ? queryable.OrderByDescending(r => r.DocumentDate)
                : queryable.OrderBy(r => r.DocumentDate)
        };

        var totalCount = queryable.Count();
        var items = queryable
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var dtos = new List<InventoryReceiptDto>();
        foreach (var item in items)
        {
            dtos.Add(await MapToDtoAsync(item, cancellationToken));
        }

        return new PaginatedResult<InventoryReceiptDto>
        {
            Items = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<InventoryReceiptDto> CreateAsync(
        CreateInventoryReceiptCommand command, CancellationToken cancellationToken = default)
    {
        var receipt = InventoryReceipt.Create(
            command.DocumentNumber,
            command.DocumentDate,
            command.DocumentType,
            command.SupplierId,
            command.WarehouseId,
            command.CurrencyId,
            command.ExchangeRate,
            command.ReferenceNumber,
            command.Notes,
            command.AccountId);

        receipt.Id = _nextId++;
        receipt.DocumentNumber = command.DocumentNumber;

        var itemId = 1;
        foreach (var itemCommand in command.Items)
        {
            var item = InventoryReceiptItem.Create(
                itemCommand.ProductId,
                itemCommand.UnitId,
                itemCommand.Quantity,
                itemCommand.UnitCost,
                itemCommand.Discount,
                itemCommand.Tax);
            item.Id = itemId++;
            item.InventoryReceiptId = receipt.Id;
            receipt.AddItem(item);
        }

        _receipts.Add(receipt);

        return await MapToDtoAsync(receipt, cancellationToken);
    }

    public async Task<InventoryReceiptDto> UpdateAsync(
        UpdateInventoryReceiptCommand command, CancellationToken cancellationToken = default)
    {
        var receipt = _receipts.FirstOrDefault(r => r.Id == command.Id)
            ?? throw new InvalidOperationException("السند غير موجود");

        receipt.UpdateHeader(
            command.SupplierId,
            command.WarehouseId,
            command.CurrencyId,
            command.ExchangeRate,
            command.ReferenceNumber,
            command.Notes,
            command.AccountId);

        var newItems = new List<InventoryReceiptItem>();
        var itemId = 1;
        foreach (var itemCommand in command.Items)
        {
            var item = InventoryReceiptItem.Create(
                itemCommand.ProductId,
                itemCommand.UnitId,
                itemCommand.Quantity,
                itemCommand.UnitCost,
                itemCommand.Discount,
                itemCommand.Tax);
            item.Id = itemId++;
            item.InventoryReceiptId = receipt.Id;
            newItems.Add(item);
        }

        receipt.SetItems(newItems);

        return await MapToDtoAsync(receipt, cancellationToken);
    }

    public Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var receipt = _receipts.FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException("السند غير موجود");

        receipt.Delete();
        _receipts.Remove(receipt);

        return Task.CompletedTask;
    }

    public async Task<InventoryReceiptDto> PostAsync(int id, CancellationToken cancellationToken = default)
    {
        var receipt = _receipts.FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException("السند غير موجود");

        receipt.Post();

        return await MapToDtoAsync(receipt, cancellationToken);
    }

    public async Task<InventoryReceiptDto> CancelAsync(int id, CancellationToken cancellationToken = default)
    {
        var receipt = _receipts.FirstOrDefault(r => r.Id == id)
            ?? throw new InvalidOperationException("السند غير موجود");

        receipt.Cancel();

        return await MapToDtoAsync(receipt, cancellationToken);
    }

    public Task<string> GetNextDocumentNumberAsync(CancellationToken cancellationToken = default)
    {
        var maxNumber = _receipts
            .Where(r => r.DocumentNumber.StartsWith("RCV-"))
            .Select(r =>
            {
                var parts = r.DocumentNumber.Split('-');
                return int.TryParse(parts.Last(), out var num) ? num : 0;
            })
            .DefaultIfEmpty(0)
            .Max();

        var nextNumber = maxNumber + 1;
        var year = DateTime.Now.Year;
        return Task.FromResult($"RCV-{year}-{nextNumber:D3}");
    }

    private async Task<InventoryReceiptDto> MapToDtoAsync(
        InventoryReceipt receipt, CancellationToken cancellationToken)
    {
        var suppliers = await _referenceDataService.GetSuppliersAsync(cancellationToken);
        var warehouses = await _referenceDataService.GetWarehousesAsync(cancellationToken);
        var currencies = await _referenceDataService.GetCurrenciesAsync(cancellationToken);
        var products = await _referenceDataService.GetProductsAsync(cancellationToken);
        var units = await _referenceDataService.GetUnitsAsync(cancellationToken);
        var accounts = await _referenceDataService.GetAccountsAsync(cancellationToken);

        return new InventoryReceiptDto
        {
            Id = receipt.Id,
            DocumentNumber = receipt.DocumentNumber,
            DocumentDate = receipt.DocumentDate,
            DocumentType = receipt.DocumentType,
            Status = receipt.Status,
            SupplierId = receipt.SupplierId,
            SupplierName = suppliers.FirstOrDefault(s => s.Id == receipt.SupplierId)?.Name ?? string.Empty,
            WarehouseId = receipt.WarehouseId,
            WarehouseName = warehouses.FirstOrDefault(w => w.Id == receipt.WarehouseId)?.Name ?? string.Empty,
            CurrencyId = receipt.CurrencyId,
            CurrencyCode = currencies.FirstOrDefault(c => c.Id == receipt.CurrencyId)?.Code ?? string.Empty,
            ExchangeRate = receipt.ExchangeRate,
            ReferenceNumber = receipt.ReferenceNumber,
            Notes = receipt.Notes,
            AccountId = receipt.AccountId,
            AccountName = accounts.FirstOrDefault(a => a.Id == receipt.AccountId)?.Name,
            CreatedAt = receipt.CreatedAt,
            UpdatedAt = receipt.UpdatedAt,
            SubTotal = receipt.SubTotal,
            DiscountTotal = receipt.DiscountTotal,
            TaxTotal = receipt.TaxTotal,
            GrandTotal = receipt.GrandTotal,
            TotalQuantity = receipt.TotalQuantity,
            Items = receipt.Items.Select(i => new InventoryReceiptItemDto
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductCode = products.FirstOrDefault(p => p.Id == i.ProductId)?.Code ?? string.Empty,
                ProductName = products.FirstOrDefault(p => p.Id == i.ProductId)?.Name ?? string.Empty,
                UnitId = i.UnitId,
                UnitName = units.FirstOrDefault(u => u.Id == i.UnitId)?.Name ?? string.Empty,
                Quantity = i.Quantity,
                UnitCost = i.UnitCost,
                Discount = i.Discount,
                Tax = i.Tax,
                GrossTotal = i.GrossTotal,
                NetTotal = i.NetTotal
            }).ToList()
        };
    }
}
