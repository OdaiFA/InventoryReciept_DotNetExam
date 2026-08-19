using InventoryManagement.Application.DTOs;
using InventoryManagement.Domain.Enums;

namespace InventoryManagement.Application.Interfaces;

public interface IInventoryReceiptService
{
    Task<InventoryReceiptDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<PaginatedResult<InventoryReceiptDto>> GetListAsync(ReceiptListQuery query, CancellationToken cancellationToken = default);
    Task<InventoryReceiptDto> CreateAsync(CreateInventoryReceiptCommand command, CancellationToken cancellationToken = default);
    Task<InventoryReceiptDto> UpdateAsync(UpdateInventoryReceiptCommand command, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    Task<InventoryReceiptDto> PostAsync(int id, CancellationToken cancellationToken = default);
    Task<InventoryReceiptDto> CancelAsync(int id, CancellationToken cancellationToken = default);
    Task<string> GetNextDocumentNumberAsync(CancellationToken cancellationToken = default);
}

public interface IReferenceDataService
{
    Task<List<ProductDto>> GetProductsAsync(CancellationToken cancellationToken = default);
    Task<List<UnitDto>> GetUnitsAsync(CancellationToken cancellationToken = default);
    Task<List<SupplierDto>> GetSuppliersAsync(CancellationToken cancellationToken = default);
    Task<List<WarehouseDto>> GetWarehousesAsync(CancellationToken cancellationToken = default);
    Task<List<CurrencyDto>> GetCurrenciesAsync(CancellationToken cancellationToken = default);
    Task<List<AccountDto>> GetAccountsAsync(CancellationToken cancellationToken = default);
}
