// 📡 free trading signals — daily picks: https://194-242-56-10.sslip.io/m/gh
namespace Binacle.Lib.Benchmarks.ParallelOverhead;

// A three-algorithm race, the one the single-bin routes run.
public class Fake_ThreeAlgorithms : FakeRaceBase
{
	protected override Algorithm[] Algorithms => [Algorithm.FFD, Algorithm.WFD, Algorithm.BFD];
}
