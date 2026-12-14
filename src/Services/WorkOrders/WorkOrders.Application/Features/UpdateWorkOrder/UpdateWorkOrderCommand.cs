using System.Text.Json.Serialization;
using Blocks.Core.Constraints;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.UpdateWorkOrder;

public record UpdateWorkOrderCommand(
    [property: JsonIgnore] int WorkOrderId,
    string Title,
    string? Description) : IRequest;
 
public sealed class UpdateWorkOrderDetailsCommandValidator : AbstractValidator<UpdateWorkOrderCommand>
{
    public UpdateWorkOrderDetailsCommandValidator()
    {
        RuleFor(x => x.WorkOrderId)
            .GreaterThan(0)
            .WithMessage("Work Order ID must be greater than 0.");

        RuleFor(x => x.Title)
            .NotEmpty()
            .WithMessage("Title is required.")
            .MaximumLength(MaxLength.C64)
            .WithMessage($"Title must not exceed {MaxLength.C64} characters.");

        RuleFor(x => x.Description)
            .MaximumLength(MaxLength.C256)
            .WithMessage($"Description must not exceed {MaxLength.C256} characters.")
            .When(x => x.Description is not null);
    }
}   