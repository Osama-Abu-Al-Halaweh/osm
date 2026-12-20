# Sprint 5 — Catalog UI and Claims

Goal (Jira): students browse, search and claim; officers review Claims; item-row lock works.
Read `api-contract.md` and the API rules in `sprint-2.md` / `sprint-3.md`. Same API-ticket and Story rules as Sprint 4.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-55 | TT-13 Item-row lock shared by Submit Claim and Approve Claim | Omar | TT-03, TT-05 | `feature/LAQ-55-item-row-lock` |
| 2 | LAQ-56 | FR-16 Submit Claim (API) | Omar | FR-12, TT-13 | `feature/LAQ-56-submit-claim` |
| 3 | LAQ-57 | FR-17 List own Claims (API) | Mostafa | FR-16 | `feature/LAQ-57-my-claims` |
| 4 | LAQ-58 | FR-18 Officer Claims review list and details (API) | Mostafa | FR-16 | `feature/LAQ-58-claims-review-api` |
| 5 | LAQ-59 | US-14 Delete Found Item with confirmation | Mostafa | FR-14, US-16 | `feature/LAQ-59-delete-found-item-ui` |
| 6 | LAQ-60 | US-15 Student catalog with search and filters | Osama | FR-15, TT-10 | `feature/LAQ-60-student-catalog-page` |
| 7 | LAQ-61 | US-17 Item details page and Claim form | Osama | FR-16, FR-15, TT-10 | `feature/LAQ-61-item-details-claim-page` |
| 8 | LAQ-62 | US-18 My Claims page | Mostafa | FR-17, TT-10 | `feature/LAQ-62-my-claims-page` |
| 9 | LAQ-63 | US-19 Claims Review list and Claim details page | Osama | FR-18, TT-10 | `feature/LAQ-63-claims-review-page` |

---

## LAQ-55 · TT-13 Item-row lock — Omar
SQL Server mechanism so that Submit Claim and Approve Claim take conflicting exclusive locks on the same FoundItem row as their FIRST data access,
held until commit or rollback, in the documented order (item row, then Claim rows) (SRS 3.1.8, 3.2.7).
Implement it as a repository method used inside the IUnitOfWork transaction (e.g. a parameterized `SELECT ... WITH (UPDLOCK, ROWLOCK, HOLDLOCK)` through EF Core `FromSql` with parameters — never string-built SQL).
It serves FR-16 now and FR-19 in Sprint 6. Done when: an integration test proves two concurrent transactions on the same item run one after the other.
The final Approve/Approve and Submit/Approve tests are completed under FR-19.

## LAQ-56 · FR-16 Submit Claim (API) — Omar
EP-17. A Student submits a Claim with mandatory proof details on an Available Found Item; saved Pending; rejected if the Student already has a Pending Claim on that item.
Done when: 201 Pending linked to the caller and the item; 400 for empty proof details; 409 ITEM_NOT_AVAILABLE; 409 CLAIM_ALREADY_PENDING; a new Claim after Rejected or Closed is accepted while the item is Available; an Officer gets 403; the operation takes the TT-13 item-row lock first.

## LAQ-57 · FR-17 List own Claims (API) — Mostafa
EP-18 and EP-20. A Student views their own Claims with item name, Claim status and the item's current status.
Done when: 200 returns only the caller's Claims with item name, Claim status and current item status (including Reserved and Returned); GET by id returns 403 and no data for another Student's Claim; Officers can read EP-20 (used by FR-18).

## LAQ-58 · FR-18 Officer Claims review list and details (API) — Mostafa
EP-19 (reuses EP-20). Officer views all Claims, filters by status, and sees proof details with the Found Item and the claimant's name and Student ID.
Done when: 200 lists all Claims with an optional status filter (400 for an unknown status); GET by id returns proof details, item and claimant name and Student ID; a Student calling EP-19 gets 403.

## LAQ-59 · US-14 Delete Found Item with confirmation — Mostafa
Delete action with confirmation on PG-10, uses EP-16. AC-1 Available, no Claims → removed. AC-2 has a Claim in any status → rejected (ITEM_HAS_CLAIMS message), item and Claims remain. AC-3 Reserved or Returned → rejected.

## LAQ-60 · US-15 Student catalog with search and filters — Osama
PG-03 /FoundItems (replace the placeholder), uses EP-13. AC-1 only Available items. AC-2 keyword matches Item Name or Description. AC-3 Location or Date Found range filters show matching Available items. Each item links to PG-04.

## LAQ-61 · US-17 Item details page and Claim form — Osama
PG-04 /FoundItems/Details/{id}, uses EP-14 and EP-17. AC-1 Available item, no Pending Claim → Claim saved Pending. AC-3 empty proof → not saved, error shown. Show the CLAIM_ALREADY_PENDING and ITEM_NOT_AVAILABLE messages.
Also verify US-12 AC-3 on this page: a Student sees only Item Name, Description, Location, Date Found and status.

## LAQ-62 · US-18 My Claims page — Mostafa
PG-05 /Claims/My, uses EP-18. AC-1 only my Claims with item name, Claim status and current item status. AC-2 Reserved or Returned items still show the item name and current status.

## LAQ-63 · US-19 Claims Review list and Claim details page — Osama
PG-12 /Claims/Review (status filter) and PG-13 /Claims/Review/{id}, uses EP-19 and EP-20. AC-1 all Claims, filter by status. AC-2 details show proof details, the Found Item and the claimant's name and Student ID.
Leave clear places on PG-13 for the Approve (US-20) and Reject (US-21) actions; do not implement them here.
