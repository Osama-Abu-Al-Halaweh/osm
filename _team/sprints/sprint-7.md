# Sprint 7 — Verification

Goal (Jira): access matrix, NFR-04 and NFR-06 checks. Phase 4 tickets (TT-15, TT-17 to TT-22) stay in the Jira backlog
until the Phase 4 instructions are confirmed; do NOT implement them in this sprint.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-79 | TT-23 Verify access matrix completeness, NFR-04 and NFR-06 | Omar | FR-01..FR-22, US-01..US-23, TT-10 | `feature/LAQ-79-verification` |

## LAQ-79 · TT-23 Verification — Omar
1. Access matrix (FR-05, SRS 2.2.4): confirm every endpoint EP-01 to EP-26 (see `api-contract.md`) has its 401/403 tests; add any that are missing using the FR-05 access helper.
2. NFR-04: integration tests that send `' OR 1=1 --` and `<script>alert(1)</script>` as text in the text inputs and verify they are stored and returned as plain text; check the pages insert API data with textContent only.
3. NFR-06: the main operations (create Lost Report, submit Claim, approve or reject Claim, record Handover) are reachable within 3 clicks from the user's landing page, and every validation error is shown next to its field in plain language.
Record the results in `docs/verification/tt-23-results.md` (table: check, how it was verified, result).
Done when: the three checks are documented as passed, or each failure is listed as a new ticket to raise (title + description) in that file.
