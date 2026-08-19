using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeUnits
{
    public static List<Unit> GetAll() => new()
    {
        new Unit { Id = 1, Name = "قطعة" },
        new Unit { Id = 2, Name = "كرتون" },
        new Unit { Id = 3, Name = "كيلو" },
        new Unit { Id = 4, Name = "متر" },
        new Unit { Id = 5, Name = "علبة" },
        new Unit { Id = 6, Name = "حزمة" }
    };
}
