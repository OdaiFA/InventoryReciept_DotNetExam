using InventoryManagement.Application.DTOs;
using InventoryManagement.Application.Interfaces;
using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using InventoryManagement.Infrastructure.FakeData;

namespace InventoryManagement.Infrastructure.Services;

public class FakeReferenceDataService : IReferenceDataService
{
    public Task<List<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = FakeProducts.GetAll();
        var units = FakeUnits.GetAll();

        var result = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Code = p.Code,
            Name = p.Name,
            UnitId = p.UnitId,
            UnitName = units.FirstOrDefault(u => u.Id == p.UnitId)?.Name ?? string.Empty
        }).ToList();

        return Task.FromResult(result);
    }

    public Task<List<UnitDto>> GetUnitsAsync(CancellationToken cancellationToken = default)
    {
        var units = FakeUnits.GetAll().Select(u => new UnitDto
        {
            Id = u.Id,
            Name = u.Name
        }).ToList();

        return Task.FromResult(units);
    }

    public Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken cancellationToken = default)
    {
        var suppliers = FakeSuppliers.GetAll().Select(s => new SupplierDto
        {
            Id = s.Id,
            Code = s.Code,
            Name = s.Name
        }).ToList();

        return Task.FromResult(suppliers);
    }

    public Task<List<WarehouseDto>> GetWarehousesAsync(CancellationToken cancellationToken = default)
    {
        var warehouses = FakeWarehouses.GetAll().Select(w => new WarehouseDto
        {
            Id = w.Id,
            Name = w.Name
        }).ToList();

        return Task.FromResult(warehouses);
    }

    public Task<List<CurrencyDto>> GetCurrenciesAsync(CancellationToken cancellationToken = default)
    {
        var currencies = FakeCurrencies.GetAll().Select(c => new CurrencyDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Symbol = c.Symbol
        }).ToList();

        return Task.FromResult(currencies);
    }

    public Task<List<AccountDto>> GetAccountsAsync(CancellationToken cancellationToken = default)
    {
        var accounts = FakeAccounts.GetAll().Select(a => new AccountDto
        {
            Id = a.Id,
            Code = a.Code,
            Name = a.Name
        }).ToList();

        return Task.FromResult(accounts);
    }
}
