using Blocks.Core.Constraints;
using Blocks.Core.Contracts;
using FluentValidation;
using MediatR;

namespace WorkOrders.Application.Features.CreateCarPart;

// ReSharper disable once ClassNeverInstantiated.Global
public record CreateCarPartCommand(
    string PartNumber, 
    string Name, 
    decimal UnitPriceNet, 
    int StockQuantity = 0, 
    int MinimumStockThreshold = 0, 
    string? Brand = null) : IRequest<IdResponse>;
    
public sealed class CreateCarPartCommandValidator : AbstractValidator<CreateCarPartCommand>
{
    public CreateCarPartCommandValidator()
    {
        RuleFor(x => x.PartNumber)
            .NotEmpty().WithMessage("Part number is required.")
            .MaximumLength(MaxLength.C32).WithMessage($"Part number must not exceed {MaxLength.C32} characters.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Part name is required.")
            .MaximumLength(MaxLength.C32).WithMessage($"Part name must not exceed {MaxLength.C32} characters.");

        RuleFor(x => x.UnitPriceNet)
            .GreaterThanOrEqualTo(0).WithMessage($"Unit price can not be negative.")
            .PrecisionScale(18, 2, ignoreTrailingZeros: true)
            .WithMessage("Unit price must have at most 2 decimal places.");

        RuleFor(x => x.StockQuantity)
            .GreaterThanOrEqualTo(0).WithMessage($"Initial stock can not be negative.");

        RuleFor(x => x.MinimumStockThreshold)
            .GreaterThanOrEqualTo(0).WithMessage($"Minimum stock threshold can not be negative.");

        RuleFor(x => x.Brand)
            .MaximumLength(MaxLength.C16).WithMessage($"Brand must not exceed {MaxLength.C16} characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Brand));
    }
}