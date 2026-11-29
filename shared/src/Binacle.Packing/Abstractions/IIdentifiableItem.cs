// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Packing;

// An item with an id, dimensions and a quantity. Read-only. A common view for consumers that
// only read (e.g. the packing log), so a List<concrete item> can be handed off with no copy.
public interface IIdentifiableItem : IWithReadOnlyID, IWithReadOnlyDimensions, IWithReadOnlyQuantity
{
}
