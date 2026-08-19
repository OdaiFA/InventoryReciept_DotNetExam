using InventoryManagement.Domain.Entities;
using InventoryManagement.Domain.Enums;
using Xunit;

namespace InventoryManagement.Domain.Tests;

public class InventoryReceiptItemTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(1, item.UnitId);
        Assert.Equal(10, item.Quantity);
        Assert.Equal(100, item.UnitCost);
        Assert.Equal(0, item.Discount);
        Assert.Equal(0, item.Tax);
    }

    [Fact]
    public void Create_WithZeroQuantity_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceiptItem.Create(1, 1, 0, 100, 0, 0));
    }

    [Fact]
    public void Create_WithNegativeQuantity_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceiptItem.Create(1, 1, -5, 100, 0, 0));
    }

    [Fact]
    public void Create_WithNegativeUnitCost_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceiptItem.Create(1, 1, 10, -100, 0, 0));
    }

    [Fact]
    public void Create_WithNegativeDiscount_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceiptItem.Create(1, 1, 10, 100, -50, 0));
    }

    [Fact]
    public void Create_WithNegativeTax_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceiptItem.Create(1, 1, 10, 100, 0, -10));
    }

    [Fact]
    public void Create_WithDiscountExceedingGrossTotal_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceiptItem.Create(1, 1, 10, 100, 1500, 0));
    }

    [Fact]
    public void GrossTotal_ShouldCalculateCorrectly()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);

        Assert.Equal(1000, item.GrossTotal);
    }

    [Fact]
    public void NetTotal_ShouldCalculateCorrectly()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 50, 100);

        Assert.Equal(1050, item.NetTotal);
    }

    [Fact]
    public void UpdateQuantity_ShouldUpdateValue()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        item.UpdateQuantity(20);

        Assert.Equal(20, item.Quantity);
    }

    [Fact]
    public void UpdateUnitCost_ShouldUpdateValue()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        item.UpdateUnitCost(150);

        Assert.Equal(150, item.UnitCost);
    }

    [Fact]
    public void UpdateDiscount_ShouldUpdateValue()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        item.UpdateDiscount(50);

        Assert.Equal(50, item.Discount);
    }

    [Fact]
    public void UpdateTax_ShouldUpdateValue()
    {
        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        item.UpdateTax(100);

        Assert.Equal(100, item.Tax);
    }
}

public class InventoryReceiptTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        Assert.Equal("RCV-001", receipt.DocumentNumber);
        Assert.Equal(DateTime.Today, receipt.DocumentDate);
        Assert.Equal(DocumentStatus.Draft, receipt.Status);
        Assert.Empty(receipt.Items);
    }

    [Fact]
    public void Create_WithEmptyDocumentNumber_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceipt.Create(
                "", DateTime.Today, DocumentType.PurchaseReceipt,
                1, 1, 1, 1, null, null, null));
    }

    [Fact]
    public void Create_WithInvalidWarehouse_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceipt.Create(
                "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
                1, 0, 1, 1, null, null, null));
    }

    [Fact]
    public void Create_WithInvalidCurrency_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceipt.Create(
                "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
                1, 1, 0, 1, null, null, null));
    }

    [Fact]
    public void Create_WithInvalidExchangeRate_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            InventoryReceipt.Create(
                "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
                1, 1, 1, 0, null, null, null));
    }

    [Fact]
    public void AddItem_WhenDraft_ShouldSucceed()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        receipt.AddItem(item);

        Assert.Single(receipt.Items);
    }

    [Fact]
    public void AddItem_WhenPosted_ShouldThrow()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        receipt.AddItem(item);
        receipt.Post();

        var anotherItem = InventoryReceiptItem.Create(2, 1, 5, 200, 0, 0);
        Assert.Throws<InvalidOperationException>(() => receipt.AddItem(anotherItem));
    }

    [Fact]
    public void RemoveItem_WhenDraft_ShouldSucceed()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        item.Id = 1;
        receipt.AddItem(item);
        receipt.RemoveItem(1);

        Assert.Empty(receipt.Items);
    }

    [Fact]
    public void Post_WhenDraftWithItems_ShouldSucceed()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        receipt.AddItem(item);
        receipt.Post();

        Assert.Equal(DocumentStatus.Posted, receipt.Status);
    }

    [Fact]
    public void Post_WhenDraftWithoutItems_ShouldThrow()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        Assert.Throws<InvalidOperationException>(() => receipt.Post());
    }

    [Fact]
    public void Post_WhenAlreadyPosted_ShouldThrow()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        receipt.AddItem(item);
        receipt.Post();

        Assert.Throws<InvalidOperationException>(() => receipt.Post());
    }

    [Fact]
    public void Cancel_WhenDraft_ShouldSucceed()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.Cancel();

        Assert.Equal(DocumentStatus.Cancelled, receipt.Status);
    }

    [Fact]
    public void Cancel_WhenPosted_ShouldThrow()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        receipt.AddItem(item);
        receipt.Post();

        Assert.Throws<InvalidOperationException>(() => receipt.Cancel());
    }

    [Fact]
    public void Delete_WhenDraft_ShouldSucceed()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.Delete();

        Assert.Equal(DocumentStatus.Draft, receipt.Status);
    }

    [Fact]
    public void Delete_WhenPosted_ShouldThrow()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        var item = InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0);
        receipt.AddItem(item);
        receipt.Post();

        Assert.Throws<InvalidOperationException>(() => receipt.Delete());
    }

    [Fact]
    public void SubTotal_ShouldCalculateCorrectly()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0));
        receipt.AddItem(InventoryReceiptItem.Create(2, 1, 5, 200, 0, 0));

        Assert.Equal(2000, receipt.SubTotal);
    }

    [Fact]
    public void DiscountTotal_ShouldCalculateCorrectly()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 50, 0));
        receipt.AddItem(InventoryReceiptItem.Create(2, 1, 5, 200, 100, 0));

        Assert.Equal(150, receipt.DiscountTotal);
    }

    [Fact]
    public void TaxTotal_ShouldCalculateCorrectly()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 0, 100));
        receipt.AddItem(InventoryReceiptItem.Create(2, 1, 5, 200, 0, 200));

        Assert.Equal(300, receipt.TaxTotal);
    }

    [Fact]
    public void GrandTotal_ShouldCalculateCorrectly()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 50, 100));
        receipt.AddItem(InventoryReceiptItem.Create(2, 1, 5, 200, 100, 200));

        Assert.Equal(2150, receipt.GrandTotal);
    }

    [Fact]
    public void CanEdit_WhenDraft_ShouldBeTrue()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        Assert.True(receipt.CanEdit);
    }

    [Fact]
    public void CanEdit_WhenPosted_ShouldBeFalse()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0));
        receipt.Post();

        Assert.False(receipt.CanEdit);
    }

    [Fact]
    public void CanDelete_WhenDraft_ShouldBeTrue()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        Assert.True(receipt.CanDelete);
    }

    [Fact]
    public void CanDelete_WhenPosted_ShouldBeFalse()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0));
        receipt.Post();

        Assert.False(receipt.CanDelete);
    }

    [Fact]
    public void CanPost_WhenDraftWithItems_ShouldBeTrue()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0));

        Assert.True(receipt.CanPost);
    }

    [Fact]
    public void CanPost_WhenDraftWithoutItems_ShouldBeFalse()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        Assert.False(receipt.CanPost);
    }

    [Fact]
    public void CanCancel_WhenDraft_ShouldBeTrue()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        Assert.True(receipt.CanCancel);
    }

    [Fact]
    public void CanCancel_WhenPosted_ShouldBeFalse()
    {
        var receipt = InventoryReceipt.Create(
            "RCV-001", DateTime.Today, DocumentType.PurchaseReceipt,
            1, 1, 1, 1, null, null, null);

        receipt.AddItem(InventoryReceiptItem.Create(1, 1, 10, 100, 0, 0));
        receipt.Post();

        Assert.False(receipt.CanCancel);
    }
}
