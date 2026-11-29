// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.Kernel.Validation;

namespace Binacle.Net;


internal static class ErrorMessage
{
	public static string RequiredEnumValues<TEnum>(string propertyName)
		where TEnum : struct, Enum
	{
		return ValidationMessage.RequiredEnumValues(typeof(TEnum), propertyName);
	}
}

