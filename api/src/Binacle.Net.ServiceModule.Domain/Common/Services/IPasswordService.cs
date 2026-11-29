// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
using Binacle.Net.ServiceModule.Domain.Common.Models;

namespace Binacle.Net.ServiceModule.Domain.Common.Services;

public interface IPasswordService
{
	Password Create(string plainTextPassword, string? type = null);
	bool PasswordMatches(Password storedPassword, string plainTextPassword);
	
}
