using System.Globalization;
using World.GOV.Core.Government;

namespace World.GOV.Tooling;

/// <summary>Version 1 display references. Called only on detached state within the existing revision transaction.</summary>
public static class GovernmentCaseReferences
{
    public static GovernmentState Assign(GovernmentState state)
    {
        if (state.CaseReferenceVersion is not 0 and not 1) throw new InvalidOperationException("Unsupported case reference migration.");
        var occupied = state.Cases.Select(x => x.Id).Concat(state.Cases.Select(x => x.PublicReference).OfType<string>()).ToHashSet(StringComparer.Ordinal);
        foreach (var item in state.Cases.Where(x => x.PublicReference is null).OrderBy(x => x.CreatedAt).ThenBy(x => x.Id, StringComparer.Ordinal).ToArray())
        {
            var year = item.CreatedAt.UtcDateTime.Year.ToString("D4", CultureInfo.InvariantCulture);
            var number = state.CaseReferenceCounters.GetValueOrDefault(year);
            string reference;
            do
            {
                number = checked(number + 1);
                if (number > 999999) throw new InvalidOperationException("Public reference space exhausted; retain previous state.");
                reference = $"GOV-{year}-{number:D6}";
            } while (!occupied.Add(reference));
            state.CaseReferenceCounters[year] = number;
            state.Cases[state.Cases.FindIndex(x => x.Id == item.Id)] = item with { PublicReference = reference };
        }
        return state with { CaseReferenceVersion = 1 };
    }
}
