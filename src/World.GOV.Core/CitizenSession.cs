namespace World.GOV.Core.Government;

public enum CitizenAction { File, Retry, Extend, RetryAgain, Refer, Pay, Review, Complain, Appeal, AttachA, Submit }
public enum CitizenStage { Ready, Missing, Deferred, Extended, Exhausted, Referred, Paid, Refused, Complaint, FormB, CompleteForms, Approved }

public sealed record CitizenReceipt(int Number, CitizenAction Action, CitizenStage Result, DateOnly Deadline, decimal Balance);

/// <summary>One fictional application per mounted page. No clock, store, import or publication authority.</summary>
public sealed class CitizenSession
{
    public const string Reference = "SIM-APP-001";
    public const int MaxActions = 11;
    private readonly List<CitizenReceipt> journal = [];
    public IReadOnlyList<CitizenReceipt> Receipts => journal.AsReadOnly();
    public CitizenStage Stage { get; private set; }
    public DateOnly Deadline { get; private set; } = new(2027, 1, 1);
    public decimal Balance { get; private set; } = CitizenApplication.OpeningBalance;
    public int Failures { get; private set; }

    public IReadOnlyList<CitizenAction> Choices => Stage switch
    {
        CitizenStage.Ready => [CitizenAction.File],
        CitizenStage.Missing => [CitizenAction.Refer, CitizenAction.Retry],
        CitizenStage.Deferred => [CitizenAction.Extend],
        CitizenStage.Extended => [CitizenAction.Refer, CitizenAction.RetryAgain],
        CitizenStage.Exhausted => [CitizenAction.Refer],
        CitizenStage.Referred => [CitizenAction.Pay],
        CitizenStage.Paid => [CitizenAction.Review],
        CitizenStage.Refused => [CitizenAction.Complain],
        CitizenStage.Complaint => [CitizenAction.Appeal],
        CitizenStage.FormB => [CitizenAction.AttachA],
        CitizenStage.CompleteForms => [CitizenAction.Submit],
        _ => []
    };

    // The rendered receipt count guards against stale callbacks, including repeated clicks.
    public bool TryApply(int revision, CitizenAction action)
    {
        if (revision != journal.Count || revision >= MaxActions || !Choices.Contains(action)) return false;
        switch (action)
        {
            case CitizenAction.File:
                Stage = InstitutionalDependencies.HasCycle(CitizenApplication.Checklist())
                    ? CitizenStage.Missing : CitizenStage.Referred;
                break;
            case CitizenAction.Retry:
            case CitizenAction.RetryAgain:
                Stage = CitizenApplication.CounterClosed(++Failures) ? CitizenStage.Exhausted : CitizenStage.Deferred;
                break;
            case CitizenAction.Extend:
                Deadline = Deadline.AddYears(1);
                Stage = CitizenStage.Extended;
                break;
            case CitizenAction.Refer:
                Stage = CitizenStage.Referred;
                break;
            case CitizenAction.Pay:
                Balance = CitizenApplication.CalculateFees()["Closing balance"];
                Stage = CitizenStage.Paid;
                break;
            case CitizenAction.Review:
                Stage = CitizenApplication.CounterClosed(Failures) ? CitizenStage.Refused : CitizenStage.FormB;
                break;
            case CitizenAction.Complain:
                Stage = CitizenStage.Complaint;
                break;
            case CitizenAction.Appeal:
                Stage = CitizenStage.FormB;
                break;
            case CitizenAction.AttachA:
                Stage = CitizenStage.CompleteForms;
                break;
            case CitizenAction.Submit:
                Stage = CitizenStage.Approved;
                break;
            default:
                return false;
        }

        journal.Add(new(journal.Count + 1, action, Stage, Deadline, Balance));
        return true;
    }
}
