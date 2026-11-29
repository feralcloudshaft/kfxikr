// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Lib.Abstractions;

public interface IAlgorithmProcessor
{
    // Cancellation is honoured between algorithms, not inside one. See IBinProcessor.
    public IDictionary<string, OperationResult> Process<TBin, TItem>(
        TBin bin,
        IList<TItem> items,
        IOperationParameters parameters,
        CancellationToken cancellationToken = default
    )
        where TBin : class, IWithID, IWithReadOnlyDimensions
        where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity;
}
