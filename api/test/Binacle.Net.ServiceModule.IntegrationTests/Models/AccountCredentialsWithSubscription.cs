// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Net.ServiceModule.IntegrationTests.Models;

public record AccountCredentialsWithSubscription(
	Guid Id,
	string Username,
	string Email,
	string Password,
	Guid SubscriptionId
);
