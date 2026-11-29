// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.ServiceModule.Domain.Common.Interfaces;

public interface ISoftDeletable
{
	bool IsDeleted { get; }
	DateTimeOffset? DeletedAtUtc { get; }
}
