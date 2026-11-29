// free signals: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Lib.GuardClauses;

internal interface IGuardClause
{
}

internal class Guard : IGuardClause
{
	public static IGuardClause Against { get; } = new Guard();

	private Guard() { }
}
