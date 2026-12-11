using System.Text.Json;
using World.GOV.Core;
using World.GOV.Tooling;

namespace World.GOV.Cli;

internal static class HistoricalCompilerCommand
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web) { WriteIndented = true, NewLine = "\n" };

    public static int Run(ContentCatalog catalog, string[] args)
    {
        var command = args[0].ToLowerInvariant();
        var op = command == "virtual" ? Positional(args, 1) : command;
        var argument = command == "virtual" ? 2 : 1;
        object result;
        if (op == "diff")
        {
            var (left, from) = Selection(Positional(args, argument));
            var (right, to) = Selection(Positional(args, argument + 1));
            ReadOptions(args, argument + 2, null);
            var compiler = HistoricalCompilerCatalog.Open(catalog);
            var first = compiler.Read(left);
            var second = first.CountryId.Equals(right, StringComparison.OrdinalIgnoreCase) ? first : compiler.Read(right);
            result = HistoricalCompiler.Compare(first, from, second, to);
        }
        else
        {
            var country = Positional(args, argument);
            var selector = op is "show" or "bisect" ? Positional(args, argument + 1) : null;
            var date = ReadOptions(args, argument + (selector is null ? 1 : 2), op is "compile" or "dependencies" ? "--at" : null);
            var input = HistoricalCompilerCatalog.Open(catalog).Read(country);
            result = op switch
            {
                "compile" => HistoricalCompiler.Compile(input, Date(date)),
                "dependencies" => HistoricalCompiler.Dependencies(input, Date(date)),
                "log" or "show" => VirtualHistoricalGit.Log(input, selector),
                "tag" => VirtualHistoricalGit.Tags(input),
                "fork" => VirtualHistoricalGit.Operations(input, "Fork"),
                "merge" => VirtualHistoricalGit.Operations(input, "Merge"),
                "revert" => VirtualHistoricalGit.Operations(input, "Revert"),
                "cherry-pick" => VirtualHistoricalGit.Operations(input, "CherryPick"),
                "bisect" => VirtualHistoricalGit.Bisect(input, HistoricalNodeRef.Parse(selector) ??
                    throw new ArgumentException("Bisect requires a typed historical node in KIND:ID form.")),
                _ => throw new ArgumentException($"Unknown historical operation {op}.")
            };
        }
        Console.Write(JsonSerializer.Serialize(result, Json) + "\n");
        return 0;
    }

    private static string Positional(string[] args, int index) =>
        args.ElementAtOrDefault(index) is { Length: > 0 } value && !value.StartsWith("--", StringComparison.Ordinal)
            ? value : throw new ArgumentException("Missing historical command argument. See worldgov help.");

    private static HistoricalQuery Date(string? value) => HistoricalQuery.TryParse(value, out var query)
        ? query : throw new ArgumentException("A date must use YYYY or YYYY-MM-DD. Prefix BCE years with a minus sign.");

    private static (string Country, HistoricalQuery Date) Selection(string value)
    {
        var separator = value.IndexOf('@');
        if (separator <= 0) throw new ArgumentException("Both diff selections must use COUNTRY@DATE.");
        return (value[..separator], Date(value[(separator + 1)..]));
    }

    private static string? ReadOptions(string[] args, int index, string? valueOption)
    {
        var options = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        while (index < args.Length)
        {
            var option = args[index++];
            if (!string.Equals(option, "--root", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(option, valueOption, StringComparison.OrdinalIgnoreCase) ||
                !options.TryAdd(option, Positional(args, index++)))
                throw new ArgumentException($"Unexpected or repeated option {option}.");
        }
        return valueOption is null ? null : options.GetValueOrDefault(valueOption);
    }
}
