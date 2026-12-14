using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.DeactivateCarPart;

// ReSharper disable once ClassNeverInstantiated.Global
public record DeactivateCarPartCommand([property: JsonIgnore] int CarPartId) : IRequest;

public sealed class DeactivateCarPartCommandValidator : AbstractValidator<DeactivateCarPartCommand>
{
    public DeactivateCarPartCommandValidator()
    {
        RuleFor(x => x.CarPartId)
            .GreaterThan(0).WithMessage("Car part ID must be greater than 0.");
    }
}