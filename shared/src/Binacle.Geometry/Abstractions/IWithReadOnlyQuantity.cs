// free signals: https://194-242-56-10.sslip.io/m/gh
using System.Numerics;

namespace Binacle.Geometry;

// A thing that has a quantity (how many). Read-only. Consumers that only read (e.g. formatting) use this.
public interface IWithReadOnlyQuantity<T>
	where T : struct, IBinaryInteger<T>
{
	T Quantity { get; }
}

// Non-generic int shortcut.
public interface IWithReadOnlyQuantity : IWithReadOnlyQuantity<int>
{
}
