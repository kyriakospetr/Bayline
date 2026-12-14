using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;
using WorkOrders.Domain.Enums;

namespace WorkOrders.Application.Features.AssignStatusWorkOrder;

public record AssignStatusWorkOrderCommand([property: JsonIgnore] int WorkOrderId, WorkOrderStatus Status) : IRequest;

public sealed class AssignStatusWorkOrderCommandValidator : AbstractValidator<AssignStatusWorkOrderCommand>
{
    public AssignStatusWorkOrderCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0).WithMessage("Work Order ID must be greater than 0");
        
        RuleFor(x => x.Status)
            .IsInEnum()
            .WithMessage("Invalid work order status.")
            .NotEqual(WorkOrderStatus.Completed)
            .WithMessage("Use the complete endpoint to mark a work order as completed.");
    }
}
