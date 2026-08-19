using FluentValidation;
using InventoryManagement.Application.DTOs;

namespace InventoryManagement.Application.Validators;

public class CreateInventoryReceiptCommandValidator : AbstractValidator<CreateInventoryReceiptCommand>
{
    public CreateInventoryReceiptCommandValidator()
    {
        RuleFor(x => x.DocumentNumber)
            .NotEmpty().WithMessage("رقم السند مطلوب");

        RuleFor(x => x.DocumentDate)
            .NotEmpty().WithMessage("تاريخ السند مطلوب");

        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("يجب اختيار المورد");

        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("يجب اختيار المخزن");

        RuleFor(x => x.CurrencyId)
            .GreaterThan(0).WithMessage("يجب اختيار العملة");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("سعر الصرف يجب أن يكون أكبر من صفر");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("يجب إضافة صنف واحد على الأقل");

        RuleForEach(x => x.Items).SetValidator(new CreateInventoryReceiptItemCommandValidator());
    }
}

public class CreateInventoryReceiptItemCommandValidator : AbstractValidator<CreateInventoryReceiptItemCommand>
{
    public CreateInventoryReceiptItemCommandValidator()
    {
        RuleFor(x => x.ProductId)
            .GreaterThan(0).WithMessage("يجب اختيار المنتج");

        RuleFor(x => x.UnitId)
            .GreaterThan(0).WithMessage("يجب اختيار الوحدة");

        RuleFor(x => x.Quantity)
            .GreaterThan(0).WithMessage("الكمية يجب أن تكون أكبر من صفر");

        RuleFor(x => x.UnitCost)
            .GreaterThanOrEqualTo(0).WithMessage("تكلفة الوحدة لا يمكن أن تكون سالبة");

        RuleFor(x => x.Discount)
            .GreaterThanOrEqualTo(0).WithMessage("الخصم لا يمكن أن يكون سالبًا");

        RuleFor(x => x.Tax)
            .GreaterThanOrEqualTo(0).WithMessage("الضريبة لا يمكن أن تكون سالبة");
    }
}

public class UpdateInventoryReceiptCommandValidator : AbstractValidator<UpdateInventoryReceiptCommand>
{
    public UpdateInventoryReceiptCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("معرف السند غير صالح");

        RuleFor(x => x.SupplierId)
            .GreaterThan(0).WithMessage("يجب اختيار المورد");

        RuleFor(x => x.WarehouseId)
            .GreaterThan(0).WithMessage("يجب اختيار المخزن");

        RuleFor(x => x.CurrencyId)
            .GreaterThan(0).WithMessage("يجب اختيار العملة");

        RuleFor(x => x.ExchangeRate)
            .GreaterThan(0).WithMessage("سعر الصرف يجب أن يكون أكبر من صفر");

        RuleFor(x => x.Items)
            .NotEmpty().WithMessage("يجب إضافة صنف واحد على الأقل");

        RuleForEach(x => x.Items).SetValidator(new CreateInventoryReceiptItemCommandValidator());
    }
}

public class ReceiptListQueryValidator : AbstractValidator<ReceiptListQuery>
{
    public ReceiptListQueryValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("رقم الصفحة يجب أن يكون أكبر من صفر");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100).WithMessage("عدد العناصر يجب أن يكون بين 1 و 100");
    }
}
