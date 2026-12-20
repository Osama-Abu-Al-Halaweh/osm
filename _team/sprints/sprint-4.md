# Sprint 4 — Lost Reports UI and Found Items

Goal (Jira): students manage reports on screen, officers manage Found Items, catalog API works.
Read `api-contract.md` (routes, shapes, pages) and the API rules in `sprint-2.md` / `sprint-3.md`.
Every API ticket: service rules in Business/Services, thin controller in Controllers/Api, unit tests with mocked repositories,
integration tests for status codes and 401/403 (FR-05 access helper). Every Story: page only (see page rules in api-contract.md).

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-42 | FR-12 Register Found Item (API) | Osama | TT-05, FR-05 | `feature/LAQ-42-register-found-item` |
| 2 | LAQ-45 | FR-15 Browse, search and filter Found Items (API) | Osama | FR-12 | `feature/LAQ-45-browse-found-items` |
| 3 | LAQ-43 | FR-13 Edit Available Found Item (API) | Omar | FR-12 | `feature/LAQ-43-edit-found-item` |
| 4 | LAQ-44 | FR-14 Delete Found Item (API) | Omar | FR-12 | `feature/LAQ-44-delete-found-item` |
| 5 | LAQ-46 | US-06 Create Lost Report page | Mostafa | FR-06, TT-10 | `feature/LAQ-46-create-lost-report-page` |
| 6 | LAQ-47 | US-07 My Lost Reports page | Mostafa | FR-07, TT-10 | `feature/LAQ-47-my-lost-reports-page` |
| 7 | LAQ-48 | US-08 Edit Lost Report form | Mostafa | FR-08, US-06 | `feature/LAQ-48-edit-lost-report-page` |
| 8 | LAQ-49 | US-09 Delete Lost Report with confirmation | Mostafa | FR-09, US-07 | `feature/LAQ-49-delete-lost-report-ui` |
| 9 | LAQ-50 | US-10 Mark Lost Report as Resolved | Mostafa | FR-10, US-07 | `feature/LAQ-50-resolve-lost-report-ui` |
| 10 | LAQ-51 | US-11 Officer read-only Lost Reports page | Mostafa | FR-11, TT-10 | `feature/LAQ-51-officer-lost-reports-page` |
| 11 | LAQ-52 | US-12 Register Found Item form | Osama | FR-12, TT-10 | `feature/LAQ-52-register-found-item-page` |
| 12 | LAQ-54 | US-16 Officer Found Items Management list | Omar | FR-15, TT-10 | `feature/LAQ-54-found-items-manage-page` |
| 13 | LAQ-53 | US-13 Edit Found Item form | Omar | FR-13, US-12, US-16 | `feature/LAQ-53-edit-found-item-page` |

---

## LAQ-42 · FR-12 Register Found Item (API) — Osama
EP-12. Officer registers a Found Item with Item Name, Description, Location, Date Found; saved with status Available.
Students never see Found Item information beyond these four fields and the status (BR-08).
Done when: 201 saved as Available; 400 for an empty field or a future Date Found; a Student gets 403; Student-facing responses contain only the four fields and the status.

## LAQ-45 · FR-15 Browse, search and filter Found Items (API) — Osama
EP-13 and EP-14. Filter by keyword (Item Name, Description), Location, Date Found range (API-D9). Students see only Available; Officers see all statuses.
Done when: Student receives only Available items; Officer receives all statuses; keyword, location and date range combine; 400 for invalid dates or dateFrom after dateTo; empty result returns 200; GET by id returns 404 to a Student for a non-Available item; the Student response has only the five fields (US-12 AC-3 test lives here). The NFR-05 timing check is NOT done here (TT-20).

## LAQ-43 · FR-13 Edit Available Found Item (API) — Omar
EP-15. Edit only while status is Available.
Done when: 200 for an Available item; 409 ITEM_NOT_AVAILABLE for Reserved or Returned (item unchanged); 400 for invalid data; a Student gets 403; the update is conditional on status Available.

## LAQ-44 · FR-14 Delete Found Item (API) — Omar
EP-16. Delete only if Available AND no Claims in any status.
Done when: 204 only when Available with no Claims; 409 ITEM_NOT_AVAILABLE (checked first) or ITEM_HAS_CLAIMS otherwise, and the item and its Claims remain; a Student gets 403. Tests seed Claim rows directly (Claim endpoints come later).

## LAQ-46 · US-06 Create Lost Report page — Mostafa
PG-07 /LostReports/Create, uses EP-05.
AC-1 valid Item Name, Description, Location, Date Lost today or earlier → saved Open and mine. AC-2 empty mandatory field → not saved, error next to the field. AC-3 future Date Lost → not saved, error shown.

## LAQ-47 · US-07 My Lost Reports page — Mostafa
PG-06 /LostReports/My, uses EP-06. AC-1 only my reports with statuses. AC-2 no reports → empty state.

## LAQ-48 · US-08 Edit Lost Report form — Mostafa
PG-07 /LostReports/Edit/{id}, uses EP-08 and EP-09. AC-1 Open report: valid changes saved. AC-2 Resolved report: edit rejected (show the REPORT_RESOLVED message), unchanged.

## LAQ-49 · US-09 Delete Lost Report with confirmation — Mostafa
Delete action with confirmation on PG-06, uses EP-10. AC-1 Open → removed after confirmation. AC-2 Resolved → rejected, report remains.

## LAQ-50 · US-10 Mark Lost Report as Resolved — Mostafa
Resolve action on PG-06, uses EP-11. AC-1 Open → becomes Resolved. AC-2 Resolved → edit, delete or reopen attempts all rejected; no edit/delete/resolve controls are offered for Resolved reports.

## LAQ-51 · US-11 Officer read-only Lost Reports page — Mostafa
PG-15 /LostReports/All, uses EP-07 and EP-08. AC-1 all reports with owners and statuses. AC-2 no edit, delete or resolve actions on the page.

## LAQ-52 · US-12 Register Found Item form — Osama
PG-11 /FoundItems/Create (and the shared form used by the edit page in US-13), uses EP-12.
AC-1 valid data with Date Found today or earlier → saved Available. AC-2 the Description field (on the register AND edit forms) instructs: enter a general description without distinguishing features. AC-4 empty field or future date → not saved, error shown.

## LAQ-54 · US-16 Officer Found Items Management list — Omar
PG-10 /FoundItems/Manage (replace the placeholder), uses EP-13 as Officer. AC-1 items in Available, Reserved and Returned are shown. AC-2 keyword, Location and date-range filters show matching items in any status. Each row links to edit (US-13) when Available.

## LAQ-53 · US-13 Edit Found Item form — Omar
PG-11 /FoundItems/Edit/{id}, uses EP-14 and EP-15. AC-1 Available → changes stored. AC-2 Reserved or Returned → edit rejected (ITEM_NOT_AVAILABLE message), unchanged.
