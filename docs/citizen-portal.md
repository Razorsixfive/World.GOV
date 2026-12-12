# Citizen portal

Open Government → Government services → Citizen portal at `government/citizen`. On small screens, expand Government sections first. This is a fictional building permit desk. No real authority receives an application. There are no personal details to enter or real fees to pay.

## Try two outcomes

1. Apply for the permit. BPA requires FORM-A before issuing FORM-B and FORM-B before issuing FORM-A. Refer the case to MFA straight away. Review the fees, pay from the fictional balance and request a decision. With the counter open, BPA issues a provisional FORM-B. Use it to obtain FORM-A and submit both. Download the fictional permit or the complete case.
2. Reset and apply again. Request FORM-B again and accept the one-year extension from DEA. At this point an early referral still works. Use the final retry instead. The counter closes. Refer the case, pay and request the written decision. BPA refuses the permit. Complain about the circular checklist and appeal the refusal to DOJ. The exception allows you to obtain both forms and finish.

The clock is fixed. The deadline starts on 2027-01-01 and the extension moves it to 2028-01-01. It records a change in the case and never triggers a live timer. MFA charges 10%, 5% and 2% of successive balances, rounding each fee to two decimal places with ties to even. Starting at 100.25, the desk charges 10.02, 4.51 and 1.71, leaving 84.01. No refund or second payment is offered.

## Keep a copy

Every accepted action produces a numbered receipt with the decision, deadline and balance. Download the case after any step. The permit is available only after approval. Both are fictional UTF-8 text files, each limited to 8 KiB. They cannot be imported. The reference `SIM-APP-001` identifies this example and repeats across runs. Replay by following the actions in order.

Language changes retain the case and translate the receipts. Use Tab and Enter to choose an action. Focus returns to the decision after each step. Reset, refresh or leave the page to discard the case. Going back from another portal page starts a fresh case. Separate tabs have separate cases. Previously downloaded files remain on your device.

The [monthly application](institutional-dysfunction.md) continues to report its original findings. The exception and successful permit belong only to the local desk. See [the architecture decision](architecture/ADR-023-citizen-portal.md) for limits and [the verification report](specifications/revision-5.11-implementation.md) for browser checks.
