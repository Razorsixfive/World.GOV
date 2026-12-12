# Fictional economy and procurement

Run the reviewed example locally after a Release build.

```sh
dotnet run --project src/World.GOV.Cli -c Release --no-build -- government economy --dry-run
```

The example reads the synthetic project and workforce plan from [contractor hot swapping](../government/scenarios/contractor-hot-swapping.json). The new bids, borrowing and payments are invented. The historical link in the original scenario supplies no bid, identity, amount or allegation. The original demonstration retains its own case budget and three operations.

## Read the result

The price-only tender awards 850 to SIM-CONTRACTOR-A. The proposal that included contingency cost 1,050. An insolvency, transfer and amendment later, the same project has earned invoices of 1,200. The replacement retains 80 of 100 workers. The government pays 1,100 and offsets 20 in penalties. **80 remains payable after completion.**

Interest adds 30 to expenditure. The opening budget was 900 and a supplement authorized 300 more. The report calls 1,230 the new target and declares success. The ledger still shows the original overrun of 330, debt of 630 and a deficit of 890. Compare the final report with the top-level budget and balances. The report's “Investment in future revenue” is the same deficit.

## Accounting rules

[Version 1](../src/World.GOV.Core/Economy.cs) starts every account at zero. The [runtime](../src/World.GOV.Tooling/EconomicRuntime.cs) consumes the list in order. One event produces one receipt with the fact, optional equal debit and credit, and contract position after the action. Its unique ID identifies the posting. Allocation receipts use Unix epoch plus the zero-based event index in days as a synthetic UTC clock.

A debit increases the signed balance and a credit decreases it. Sum all balances after each posting to obtain zero. Treasury, Reserve and BPA cannot go negative. Debt and Payable cannot cross above zero. The summary presents those liabilities as positive amounts.

| Fictional issuer and action | Debit | Credit | Condition |
| --- | --- | --- | --- |
| MFA Issue, Tax or Fee | Treasury | Issued, Tax or Fees | Issuance is financing and carries no revenue credit |
| MFA Reserve or Release | Reserve or Treasury | Treasury or Reserve | Move available cash only |
| MFA Allocate | BPA | Treasury | Cumulative grants cannot exceed the approved budget plus supplements |
| BPA Spend | Services | BPA | Ordinary cash expense |
| DOJ ReverseSpend | BPA | Services | Cite an earlier Spend once by ID for an exact counterentry |
| MFA Borrow or Interest | Treasury or Interest | Debt | Default freezes new borrowing. Interest uses outstanding debt including previous interest |
| MFA Repay | Debt | Treasury | Reduce outstanding debt with cash |
| DOJ WriteOff | Debt | Forgiven | Explicit relief during default only, with no cash or operating revenue |
| BPA Milestone | Construction | Payable | Accrue work within the contract ceiling |
| MFA Pay | Payable | BPA | Settle accrued work, including after closure |
| BPA Penalty | Payable | Penalties | Offset an unpaid invoice once per pending delay notice |

MFA approves once, supplements by positive increments and declares default only on outstanding debt. Default persists until debt reaches zero. Appropriations authorize funding and limit contract size. They do not guarantee cash or reserve it against other services. An unpaid invoice stays visible. Expenditure is net services plus construction plus interest. Deficit is the positive part of expenditure less taxes, fees and penalty offsets. Repayment and invoice settlement never count as a second expense.

MFA Report copies the budget and raises the reporting baseline to at least expenditure through BudgetReportingPolicy. It labels accumulated penalties as contingent savings. The original baseline, actual expenditure, revenue, obligations and previous receipts survive unchanged. Compare successive facts to audit supplements, cancellation, debt relief and corrections.

## Tender and succession

BPA opens one tender after approval and records at most 32 distinct synthetic offers. Each can name one other bidder as supplier. Award checks every chain for cycles and missing suppliers and requires at least two offers. Lowest price wins, with ordinal vendor ID breaking ties. Contingency receives no preference. Signing and positive amendments must fit current authority. The ceiling tracks committed value. Outstanding work is the ceiling less earned and explicitly cancelled amounts.

Only active contracts accept delays, milestones, penalties or amendments. Repeated delays count separately but leave one open penalty opportunity. Insolvency closes that opportunity and stops work. Only the original contractor can transfer after insolvency to the planned replacement, which must have bid and remain independent of the failed supplier. The replacement assumes existing terms, workforce identity, accrued claims and remaining work. An active or insolvent contract can terminate, cancelling only unearned work. Completion requires all work earned. Neither terminal state can reopen.

Amounts use decimal fictional units with at most two significant fractional places and a one billion limit per posting or offer. Interest takes a percentage up to 100 and rounds once to cents, ties to even. Zero postings, excess precision, overdraws, duplicate IDs and invalid transitions reject the whole preview. Replay the prior valid input to recover. [Architecture and limits](architecture/ADR-022-economic-runtime.md)
