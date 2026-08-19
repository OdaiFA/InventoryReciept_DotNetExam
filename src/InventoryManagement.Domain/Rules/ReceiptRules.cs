namespace InventoryManagement.Domain.Rules;

public static class ReceiptRules
{
    public const int MaxItemsPerReceipt = 100;
    public const decimal MaxQuantity = 999999;
    public const decimal MaxUnitCost = 999999;
    public const decimal MaxDiscount = 999999;
    public const decimal MaxTax = 999999;
    public const decimal MaxExchangeRate = 999999;

    public static bool IsValidQuantity(decimal quantity) => quantity > 0 && quantity <= MaxQuantity;
    public static bool IsValidUnitCost(decimal unitCost) => unitCost >= 0 && unitCost <= MaxUnitCost;
    public static bool IsValidDiscount(decimal discount, decimal grossTotal) => discount >= 0 && discount <= grossTotal;
    public static bool IsValidTax(decimal tax) => tax >= 0 && tax <= MaxTax;
    public static bool IsValidExchangeRate(decimal rate) => rate > 0 && rate <= MaxExchangeRate;
    public static bool IsValidItemCount(int count) => count > 0 && count <= MaxItemsPerReceipt;
}
