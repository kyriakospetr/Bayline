using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.ActivateCarPart;

// ReSharper disable once ClassNeverInstantiated.Global
public record ActivateCarPartCommand([property: JsonIgnore]int CarPartId) : IRequest;

public class ActivateCarPartCommandValidator : AbstractValidator<ActivateCarPartCommand>
{
    public ActivateCarPartCommandValidator()
    {
        RuleFor(x => x.CarPartId)
            .GreaterThan(0).WithMessage("Car part ID must be greater than 0.");
    }
}