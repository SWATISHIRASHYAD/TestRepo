using FluentValidation;
using GroceryStore.Application.DTOs;

namespace GroceryStore.Application.Validators;

public class CreateGroceryDtoValidator : AbstractValidator<CreateGroceryDto>
{
    public CreateGroceryDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}
