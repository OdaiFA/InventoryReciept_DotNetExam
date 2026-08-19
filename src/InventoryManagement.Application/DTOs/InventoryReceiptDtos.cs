using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.DTOs;

public class InventoryReceiptDto
{
    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; }
    public DocumentType DocumentType { get; set; }
    public DocumentStatus Status { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int WarehouseId { get; set; }
    public string WarehouseName { get; set; } = string.Empty;
    public int CurrencyId { get; set; }
    public string CurrencyCode { get; set; } = string.Empty;
    public decimal ExchangeRate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public int? AccountId { get; set; }
    public string? AccountName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<InventoryReceiptItemDto> Items { get; set; } = new();
    public decimal SubTotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal GrandTotal { get; set; }
    public int TotalQuantity { get; set; }

    public bool CanEdit => Status == DocumentStatus.Draft;
    public bool CanDelete => Status == DocumentStatus.Draft;
    public bool CanPost => Status == DocumentStatus.Draft && Items.Any();
    public bool CanCancel => Status == DocumentStatus.Draft;
}

public class InventoryReceiptItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public int UnitId { get; set; }
    public string UnitName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
    public decimal GrossTotal { get; set; }
    public decimal NetTotal { get; set; }
}

public class CreateInventoryReceiptCommand
{
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; } = DateTime.Today;
    public DocumentType DocumentType { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public int CurrencyId { get; set; }
    public decimal ExchangeRate { get; set; } = 1;
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public int? AccountId { get; set; }
    public List<CreateInventoryReceiptItemCommand> Items { get; set; } = new();
}

public class CreateInventoryReceiptItemCommand
{
    public int ProductId { get; set; }
    public int UnitId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }
}

public class UpdateInventoryReceiptCommand
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public int CurrencyId { get; set; }
    public decimal ExchangeRate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public int? AccountId { get; set; }
    public List<CreateInventoryReceiptItemCommand> Items { get; set; } = new();
}

public class ReceiptListQuery
{
    public string? SearchTerm { get; set; }
    public DocumentStatus? Status { get; set; }
    public int? SupplierId { get; set; }
    public int? WarehouseId { get; set; }
    public int? CurrencyId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string SortBy { get; set; } = "DocumentDate";
    public bool SortDescending { get; set; } = true;
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class PaginatedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
