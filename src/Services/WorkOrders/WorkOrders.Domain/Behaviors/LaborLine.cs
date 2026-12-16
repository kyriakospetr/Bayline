// ReSharper disable once CheckNamespace
namespace WorkOrders.Domain.Entities;

public sealed partial class LaborLine
{
    internal LaborLine(string title, decimal vatRate, decimal netTotal)
        : base(title, vatRate)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(netTotal);
        _netTotal = Math.Round(netTotal, 2);
    }
}