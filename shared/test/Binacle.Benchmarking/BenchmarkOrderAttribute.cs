// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Benchmarking;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class BenchmarkOrderAttribute : Attribute
{
	public int Order { get; }

	public BenchmarkOrderAttribute(int order)
	{
		Order = order;
	}
}
