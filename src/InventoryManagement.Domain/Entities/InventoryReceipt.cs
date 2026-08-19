using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Domain.Entities;

public class InventoryReceipt
{
    private readonly List<InventoryReceiptItem> _items = new();

    public int Id { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public DateTime DocumentDate { get; set; }
    public DocumentType DocumentType { get; set; }
    public DocumentStatus Status { get; set; }
    public int SupplierId { get; set; }
    public int WarehouseId { get; set; }
    public int CurrencyId { get; set; }
    public decimal ExchangeRate { get; set; }
    public string? ReferenceNumber { get; set; }
    public string? Notes { get; set; }
    public int? AccountId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public IReadOnlyList<InventoryReceiptItem> Items => _items.AsReadOnly();

    public decimal SubTotal => Items.Sum(i => i.GrossTotal);
    public decimal DiscountTotal => Items.Sum(i => i.Discount);
    public decimal TaxTotal => Items.Sum(i => i.Tax);
    public decimal GrandTotal => SubTotal - DiscountTotal + TaxTotal;
    public int TotalQuantity => (int)Items.Sum(i => i.Quantity);

    public static InventoryReceipt Create(
        string documentNumber,
        DateTime documentDate,
        DocumentType documentType,
        int supplierId,
        int warehouseId,
        int currencyId,
        decimal exchangeRate,
        string? referenceNumber,
        string? notes,
        int? accountId)
    {
        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentException("رقم السند مطلوب");

        if (warehouseId <= 0)
            throw new ArgumentException("يجب اختيار المخزن");

        if (currencyId <= 0)
            throw new ArgumentException("يجب اختيار العملة");

        if (exchangeRate <= 0)
            throw new ArgumentException("سعر الصرف يجب أن يكون أكبر من صفر");

        var receipt = new InventoryReceipt
        {
            DocumentNumber = documentNumber,
            DocumentDate = documentDate,
            DocumentType = documentType,
            Status = DocumentStatus.Draft,
            SupplierId = supplierId,
            WarehouseId = warehouseId,
            CurrencyId = currencyId,
            ExchangeRate = exchangeRate,
            ReferenceNumber = referenceNumber,
            Notes = notes,
            AccountId = accountId,
            CreatedAt = DateTime.UtcNow
        };

        return receipt;
    }

    public void AddItem(InventoryReceiptItem item)
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException("لا يمكن إضافة أصناف لسند غير مسودة");

        _items.Add(item);
    }

    public void RemoveItem(int itemId)
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException("لا يمكن حذف أصناف من سند غير مسودة");

        var item = _items.FirstOrDefault(i => i.Id == itemId);
        if (item != null)
            _items.Remove(item);
    }

    public void UpdateHeader(
        int supplierId,
        int warehouseId,
        int currencyId,
        decimal exchangeRate,
        string? referenceNumber,
        string? notes,
        int? accountId)
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException("لا يمكن تعديل سند غير مسودة");

        if (warehouseId <= 0)
            throw new ArgumentException("يجب اختيار المخزن");

        if (currencyId <= 0)
            throw new ArgumentException("يجب اختيار العملة");

        if (exchangeRate <= 0)
            throw new ArgumentException("سعر الصرف يجب أن يكون أكبر من صفر");

        SupplierId = supplierId;
        WarehouseId = warehouseId;
        CurrencyId = currencyId;
        ExchangeRate = exchangeRate;
        ReferenceNumber = referenceNumber;
        Notes = notes;
        AccountId = accountId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Post()
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException("لا يمكن ترحيل سند غير مسودة");

        if (!Items.Any())
            throw new InvalidOperationException("لا يمكن ترحيل سند بدون أصناف");

        Status = DocumentStatus.Posted;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (Status == DocumentStatus.Cancelled)
            throw new InvalidOperationException("السند ملغى بالفعل");

        if (Status == DocumentStatus.Posted)
            throw new InvalidOperationException("لا يمكن إلغاء سند مرحل");

        Status = DocumentStatus.Cancelled;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Delete()
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException("لا يمكن حذف سند غير مسودة");
    }

    public bool CanEdit => Status == DocumentStatus.Draft;
    public bool CanDelete => Status == DocumentStatus.Draft;
    public bool CanPost => Status == DocumentStatus.Draft && Items.Any();
    public bool CanCancel => Status == DocumentStatus.Draft;

    public void SetItems(IEnumerable<InventoryReceiptItem> items)
    {
        _items.Clear();
        _items.AddRange(items);
    }
}
