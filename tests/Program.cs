using AssemblyLens;
static void Check(bool ok) { if (!ok) throw new Exception("Unexpected analysis result"); }
var sample = Analyzer.Scan(Path.Combine(AppContext.BaseDirectory, "../../../../examples/Cycle"));
Check(sample.Edges.Length == 2 && sample.Problems.Single() == "Cycle: Gameplay -> Inventory -> Gameplay");
var report = Analyzer.Analyze([
    new("A", "a", null, ["Pkg", "B", "GUID:bad"], false),
    new("B", "b", null, [], true),
    new("A", "other", null, [], false)]);
Check(report.External.Single() == "A -> Pkg" && report.Problems.Length == 3);
Check(Analyzer.Analyze([new("X", "x", null, ["X"], false)]).Problems.Single() == "Cycle: X -> X");
var chain = Enumerable.Range(0, 12000).Select(i => new Definition($"N{i}", $"f{i}", null,
    i == 11999 ? [] : [$"N{i + 1}"], false));
Check(Analyzer.Analyze(chain).Problems.Length == 0);
Console.WriteLine("Assembly checks passed");
