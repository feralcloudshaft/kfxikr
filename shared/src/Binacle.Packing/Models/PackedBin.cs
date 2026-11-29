// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Packing;

public sealed class PackedBin : ResultItem
{
	internal PackedBin(string id, IWithReadOnlyDimensions dimensions)
		: base(id, dimensions)
	{
	}
}
