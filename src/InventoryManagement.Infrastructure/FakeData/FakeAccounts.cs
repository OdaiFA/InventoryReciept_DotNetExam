using InventoryManagement.Domain.Entities;

namespace InventoryManagement.Infrastructure.FakeData;

public static class FakeAccounts
{
    public static List<Account> GetAll() => new()
    {
        new Account { Id = 1, Code = "ACC-001", Name = "حساب المشتريات" },
        new Account { Id = 2, Code = "ACC-002", Name = "حساب المخزون" },
        new Account { Id = 3, Code = "ACC-003", Name = "حساب المصروفات" }
    };
}
