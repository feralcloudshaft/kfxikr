// free signals: https://194-242-56-10.sslip.io/m/gh
using System.Numerics;

namespace Binacle.Geometry;

// Non-generic int shortcut.
public interface IWithReadOnlyVolume: IWithReadOnlyVolume<int>
{
}

// A thing that has a volume. Read-only. Consumers that only read (e.g. formatting) use this.
public interface IWithReadOnlyVolume<T> where T : struct, IBinaryInteger<T>
{
	T Volume { get; }
}
