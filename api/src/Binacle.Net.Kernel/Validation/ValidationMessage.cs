// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.Kernel.Validation;

public static class ValidationMessage
{
	public static string RequiredEnumValues(Type enumType, string propertyName)
	{
		var values = Enum.GetNames(enumType);

		return
			$"'{propertyName}' is required and must be one of the following values: {string.Join(", ", values)}";
	}
}
