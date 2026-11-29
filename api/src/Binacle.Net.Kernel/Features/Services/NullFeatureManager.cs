// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.Kernel.Features.Services;

internal class NullFeatureManager : IFeatureManager
{
	public bool IsEnabled(string featureName)
	{
		return false;
	}
}

