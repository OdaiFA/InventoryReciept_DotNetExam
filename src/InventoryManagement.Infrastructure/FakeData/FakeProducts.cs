using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeProducts
{
    public static List<Product> GetAll() => new()
    {
        new Product { Id = 1, Code = "PRD-001", Name = "لابتوب Dell Inspiron 15", UnitId = 1 },
        new Product { Id = 2, Code = "PRD-002", Name = "لابتوب HP Pavilion", UnitId = 1 },
        new Product { Id = 3, Code = "PRD-003", Name = "شاشة Samsung 24 بوصة", UnitId = 1 },
        new Product { Id = 4, Code = "PRD-004", Name = "شاشة LG 27 بوصة", UnitId = 1 },
        new Product { Id = 5, Code = "PRD-005", Name = "طابعة HP LaserJet", UnitId = 1 },
        new Product { Id = 6, Code = "PRD-006", Name = "طابعة Canon Pixma", UnitId = 1 },
        new Product { Id = 7, Code = "PRD-007", Name = "لوحة مفاتيح Logitech K120", UnitId = 1 },
        new Product { Id = 8, Code = "PRD-008", Name = "ماوس Logitech M185", UnitId = 1 },
        new Product { Id = 9, Code = "PRD-009", Name = "هارد SSD Samsung 500GB", UnitId = 1 },
        new Product { Id = 10, Code = "PRD-010", Name = "هارد SSD Kingston 256GB", UnitId = 1 },
        new Product { Id = 11, Code = "PRD-011", Name = "RAM Kingston 8GB DDR4", UnitId = 1 },
        new Product { Id = 12, Code = "PRD-012", Name = "RAM Corsair 16GB DDR4", UnitId = 1 },
        new Product { Id = 13, Code = "PRD-013", Name = "كابل HDMI 2 متر", UnitId = 1 },
        new Product { Id = 14, Code = "PRD-014", Name = "كابل USB-C 1 متر", UnitId = 1 },
        new Product { Id = 15, Code = "PRD-015", Name = "سماعة رأس Logitech H390", UnitId = 1 },
        new Product { Id = 16, Code = "PRD-016", Name = "سماعة رأس JBL Tune 510", UnitId = 1 },
        new Product { Id = 17, Code = "PRD-017", Name = "كاميرا مراقبة Hikvision", UnitId = 1 },
        new Product { Id = 18, Code = "PRD-018", Name = "راوتر TP-Link Archer C7", UnitId = 1 },
        new Product { Id = 19, Code = "PRD-019", Name = "سويتش Cisco 24 Port", UnitId = 1 },
        new Product { Id = 20, Code = "PRD-020", Name = "UPS APC 1500VA", UnitId = 1 },
        new Product { Id = 21, Code = "PRD-021", Name = "طابعة Epson L3150", UnitId = 1 },
        new Product { Id = 22, Code = "PRD-022", Name = "شاشة Dell 24 بوصة", UnitId = 1 },
        new Product { Id = 23, Code = "PRD-023", Name = "لوحة مفاتيح ميكانيكية Redragon", UnitId = 1 },
        new Product { Id = 24, Code = "PRD-024", Name = "ماوس ميكانيكية Logitech G502", UnitId = 1 },
        new Product { Id = 25, Code = "PRD-025", Name = "PC Desktop مكتبي HP", UnitId = 1 },
        new Product { Id = 26, Code = "PRD-026", Name = "PC Desktop مكتبي Dell", UnitId = 1 },
        new Product { Id = 27, Code = "PRD-027", Name = "بروجكتور Epson EB-X51", UnitId = 1 },
        new Product { Id = 28, Code = "PRD-028", Name = "شاشة تفاعلية ViewSonic 65 بوصة", UnitId = 1 },
        new Product { Id = 29, Code = "PRD-029", Name = "حزمة ورق A4", UnitId = 6 },
        new Product { Id = 30, Code = "PRD-030", Name = " hp 1200 toner cartidge", UnitId = 5 },
        new Product { Id = 31, Code = "PRD-031", Name = "كابل شبكة Cat6 3 متر", UnitId = 1 },
        new Product { Id = 32, Code = "PRD-032", Name = "موزع USB 4 منافذ", UnitId = 1 }
    };
}
