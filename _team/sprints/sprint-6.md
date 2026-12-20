# Sprint 6 — Decisions, notifications and handover

Goal (Jira): the full workflow works end to end for both actors.
Read `api-contract.md` and the API rules in `sprint-2.md` / `sprint-3.md`. Same API-ticket and Story rules as Sprint 4.

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-64 | FR-19 Approve Claim (API) | Omar | FR-16, TT-13, TT-06 | `feature/LAQ-64-approve-claim` |
| 2 | LAQ-65 | FR-20 Reject Claim (API) | Mostafa | FR-16, TT-06 | `feature/LAQ-65-reject-claim` |
| 3 | LAQ-66 | FR-21 Notifications list, unread count, mark as read (API) | Mostafa | TT-06 | `feature/LAQ-66-notifications-api` |
| 4 | LAQ-67 | FR-22 Record Handover (API) | Osama | FR-19 | `feature/LAQ-67-record-handover` |
| 5 | LAQ-68 | US-20 Approve Claim action | Omar | FR-19, US-19 | `feature/LAQ-68-approve-claim-ui` |
| 6 | LAQ-69 | US-21 Reject Claim action | Osama | FR-20, US-19 | `feature/LAQ-69-reject-claim-ui` |
| 7 | LAQ-70 | US-22 Notifications page and unread counter | Mostafa | FR-21, TT-10 | `feature/LAQ-70-notifications-page` |
| 8 | LAQ-71 | US-23 Handover page with Confirm Recipient Identity | Osama | FR-22, US-19 | `feature/LAQ-71-handover-page` |

---

## LAQ-64 · FR-19 Approve Claim (API) — Omar
EP-21. Approve a Pending Claim whose item is still Available: Claim → Approved, item → Reserved, every other Pending Claim on the item → Closed, a ClaimApproved or ClaimClosed notification for each affected Student (BR-13, BR-14, BR-15).
Done when: one transaction that FIRST takes the TT-13 item-row lock: item Reserved, Claim Approved with the reviewer (and ReviewedAt) from the session, other Pending Claims Closed, ClaimApproved and ClaimClosed notifications created through NotificationFactory; 409 when the Claim is not Pending (CLAIM_NOT_PENDING) or the item is not Available (ITEM_NOT_AVAILABLE), nothing changes; integration test: two simultaneous approvals leave exactly one Approved Claim and the other Closed with a ClaimClosed notification (NFR-08); integration test: simultaneous Submit and Approve never leave a Pending Claim on a Reserved item.

## LAQ-65 · FR-20 Reject Claim (API) — Mostafa
EP-22. Reject a Pending Claim: Claim → Rejected, one ClaimRejected notification with the fixed message.
Done when: Claim Rejected with reviewer and time from the session; item status unchanged; one ClaimRejected notification through NotificationFactory; 409 CLAIM_NOT_PENDING when not Pending; a Student gets 403.

## LAQ-66 · FR-21 Notifications API — Mostafa
EP-23, EP-24, EP-25. A Student views own notifications newest first with an unread count, and marks them as read.
Done when: list newest first with the unread count; a separate unread-count endpoint; marking as read keeps the notification in the history; 403 for another Student's notification; an Officer gets 403. Tests use seeded notifications.

## LAQ-67 · FR-22 Record Handover (API) — Osama
EP-26. Record a Handover for a Reserved item's Approved Claim only after "Confirm Recipient Identity"; record Claim, Officer and time; item → Returned (BR-16, BR-17, API-D5).
Done when: 201 with a Handover recording the Claim, the Officer from the session and the time; the item becomes Returned in the same transaction; 400 HANDOVER_NOT_CONFIRMED unless identityConfirmed is true; 409 CLAIM_NOT_APPROVED or ITEM_NOT_RESERVED; no Student ID is accepted as input; a Student gets 403.

## LAQ-68 · US-20 Approve Claim action — Omar
Approve action with confirmation and conflict messages on PG-13, uses EP-21. AC-1 Pending + Available → Approved, item Reserved (show success, refresh details). Conflicts show the API message.

## LAQ-69 · US-21 Reject Claim action — Osama
Reject action on PG-13, uses EP-22. AC-1 Pending → Rejected (show success, refresh details). Not Pending → show the API message.

## LAQ-70 · US-22 Notifications page and unread counter — Mostafa
PG-09 /Notifications (EP-23, EP-25) and the working unread counter in the navigation bar: exactly ONE call to EP-24 per page load, no timers.
AC-1 newest first with the unread count. AC-2 mark as read → shown as read, count decreases. AC-3 read notifications stay in the history.

## LAQ-71 · US-23 Handover page with Confirm Recipient Identity — Osama
PG-14 /Handovers/Create/{claimId} (linked from PG-13 for Approved Claims), uses EP-20 and EP-26. Read-only recipient display (name, Student ID) and a "Confirm Recipient Identity" action.
AC-1 after pressing Confirm Recipient Identity → Handover recorded, item Returned. AC-2 without confirming → nothing recorded, item stays Reserved (the complete button is disabled until confirmed, and the API still enforces it).
