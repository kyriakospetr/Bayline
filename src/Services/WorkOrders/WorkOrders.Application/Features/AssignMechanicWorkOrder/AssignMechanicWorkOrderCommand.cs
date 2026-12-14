using System.Text.Json.Serialization;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.AssignMechanicWorkOrder;

public record AssignMechanicCommand(
    [property: JsonIgnore] int WorkOrderId,
    int MechanicId) : IRequest;

public sealed class AssignMechanicCommandValidator : AbstractValidator<AssignMechanicCommand>
{
    public AssignMechanicCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0).WithMessage("Work Order ID must be greater than 0.");
        
        RuleFor(x => x.MechanicId)
            .GreaterThan(0).WithMessage("Mechanic ID must be greater than 0.");
    }
}    