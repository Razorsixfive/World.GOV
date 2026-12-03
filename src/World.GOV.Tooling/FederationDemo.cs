using System.Diagnostics;
using World.GOV.Core.Federation;

namespace World.GOV.Tooling;

public sealed record FederationDemoStep(string Name, FederationDelivery Delivery);

public sealed record FederationDemoResult(int Seed, string RelationshipId, FederationManifest First,
    FederationManifest Second, IReadOnlyList<FederationDemoStep> Exchange, FederationSnapshot FirstState,
    FederationSnapshot SecondState);

public static class FederationDemo
{
    public static FederationDemoResult Run(string repositoryRoot, int seed)
    {
        var (first, second) = CreatePair(repositoryRoot, seed);
        var exchange = new List<FederationDemoStep>();
        var start = ContentFixture.Epoch;

        first.RequestRecognition(second, start);
        second.RequestRecognition(first, start);
        first.ApproveRecognition(start);
        var firstRecognition = first.Prepare(FederationMessageType.Recognition, "recognition-a", start);
        Deliver("one-sided recognition", first, second, firstRecognition, start, FederationDeliveryStatus.MutualRecognitionPending);
        second.ApproveRecognition(start.AddSeconds(1));
        Deliver("recognition after peer approval", first, second, firstRecognition, start.AddSeconds(1), FederationDeliveryStatus.Accepted);
        Send("reciprocal recognition", second, first, FederationMessageType.Recognition, "recognition-b", start.AddSeconds(2));
        first.EstablishRelations(start.AddSeconds(3));
        second.EstablishRelations(start.AddSeconds(3));

        var statement = Send("public fictional statement", first, second, FederationMessageType.Statement, "statement-a",
            start.AddSeconds(4), new("The scheduling office has scheduled a discussion on scheduling."));
        Deliver("exact replay", first, second, statement, start.AddSeconds(5), FederationDeliveryStatus.Replay);
        Send("bounded disagreement", second, first, FederationMessageType.Disagreement, "disagreement-b",
            start.AddSeconds(6), new("The calendar office requests a committee on whether the discussion has been scheduled.",
                "statement-a"));
        var delayed = first.Prepare(FederationMessageType.Statement, "delayed-a", start.AddSeconds(7),
            new("A second scheduling discussion is awaiting the first."));
        Send("withdrawal", first, second, FederationMessageType.Withdrawal, "withdrawal-a", start.AddSeconds(8));
        Deliver("delayed statement after withdrawal", first, second, delayed, start.AddSeconds(9), FederationDeliveryStatus.Closed);
        Deliver("retained receipt after withdrawal", first, second, statement, start.AddDays(2), FederationDeliveryStatus.Replay);

        return new(seed, first.RelationshipId, first.Manifest, second.Manifest, exchange, first.Snapshot(), second.Snapshot());

        byte[] Send(string name, FederationInstance from, FederationInstance to, FederationMessageType type,
            string id, DateTimeOffset at, FederationPayload? payload = null)
        {
            var bytes = from.Prepare(type, id, at, payload);
            Deliver(name, from, to, bytes, at, FederationDeliveryStatus.Accepted);
            return bytes;
        }

        void Deliver(string name, FederationInstance from, FederationInstance to, byte[] bytes, DateTimeOffset at,
            FederationDeliveryStatus expected)
        {
            var delivery = to.ReceiveMock(from, bytes, at);
            if (delivery.Status != expected) throw new InvalidOperationException($"Federation demonstration failed at {name}: {delivery.Status}.");
            exchange.Add(new(name, delivery));
        }
    }

    public static object Benchmark(string repositoryRoot, int seed)
    {
        return new { seed, samples = Enumerable.Range(1, 4).Select(Sample).ToArray() };

        object Sample(int sample)
        {
            var clock = Stopwatch.StartNew();
            var (first, second) = CreatePair(repositoryRoot, seed);
            var setupMs = Elapsed();
            var at = ContentFixture.Epoch;
            first.RequestRecognition(second, at);
            second.RequestRecognition(first, at);
            first.ApproveRecognition(at);
            second.ApproveRecognition(at);
            Send(first, second, FederationMessageType.Recognition, "recognition-a");
            Send(second, first, FederationMessageType.Recognition, "recognition-b");
            first.EstablishRelations(at);
            second.EstablishRelations(at);
            var consentMs = Elapsed();
            var packet = Send(first, second, FederationMessageType.Statement, "statement-0");
            var firstDeliveryMs = Elapsed();
            Receive(first, second, packet, FederationDeliveryStatus.Replay, 0);
            var replayMs = Elapsed();
            var limit = FederationInstance.DataMessagesPerDirection;
            for (var index = 0; index < limit; index++)
            {
                var id = FormattableString.Invariant($"statement-{index}");
                if (index != 0) Send(first, second, FederationMessageType.Statement, id);
                Send(second, first, FederationMessageType.Statement, id);
            }
            var rejected = 0;
            foreach (var endpoint in new[] { first, second })
            {
                try { endpoint.Prepare(FederationMessageType.Statement, "overflow", at, new("Synthetic limit check.")); }
                catch (InvalidOperationException e) when (e.Message.Contains("capacity", StringComparison.Ordinal)) { rejected++; }
            }
            if (rejected != 2) throw new InvalidDataException("Federation admitted data beyond the directional capacity.");
            var saturationMs = Elapsed();
            Send(first, second, FederationMessageType.Suspension, "suspension-a");
            var withdrawal = Send(first, second, FederationMessageType.Withdrawal, "withdrawal-a");
            var withdrawalMs = Elapsed();
            Receive(first, second, packet, FederationDeliveryStatus.Replay, 0);
            var left = first.Snapshot();
            var right = second.Snapshot();
            if (left.Relation != FederationRelation.Withdrawn || right.Relation != FederationRelation.Withdrawn ||
                left.Receipts.Count != limit + 1 || right.Receipts.Count != limit + 3 ||
                new[] { left, right }.Any(item => item.GovernmentAudit.Count != limit || item.ApprovedReports != 0 ||
                    item.Outbox != 0 || item.Pending != 0))
                throw new InvalidDataException("Federation controls or retained receipts differed from the bounded inventory.");
            using var process = Process.GetCurrentProcess();
            return new
            {
                sample, setupMs, consentMs, firstDeliveryMs, replayMs, saturationMs, withdrawalMs,
                statementBytes = packet.Length, withdrawalBytes = withdrawal.Length, messagesPerDirection = limit, rejected,
                firstReceipts = left.Receipts.Count, secondReceipts = right.Receipts.Count,
                receiptHash = FederationWire.Digest(FederationWire.Write(left.Receipts.Concat(right.Receipts).ToArray())),
                peakWorkingSetBytes = process.PeakWorkingSet64
            };

            double Elapsed()
            {
                var elapsed = clock.Elapsed.TotalMilliseconds;
                clock.Restart();
                return elapsed;
            }

            byte[] Send(FederationInstance from, FederationInstance to, FederationMessageType type, string id)
            {
                var data = type == FederationMessageType.Statement;
                var bytes = from.Prepare(type, id, at, data ? new("Synthetic scale statement.") : null);
                Receive(from, to, bytes, FederationDeliveryStatus.Accepted, data ? 1 : 0);
                return bytes;
            }

            void Receive(FederationInstance from, FederationInstance to, byte[] bytes, FederationDeliveryStatus expected, int operations)
            {
                var result = to.ReceiveMock(from, bytes, at);
                if (result.Status != expected || result.Operations != operations)
                    throw new InvalidDataException($"Unexpected federation delivery: {result.Status}, {result.Operations} operations.");
            }
        }
    }

    private static (FederationInstance First, FederationInstance Second) CreatePair(string repositoryRoot, int seed)
    {
        var schemas = Path.Combine(repositoryRoot, "schemas");
        var label = FormattableString.Invariant($"mock-{unchecked((uint)seed):x8}");
        var repositoryId = 2L * unchecked((uint)seed) + 1;
        var firstManifest = new FederationManifest(1, $"{label}-a", "Synthetic Scheduling Office", repositoryId,
            $"https://worldgov-federation.invalid/{label}/scheduling", 1, true);
        var secondManifest = new FederationManifest(1, $"{label}-b", "Synthetic Calendar Office", repositoryId + 1,
            $"https://worldgov-federation.invalid/{label}/calendar", 1, true);
        var firstBytes = FederationWire.Write(firstManifest);
        var secondBytes = FederationWire.Write(secondManifest);
        return (new(schemas, firstBytes, secondBytes, label), new(schemas, secondBytes, firstBytes, label));
    }
}
