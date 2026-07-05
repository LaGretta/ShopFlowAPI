using FluentValidation;
using ShopFlow.Application.DTOs;

namespace ShopFlow.Application.Validators;

public class CreateCategoryValidator : AbstractValidator<CreateCategoriesDto>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().MaximumLength(100);
    }
}

public class UpdateCartItemValidator : AbstractValidator<CreateCategoriesDto>
{
    public UpdateCartItemValidator()
    {
        
    }
}