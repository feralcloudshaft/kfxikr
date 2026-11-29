// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Packing;

// A bin with an id and dimensions. Read-only. A common view for consumers that only read
// (e.g. the packing log), so a List<concrete bin> can be handed off with no copy.
public interface IIdentifiableBin : IWithReadOnlyID, IWithReadOnlyDimensions
{
}
