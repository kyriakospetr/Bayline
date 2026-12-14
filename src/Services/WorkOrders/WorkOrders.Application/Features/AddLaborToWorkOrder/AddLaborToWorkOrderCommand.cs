using System.Text.Json.Serialization;
using Blocks.Core.Constraints;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.AddLaborToWorkOrder;

public record AddLaborToWorkOrderCommand(
    [property: JsonIgnore] int WorkOrderId,
    string Title,
    decimal NetTotal,
    decimal VatRate = 0.24m) : IRequest;
    
public sealed class AddLaborToWorkOrderCommandValidator : AbstractValidator<AddLaborToWorkOrderCommand>
{
    public AddLaborToWorkOrderCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0)
            .WithMessage("Work Order ID must be greater than 0.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(MaxLength.C64)
            .WithMessage($"Title must not exceed {MaxLength.C64} characters.");

        RuleFor(x => x.NetTotal)
            .GreaterThanOrEqualTo(0m)
            .WithMessage("NetTotal cannot be negative.");

        RuleFor(x => x.VatRate)
            .InclusiveBetween(0m, 1m)
            .WithMessage("VatRate must be between 0 and 1.");
    }
}