// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Lib.Abstractions;

public interface IMultiAlgorithmBinProcessor
{
	// Cancellation is honoured between bins, not inside one. See IBinProcessor.
	public IDictionary<string, OperationResult> Process<TBin, TItem>(
		IList<TBin> bins,
		IList<TItem> items,
		IOperationParameters parameters,
		CancellationToken cancellationToken = default
	)
		where TBin : class, IWithID, IWithReadOnlyDimensions
		where TItem : class, IWithID, IWithReadOnlyDimensions, IWithQuantity;
}
