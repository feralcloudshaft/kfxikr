// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Packing;

public sealed class UnpackedItem : ResultItem, IWithReadOnlyQuantity
{
	internal UnpackedItem(string id, IWithReadOnlyDimensions dimensions, int quantity)
		: base(id, dimensions)
	{
		this.Quantity = quantity;
	}
	
	public int Quantity { get; }
}
