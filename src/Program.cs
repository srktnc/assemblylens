using AssemblyLens;
using System.Text.Json;
using System.Text;
using System.Net;

if (args.Length < 2 || args[0] != "analyze") return Usage();
var format = "text";
var strict = false;
for (int i = 2; i < args.Length; i++)
{
    if (args[i] == "--strict") strict = true;
    else if (args[i] == "--format" && ++i < args.Length) format = args[i];
    else return Usage();
}

try
{
    var report = Analyzer.Scan(args[1]);
    if (report.Assemblies.Length == 0) throw new InvalidDataException("No .asmdef files found.");
    var text = $"{report.Assemblies.Length} assemblies, {report.Edges.Length} edges\n" +
        string.Join("\n", report.Problems.Concat(report.External.Select(e => "Unresolved: " + e)));
    switch (format)
    {
        case "text": Console.WriteLine(text.TrimEnd()); break;
        case "json": Console.WriteLine(JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true })); break;
        case "mermaid":
            var ids = report.Assemblies.Select((name, i) => (name, i)).ToDictionary(x => x.name, x => x.i);
            Console.WriteLine("graph LR");
            foreach (var (name, id) in ids)
            {
                string safe = new(name.Select(c => char.IsLetterOrDigit(c) || "._-".Contains(c) ? c : '_').ToArray());
                Console.WriteLine($"  n{id}[\"{safe}\"]");
            }
            foreach (var e in report.Edges) Console.WriteLine($"  n{ids[e.Source]} --> n{ids[e.Target]}");
            Console.Error.WriteLine(text.TrimEnd());
            break;
        case "html":
            var output = new StringBuilder("<!doctype html><meta charset=utf-8><title>AssemblyLens</title><h1>AssemblyLens</h1><pre>");
            output.Append(WebUtility.HtmlEncode(text)).Append("</pre><ul>");
            foreach (var e in report.Edges)
                output.Append("<li>").Append(WebUtility.HtmlEncode($"{e.Source} → {e.Target}")).Append("</li>");
            Console.WriteLine(output.Append("</ul>"));
            break;
        default: return Usage();
    }
    return report.Problems.Length > 0 || (strict && report.External.Length > 0) ? 1 : 0;
}
catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException)
{
    Console.Error.WriteLine(e.Message);
    return 2;
}
static int Usage()
{
    Console.Error.WriteLine("assemblylens analyze PATH [--format text|json|mermaid|html] [--strict]");
    return 2;
}
