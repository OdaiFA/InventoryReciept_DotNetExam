namespace InventoryManagement.Domain.Entities;

public class InventoryReceiptItem
{
    public int Id { get; set; }
    public int InventoryReceiptId { get; set; }
    public int ProductId { get; set; }
    public int UnitId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal Discount { get; set; }
    public decimal Tax { get; set; }

    public decimal GrossTotal => Quantity * UnitCost;
    public decimal NetTotal => GrossTotal - Discount + Tax;

    public static InventoryReceiptItem Create(
        int productId,
        int unitId,
        decimal quantity,
        decimal unitCost,
        decimal discount,
        decimal tax)
    {
        if (quantity <= 0)
            throw new ArgumentException("الكمية يجب أن تكون أكبر من صفر");

        if (unitCost < 0)
            throw new ArgumentException("تكلفة الوحدة لا يمكن أن تكون سالبة");

        if (discount < 0)
            throw new ArgumentException("الخصم لا يمكن أن يكون سالبًا");

        if (tax < 0)
            throw new ArgumentException("الضريبة لا يمكن أن تكون سالبة");

        var grossTotal = quantity * unitCost;
        if (discount > grossTotal)
            throw new ArgumentException("الخصم لا يمكن أن يتجاوز الإجمالي");

        return new InventoryReceiptItem
        {
            ProductId = productId,
            UnitId = unitId,
            Quantity = quantity,
            UnitCost = unitCost,
            Discount = discount,
            Tax = tax
        };
    }

    public void UpdateQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("الكمية يجب أن تكون أكبر من صفر");

        Quantity = quantity;
        ValidateDiscountNotExceedGrossTotal();
    }

    public void UpdateUnitCost(decimal unitCost)
    {
        if (unitCost < 0)
            throw new ArgumentException("تكلفة الوحدة لا يمكن أن تكون سالبة");

        UnitCost = unitCost;
        ValidateDiscountNotExceedGrossTotal();
    }

    public void UpdateDiscount(decimal discount)
    {
        if (discount < 0)
            throw new ArgumentException("الخصم لا يمكن أن يكون سالبًا");

        Discount = discount;
        ValidateDiscountNotExceedGrossTotal();
    }

    public void UpdateTax(decimal tax)
    {
        if (tax < 0)
            throw new ArgumentException("الضريبة لا يمكن أن تكون سالبة");

        Tax = tax;
    }

    private void ValidateDiscountNotExceedGrossTotal()
    {
        if (Discount > GrossTotal)
            throw new ArgumentException("الخصم لا يمكن أن يتجاوز الإجمالي");
    }
}
