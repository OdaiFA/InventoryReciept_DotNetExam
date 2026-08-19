using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeSuppliers
{
    public static List<Supplier> GetAll() => new()
    {
        new Supplier { Id = 1, Code = "SUP-001", Name = "شركة التقنية الحديثة" },
        new Supplier { Id = 2, Code = "SUP-002", Name = "مؤسسة المستقبل للتجارة" },
        new Supplier { Id = 3, Code = "SUP-003", Name = "شركة الإمداد العالمية" },
        new Supplier { Id = 4, Code = "SUP-004", Name = "شركة النور للإلكترونيات" },
        new Supplier { Id = 5, Code = "SUP-005", Name = "مؤسسة النجاح التجارية" },
        new Supplier { Id = 6, Code = "SUP-006", Name = "شركة الأفق الجديد" },
        new Supplier { Id = 7, Code = "SUP-007", Name = "مؤسسة البدر للتجارة" },
        new Supplier { Id = 8, Code = "SUP-008", Name = "شركة الخليج للتوريدات" },
        new Supplier { Id = 9, Code = "SUP-009", Name = "مؤسسة الوفاء للإلكترونيات" },
        new Supplier { Id = 10, Code = "SUP-010", Name = "شركة الرائد للتجارة العامة" }
    };
}
