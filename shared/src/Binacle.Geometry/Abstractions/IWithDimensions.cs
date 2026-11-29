// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using System.Numerics;

namespace Binacle.Geometry;

// A thing whose dimensions can be set. Consumers that write (e.g. vipaq deserialize) use this.
public interface IWithDimensions<T> : IWithReadOnlyDimensions<T>
	where T : struct, IBinaryInteger<T>
{
	new T Length { get; set; }
	new T Width { get; set; }
	new T Height { get; set; }
}

// Non-generic int shortcut. Unlike its siblings it also extends the non-generic read-only form, so a
// mutable value can be passed where a plain IWithReadOnlyDimensions is asked for.
public interface IWithDimensions : IWithReadOnlyDimensions, IWithDimensions<int>
{
}
