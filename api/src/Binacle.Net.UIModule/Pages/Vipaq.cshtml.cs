// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.UIModule.Services;

namespace Binacle.Net.UIModule.Pages;

internal class VipaqModel : AppletPageModel
{
	public VipaqModel(AppletsService appletsService)
		: base(appletsService, "/Vipaq")
	{
	}
}
