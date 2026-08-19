using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeCurrencies
{
    public static List<Currency> GetAll() => new()
    {
        new Currency { Id = 1, Code = "YER", Name = "ريال يمني", Symbol = "ر.ي" },
        new Currency { Id = 2, Code = "USD", Name = "دولار أمريكي", Symbol = "$" },
        new Currency { Id = 3, Code = "SAR", Name = "ريال سعودي", Symbol = "ر.س" }
    };
}
