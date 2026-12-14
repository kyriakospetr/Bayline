using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.CompleteWorkOrder;

public record CompleteWorkOrderCommand([property:JsonIgnore] int WorkOrderId) : IRequest;

public sealed class CompleteWorkOrderCommandValidator : AbstractValidator<CompleteWorkOrderCommand>
{
    public CompleteWorkOrderCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0)
            .WithMessage("Work Order ID must be greater than 0.");
    }
}