using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.RemoveWorkOrderLine;

public record RemoveWorkOrderLineCommand([property: JsonIgnore] int WorkOrderId, [property: JsonIgnore] int WorkLineId) : IRequest;

public sealed class RemoveWorkOrderLineCommandValidator : AbstractValidator<RemoveWorkOrderLineCommand>
{
    public RemoveWorkOrderLineCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0)
            .WithMessage("Work Order ID must be greater than 0.");

        RuleFor(x => x.WorkLineId)
            .GreaterThan(0)
            .WithMessage("Work Line ID must be greater than 0.");
    }
}