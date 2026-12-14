using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.UpdateCarPartUnitPrice;

// ReSharper disable once ClassNeverInstantiated.Global
public record UpdateCarPartUnitPriceCommand([property: JsonIgnore]int CarPartId, decimal UnitPriceNet) : IRequest;

public class UpdateCarPartUnitPriceCommandValidator : AbstractValidator<UpdateCarPartUnitPriceCommand>
{
    public UpdateCarPartUnitPriceCommandValidator()
    {
        RuleFor(x => x.CarPartId)
            .GreaterThan(0).WithMessage("Car part ID must be greater than 0.");
        
        RuleFor(x => x.UnitPriceNet)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("Unit price cannot be negative.")
            .PrecisionScale(18, 2, ignoreTrailingZeros: true)
            .WithMessage("Unit price must have at most 18 digits in total and 2 decimal places.");
    }
}
