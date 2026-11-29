// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Numerics;

namespace Binacle.Geometry;

// A thing that has three dimensions. Read-only. Consumers that only read (e.g. formatting) use this.
public interface IWithReadOnlyDimensions<T>
	where T : struct, IBinaryInteger<T>
{
	T Length { get; }
	T Width { get; }
	T Height { get; }
}

// Non-generic int shortcut.
public interface IWithReadOnlyDimensions : IWithReadOnlyDimensions<int>
{
}
