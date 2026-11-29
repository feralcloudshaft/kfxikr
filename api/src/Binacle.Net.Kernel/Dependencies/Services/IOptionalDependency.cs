// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Microsoft.Extensions.DependencyInjection;

namespace Binacle.Net.Services;

public interface IOptionalDependency<T>
{
	T? Value { get; }
}

public class OptionalDependency<T> : IOptionalDependency<T>
{
	public T? Value { get; set; }

	public OptionalDependency(IServiceProvider serviceProvider)
	{
		Value = serviceProvider.GetService<T>();
	}
}
