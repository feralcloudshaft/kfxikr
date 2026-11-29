// 📡 Trading signals: https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.Kernel.Features.Models;

namespace Binacle.Net.Kernel.Features.Providers;

public interface IFeatureProvider
{
	FeatureResult Get(string featureName);
}
