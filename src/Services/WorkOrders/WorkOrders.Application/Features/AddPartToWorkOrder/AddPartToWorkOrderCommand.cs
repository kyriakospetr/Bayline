using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.AddPartToWorkOrder;

public record AddPartToWorkOrderCommand(
    [property: JsonIgnore] int WorkOrderId,
    int CarPartId,
    int Quantity,
    decimal VatRate = 0.24m) : IRequest;

public sealed class AddPartToWorkOrderCommandValidator : AbstractValidator<AddPartToWorkOrderCommand>
{
    public AddPartToWorkOrderCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0)
            .WithMessage("Work Order ID must be greater than 0.");

        RuleFor(x => x.CarPartId)
            .GreaterThan(0)
            .WithMessage("Car Part ID must be greater than 0.");

        RuleFor(x => x.Quantity)
            .GreaterThan(0)
            .WithMessage("Quantity must be greater than 0.");

        RuleFor(x => x.VatRate)
            .InclusiveBetween(0m, 1m)
            .WithMessage("VatRate must be between 0 and 1.");
    }
}   