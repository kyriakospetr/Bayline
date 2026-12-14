using System.Text.Json.Serialization;
using Blocks.Core.Constraints;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.UpdateCarPart;

// ReSharper disable once ClassNeverInstantiated.Global
public record UpdateCarPartCommand([property:JsonIgnore] int CarPartId, string Name, string? Brand, int MinimumStockThreshold) : IRequest;

public sealed class UpdateCarPartCommandValidator : AbstractValidator<UpdateCarPartCommand>
{
    public UpdateCarPartCommandValidator()
    {
        RuleFor(x => x.CarPartId)
            .GreaterThan(0).WithMessage("Car part ID must be greater than 0.");
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Part name is required.")
            .MaximumLength(MaxLength.C32).WithMessage($"Part name must not exceed {MaxLength.C32} characters.");
        
        RuleFor(x => x.Brand)
            .MaximumLength(MaxLength.C16).WithMessage($"Brand must not exceed {MaxLength.C16} characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Brand));
        
        RuleFor(x => x.MinimumStockThreshold)
            .GreaterThan(0).WithMessage("Minimum stock threshold must be greater than 0.");
    }
}