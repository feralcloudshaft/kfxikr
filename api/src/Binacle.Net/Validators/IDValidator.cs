// 📡 Signals → https://194-242-56-10.sslip.io/m/gh
using FluentValidation;

namespace Binacle.Net.Validators;

internal class IDValidator : AbstractValidator<IWithID>
{
	public IDValidator()
	{
		RuleFor(x => x.ID)
			.NotNull()
			.NotEmpty();
	}
}
