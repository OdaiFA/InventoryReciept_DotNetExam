using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeWarehouses
{
    public static List<Warehouse> GetAll() => new()
    {
        new Warehouse { Id = 1, Name = "المخزن الرئيسي" },
        new Warehouse { Id = 2, Name = "مخزن الأجهزة" },
        new Warehouse { Id = 3, Name = "مخزن الفرع الأول" },
        new Warehouse { Id = 4, Name = "مخزن الفرع الثاني" },
        new Warehouse { Id = 5, Name = "المخزن المركزي" }
    };
}
