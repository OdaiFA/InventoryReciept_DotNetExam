using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeInventoryReceipts
{
    public static List<InventoryReceipt> GetAll()
    {
        var receipts = new List<InventoryReceipt>();

        receipts.Add(CreateReceipt(1, "RCV-2026-001", new DateTime(2026, 1, 15), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 1, 1, 2, 1, "REF-001", "مشتريات يناير", null,
            new DateTime(2026, 1, 15), new DateTime(2026, 1, 16),
            new List<InventoryReceiptItem>
            {
                CreateItem(1, 1, 1, 10, 2500, 0, 250),
                CreateItem(2, 1, 2, 5, 2200, 100, 220),
                CreateItem(3, 1, 3, 20, 450, 0, 45)
            }));

        receipts.Add(CreateReceipt(2, "RCV-2026-002", new DateTime(2026, 1, 20), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 2, 2, 1, 250, "REF-002", "أجهزة مكتبية", null,
            new DateTime(2026, 1, 20), new DateTime(2026, 1, 21),
            new List<InventoryReceiptItem>
            {
                CreateItem(4, 2, 1, 15, 1800, 0, 180),
                CreateItem(5, 2, 2, 10, 350, 0, 35)
            }));

        receipts.Add(CreateReceipt(3, "RCV-2026-003", new DateTime(2026, 2, 1), DocumentType.StockReceipt,
            DocumentStatus.Draft, 3, 3, 1, 250, null, "إدخال مخزون فرع أول", null,
            new DateTime(2026, 2, 1), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(6, 3, 1, 5, 800, 0, 80),
                CreateItem(7, 3, 1, 30, 50, 0, 5),
                CreateItem(8, 3, 1, 30, 35, 0, 3.5m)
            }));

        receipts.Add(CreateReceipt(4, "RCV-2026-004", new DateTime(2026, 2, 10), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 4, 1, 3, 3.75m, "REF-004", "storage devices", null,
            new DateTime(2026, 2, 10), new DateTime(2026, 2, 11),
            new List<InventoryReceiptItem>
            {
                CreateItem(9, 4, 1, 25, 350, 0, 35),
                CreateItem(10, 4, 1, 40, 180, 0, 18),
                CreateItem(11, 4, 2, 50, 120, 0, 12)
            }));

        receipts.Add(CreateReceipt(5, "RCV-2026-005", new DateTime(2026, 2, 15), DocumentType.PurchaseReceipt,
            DocumentStatus.Draft, 5, 4, 2, 1, "REF-005", "شبكات", null,
            new DateTime(2026, 2, 15), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(12, 5, 1, 30, 280, 0, 28),
                CreateItem(13, 6, 100, 15, 0, 0, 1.5m),
                CreateItem(14, 6, 50, 25, 0, 0, 2.5m)
            }));

        receipts.Add(CreateReceipt(6, "RCV-2026-006", new DateTime(2026, 2, 20), DocumentType.PurchaseReceipt,
            DocumentStatus.Cancelled, 6, 2, 1, 250, "REF-006", "ملغى - خطأ في الطلب", null,
            new DateTime(2026, 2, 20), new DateTime(2026, 2, 21),
            new List<InventoryReceiptItem>
            {
                CreateItem(15, 7, 1, 20, 150, 0, 15),
                CreateItem(16, 8, 1, 15, 250, 0, 25)
            }));

        receipts.Add(CreateReceipt(7, "RCV-2026-007", new DateTime(2026, 3, 1), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 7, 5, 1, 250, "REF-007", "أمن وسلامة", null,
            new DateTime(2026, 3, 1), new DateTime(2026, 3, 2),
            new List<InventoryReceiptItem>
            {
                CreateItem(17, 9, 1, 10, 450, 50, 45),
                CreateItem(18, 10, 1, 5, 380, 0, 38)
            }));

        receipts.Add(CreateReceipt(8, "RCV-2026-008", new DateTime(2026, 3, 5), DocumentType.StockReceipt,
            DocumentStatus.Draft, 1, 1, 2, 1, null, "htarff برامج", null,
            new DateTime(2026, 3, 5), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(19, 11, 1, 3, 1200, 0, 120),
                CreateItem(20, 12, 1, 2, 850, 0, 85)
            }));

        receipts.Add(CreateReceipt(9, "RCV-2026-009", new DateTime(2026, 3, 10), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 8, 3, 3, 3.75m, "REF-009", "طابعات", null,
            new DateTime(2026, 3, 10), new DateTime(2026, 3, 11),
            new List<InventoryReceiptItem>
            {
                CreateItem(21, 13, 1, 10, 1800, 0, 180),
                CreateItem(22, 14, 1, 8, 1200, 0, 120)
            }));

        receipts.Add(CreateReceipt(10, "RCV-2026-010", new DateTime(2026, 3, 15), DocumentType.PurchaseReceipt,
            DocumentStatus.Draft, 9, 1, 1, 250, "REF-010", "أجهزة عرض", null,
            new DateTime(2026, 3, 15), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(23, 15, 1, 15, 180, 0, 18),
                CreateItem(24, 16, 1, 10, 320, 0, 32)
            }));

        receipts.Add(CreateReceipt(11, "RCV-2026-011", new DateTime(2026, 3, 20), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 10, 4, 2, 1, "REF-011", " Ağust parsers", null,
            new DateTime(2026, 3, 20), new DateTime(2026, 3, 21),
            new List<InventoryReceiptItem>
            {
                CreateItem(25, 17, 1, 5, 3500, 200, 350),
                CreateItem(26, 18, 1, 3, 3200, 0, 320)
            }));

        receipts.Add(CreateReceipt(12, "RCV-2026-012", new DateTime(2026, 4, 1), DocumentType.PurchaseReceipt,
            DocumentStatus.Draft, 1, 5, 1, 250, null, "apr inventory", null,
            new DateTime(2026, 4, 1), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(27, 19, 1, 5, 2800, 0, 280)
            }));

        receipts.Add(CreateReceipt(13, "RCV-2026-013", new DateTime(2026, 4, 5), DocumentType.StockReceipt,
            DocumentStatus.Cancelled, 2, 2, 3, 3.75m, "REF-013", "مرتجع ملغي", null,
            new DateTime(2026, 4, 5), new DateTime(2026, 4, 6),
            new List<InventoryReceiptItem>
            {
                CreateItem(28, 20, 1, 2, 4500, 0, 450)
            }));

        receipts.Add(CreateReceipt(14, "RCV-2026-014", new DateTime(2026, 4, 10), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 3, 1, 1, 250, "REF-014", "вар cst staples", null,
            new DateTime(2026, 4, 10), new DateTime(2026, 4, 11),
            new List<InventoryReceiptItem>
            {
                CreateItem(29, 21, 1, 50, 25, 0, 2.5m),
                CreateItem(30, 22, 1, 10, 1500, 0, 150)
            }));

        receipts.Add(CreateReceipt(15, "RCV-2026-015", new DateTime(2026, 4, 15), DocumentType.PurchaseReceipt,
            DocumentStatus.Draft, 4, 3, 2, 1, "REF-015", "مراجعة مخزنية", null,
            new DateTime(2026, 4, 15), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(31, 23, 1, 20, 250, 0, 25),
                CreateItem(32, 24, 1, 15, 380, 0, 38)
            }));

        receipts.Add(CreateReceipt(16, "RCV-2026-016", new DateTime(2026, 4, 20), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 5, 4, 1, 250, "REF-016", "kw حاسبات", null,
            new DateTime(2026, 4, 20), new DateTime(2026, 4, 21),
            new List<InventoryReceiptItem>
            {
                CreateItem(33, 25, 1, 8, 4500, 0, 450),
                CreateItem(34, 26, 1, 5, 4200, 0, 420)
            }));

        receipts.Add(CreateReceipt(17, "RCV-2026-017", new DateTime(2026, 5, 1), DocumentType.PurchaseReceipt,
            DocumentStatus.Draft, 6, 1, 3, 3.75m, null, "prs أجهزة عرض", null,
            new DateTime(2026, 5, 1), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(35, 27, 1, 2, 5500, 0, 550),
                CreateItem(36, 28, 1, 1, 15000, 500, 1500)
            }));

        receipts.Add(CreateReceipt(18, "RCV-2026-018", new DateTime(2026, 5, 5), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 7, 2, 2, 1, "REF-018", "مستلزمات مكتبية", null,
            new DateTime(2026, 5, 5), new DateTime(2026, 5, 6),
            new List<InventoryReceiptItem>
            {
                CreateItem(37, 29, 1, 100, 30, 0, 3),
                CreateItem(38, 30, 1, 20, 180, 0, 18)
            }));

        receipts.Add(CreateReceipt(19, "RCV-2026-019", new DateTime(2026, 5, 10), DocumentType.StockReceipt,
            DocumentStatus.Draft, 8, 5, 1, 250, "REF-019", "شبكات مكتبية", null,
            new DateTime(2026, 5, 10), null,
            new List<InventoryReceiptItem>
            {
                CreateItem(39, 31, 1, 200, 12, 0, 1.2m),
                CreateItem(40, 32, 1, 30, 45, 0, 4.5m)
            }));

        receipts.Add(CreateReceipt(20, "RCV-2026-020", new DateTime(2026, 5, 15), DocumentType.PurchaseReceipt,
            DocumentStatus.Posted, 9, 3, 1, 250, "REF-020", "kw deltas", null,
            new DateTime(2026, 5, 15), new DateTime(2026, 5, 16),
            new List<InventoryReceiptItem>
            {
                CreateItem(41, 1, 1, 8, 2800, 200, 280),
                CreateItem(42, 3, 1, 12, 500, 0, 50),
                CreateItem(43, 9, 1, 30, 380, 0, 38)
            }));

        return receipts;
    }

    private static InventoryReceipt CreateReceipt(
        int id, string docNumber, DateTime docDate, DocumentType docType,
        DocumentStatus status, int supplierId, int warehouseId, int currencyId,
        decimal exchangeRate, string? refNumber, string? notes, int? accountId,
        DateTime createdAt, DateTime? updatedAt,
        List<InventoryReceiptItem> items)
    {
        var receipt = InventoryReceipt.Create(
            docNumber, docDate, docType, supplierId, warehouseId,
            currencyId, exchangeRate, refNumber, notes, accountId);

        receipt.Id = id;
        receipt.CreatedAt = createdAt;
        receipt.UpdatedAt = updatedAt;

        foreach (var item in items)
        {
            item.InventoryReceiptId = id;
            receipt.AddItem(item);
        }

        receipt.Status = status;

        return receipt;
    }

    private static InventoryReceiptItem CreateItem(
        int id, int productId, int unitId, decimal quantity,
        decimal unitCost, decimal discount, decimal tax)
    {
        var item = InventoryReceiptItem.Create(productId, unitId, quantity, unitCost, discount, tax);
        item.Id = id;
        return item;
    }
}
