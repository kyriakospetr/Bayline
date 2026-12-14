using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.AdjustCarPartStock;

// ReSharper disable once ClassNeverInstantiated.Global
public record AdjustCarPartStockCommand([property: JsonIgnore]int CarPartId, int StockQuantity) : IRequest;

public class AdjustCarPartStockCommandValidator : AbstractValidator<AdjustCarPartStockCommand>
{
    public AdjustCarPartStockCommandValidator()
    {
        RuleFor(x => x.CarPartId)
            .GreaterThan(0).WithMessage("Car part ID must be greater than 0.");
        
        RuleFor(x => x.StockQuantity)
            .NotNull().NotEqual(0).WithMessage($"Can not update stock quantity with 0.");
    }
}