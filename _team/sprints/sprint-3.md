# Sprint 3 — Account pages and Lost Reports API

Goal: users register, log in and log out **through the UI**; the Lost Report API works end to end for Students and Officers;
`NotificationFactory` exists. First sprint with pages: Razor page shells, all data through `/api/...` with the shared Fetch helper (TT-10).
The API rules table in `sprint-2.md` still applies; routes and pages are in `api-contract.md`. Every new API endpoint gets its 401/403 tests with the FR-05 access test helper.

Implementation order (LAQ-41 after LAQ-36 because its tests need the Lost Report endpoints):

| Order | Jira | Ticket | Owner | Depends on | Branch (in Laqeetha) |
|---|---|---|---|---|---|
| 1 | LAQ-29 | TT-10 Shared layout, role-based navigation, Fetch helper | Osama | TT-07 | `feature/LAQ-29-layout-fetch` |
| 2 | LAQ-37 | US-01 Student registration page | Osama | FR-01, TT-10 | `feature/LAQ-37-register-student-page` |
| 3 | LAQ-38 | US-02 Security Officer registration form | Osama | FR-02, US-01 | `feature/LAQ-38-register-officer-page` |
| 4 | LAQ-39 | US-03 Login page and role-based landing | Omar | FR-03, TT-10 | `feature/LAQ-39-login-page` |
| 5 | LAQ-40 | US-04 Logout from the navigation bar | Omar | FR-04, TT-10 | `feature/LAQ-40-logout-ui` |
| 6 | LAQ-31 | FR-06 Create Lost Report (API) | Omar | TT-05, TT-09, FR-05 | `feature/LAQ-31-create-lost-report` |
| 7 | LAQ-32 | FR-07 List own Lost Reports (API) | Omar | TT-05, FR-05 | `feature/LAQ-32-my-lost-reports` |
| 8 | LAQ-33 | FR-08 Edit own Open Lost Report (API) | Mostafa | FR-06 | `feature/LAQ-33-edit-lost-report` |
| 9 | LAQ-34 | FR-09 Delete own Open Lost Report (API) | Mostafa | FR-06 | `feature/LAQ-34-delete-lost-report` |
| 10 | LAQ-35 | FR-10 Mark Lost Report Resolved (API) | Mostafa | FR-06 | `feature/LAQ-35-resolve-lost-report` |
| 11 | LAQ-36 | FR-11 Officer read-only view of all Lost Reports (API) | Mostafa | FR-06 | `feature/LAQ-36-officer-lost-reports` |
| 12 | LAQ-41 | US-05 Access control acceptance (tests only) | Omar | FR-05, FR-06..11 | `feature/LAQ-41-access-acceptance` |
| 13 | LAQ-28 | TT-06 NotificationFactory (Factory pattern) | Omar | TT-02 | `feature/LAQ-28-notification-factory` |

## New rules for this sprint
| Topic | Rule |
|---|---|
| Lists | `{ "items": [ ... ] }`; empty list = 200 with `"items": []`; no pagination |
| Dates | `YYYY-MM-DD`; timestamps ISO 8601 UTC |
| Created | 201 with a `Location` header |
| LostReport shape | `{ id, itemName, description, location, dateLost, status, createdAt }`. Officer responses add `owner: { firstName, lastName, studentId }` |
| Text limits | itemName ≤ 100, description ≤ 1000, location ≤ 100 |
| Lost Report rules | BR-03 only Students create; BR-04 owner-only edit/delete/resolve while Open, Resolved is final; BR-05 mandatory fields, date not in the future |
| Pages | Validation errors next to the field in plain language (NFR-06). API data inserted as text, never raw HTML (NFR-04) |
| Landing pages | Student → `/FoundItems`, Officer → `/FoundItems/Manage`. Built in Sprint 4/5; here they are placeholder views with the right role requirement |

---

## LAQ-29 · TT-10 Shared layout, navigation, Fetch helper (Osama)
1. _Layout with a navigation bar (PG-16) showing links by role:
   - Anonymous: Login, Register.
   - Student: Found Items (catalog), My Lost Reports, My Claims, Notifications (unread-counter placeholder, markup and style only).
   - SecurityOfficer: Found Items Management, Lost Reports, Claims Review.
   - Authenticated: a Logout control (markup only; working action is US-04). Links may point to planned routes.
2. The anti-forgery token available to JavaScript on every page (meta tag or the TT-07 mechanism).
3. wwwroot/js/api.js, a shared Fetch helper: JSON + RequestVerificationToken header on POST/PUT/DELETE; loading state; field-level errors (from "errors") next to the matching input and a general failure message otherwise; on 401 redirect to /Account/Login; API data inserted with textContent only (NFR-04).
4. Simple clean CSS (no external UI framework).
5. One sample page that uses the helper; 401 redirect working; navigation correct per role.
Test: integration test that the layout renders the right links for anonymous, Student and Officer.

## LAQ-37 · US-01 Student registration page (Osama)
PG-01 at /Account/Register (anonymous only; authenticated users go to their landing page).
- Role selector Student / Security Officer; this ticket builds the Student form (US-02 adds the Officer form).
- Fields: First Name, Last Name, Student ID, Email, Password. Client-side required checks are a convenience; the server is the authority.
- Submits to POST /api/auth/register/student with the Fetch helper.
- 201: show "Account created" and go to Login (no automatic login).
- 400/409: field errors next to each field (duplicate Student ID or Email are field-specific).
AC-1 account created and can log in; AC-2 duplicate Student ID or Email shows a field-specific error; AC-3 empty mandatory field highlighted.

## LAQ-38 · US-02 Officer registration form (Osama)
Same /Account/Register page; "Security Officer" shows: First Name, Last Name, Email, Employee Number, Password. Submits to POST /api/auth/register/officer.
- Success: "Account created", go to Login.
- 400 REGISTRATION_REJECTED: ONE generic message (the API message), never a hint about which case.
- 409 duplicate Email next to the Email field. 400 validation next to the fields.

## LAQ-39 · US-03 Login page (Omar)
PG-02 at /Account/Login (anonymous only). Fields: Email, Password. Submits to POST /api/auth/login.
- 200: read "role" and do a full page navigation: Student → /FoundItems, SecurityOfficer → /FoundItems/Manage.
- 401 INVALID_CREDENTIALS: one generic message. 400: errors next to the fields.
- Create /FoundItems (Student only) and /FoundItems/Manage (Officer only) as placeholder pages with the correct role requirement.

## LAQ-40 · US-04 Logout (Omar)
Make the navigation Logout control work: POST /api/auth/logout through the Fetch helper, then navigate to /Account/Login.
Integration test for AC-2: after logout, a protected page redirects to login.

## LAQ-31 · FR-06 Create Lost Report (Omar) — service, API, tests
EP-05: POST /api/lost-reports. Student only (Officer → 403, BR-03). Anti-forgery required.
Request: { "itemName", "description", "location", "dateLost" }
201, Location: /api/lost-reports/{id}, LostReport shape with status "Open"; owner = caller from the cookie.
400 VALIDATION_FAILED for empty/blank fields, lengths, or dateLost in the future (IClock "today").
Rules in Business/Services (LostReportService), repository + unit of work from TT-05.
Tests: 201 Open + owner; 400 each empty field and future date; 403 Officer; 401 anonymous; 400 without anti-forgery.

## LAQ-32 · FR-07 List own Lost Reports (Omar)
EP-06: GET /api/lost-reports/my. Student only. 200 { "items": [...] } only the caller's reports, newest first; none → "items": [].
Tests: only own reports (two Students seeded); empty list; 403 Officer; 401 anonymous.

## LAQ-33 · FR-08 Edit own Open Lost Report (Mostafa)
EP-08: GET /api/lost-reports/{id}. Owner Student or any Officer; another Student → 403 (ICurrentUser); missing → 404. Officers get "owner".
EP-09: PUT /api/lost-reports/{id}. Owner Student only (other Student or Officer → 403). Anti-forgery. Body { itemName, description, location, dateLost }.
200 updated; 404 missing; 409 REPORT_RESOLVED if Resolved (unchanged); 400 invalid. Check order 401 → anti-forgery → role → 404 → ownership 403 → 400 → 409.
Tests for all these cases.

## LAQ-34 · FR-09 Delete own Open Lost Report (Mostafa)
EP-10: DELETE /api/lost-reports/{id}. Owner Student only. Anti-forgery.
204 while Open; 404 missing; 409 REPORT_RESOLVED when Resolved (report remains); 403 non-owner. Tests for each case.

## LAQ-35 · FR-10 Mark Lost Report Resolved (Mostafa)
EP-11: POST /api/lost-reports/{id}/resolve. Owner Student only. Anti-forgery. No body.
200 with status "Resolved" (only Open → Resolved; final). 404; 409 REPORT_RESOLVED if already Resolved; 403 non-owner.
Tests: Open → Resolved; again → 409; after Resolved, EP-09 and EP-10 return 409 and nothing changes; 403 non-owner.

## LAQ-36 · FR-11 Officer views all Lost Reports (Mostafa)
EP-07: GET /api/lost-reports. Officer only. 200 { "items": [ shape + owner ] } all reports newest first. Officer gets 403 on EP-09, EP-10, EP-11.
Tests: Officer sees all with owner; Student → 403; Officer write attempts → 403.

## LAQ-41 · US-05 Access control acceptance (Omar) — tests only
AC-1 unauthenticated protected API → 401. AC-2 Student requesting another Student's Lost Report → 403, no data.
AC-3 Student calling an Officer-only operation → 403, nothing changes. AC-4 Officer calling a Student-only operation → 403, nothing changes.
Use the FR-05 helper and the Lost Report endpoints. Also confirm: protected page while logged out redirects to login; wrong role shows access denied.

## LAQ-28 · TT-06 NotificationFactory (Omar)
Business/Factories/NotificationFactory + INotificationFactory (DI) building Notification entities from a Claim and outcome:
ClaimApproved, ClaimRejected, ClaimClosed; RecipientId = Claim.ClaimantId; ClaimId; IsRead = false; CreatedAt from IClock.
Text is NOT stored (API-D6): one place (NotificationMessages) returns the fixed display text per type, including the fixed rejection message.
Add a docs/patterns.md section on the Factory pattern. Unit tests for the three types and the messages.
