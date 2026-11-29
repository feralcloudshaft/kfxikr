// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.Kernel.OpenApi.Models;

internal sealed class ResponseDescriptionMetadata
{
	internal ResponseDescriptionMetadata(int statusCode, string description)
	{
		this.StatusCode = statusCode;
		this.Description = description;
	}

	public int StatusCode { get; }
	public string Description { get; }
}
