# API and page contract (Sprints 3–7)

Source: SRS 3.3 as reflected in the Jira tickets and the approved API decisions (API-D1 to API-D11).
The rules table in `sprint-2.md` and the "New rules" table in `sprint-3.md` apply to every endpoint here.
Routes for EP-12 to EP-26 below are the team's chosen paths (the tickets name the endpoints but not the paths).
Use exactly these so pages, tests and later sprints match.

## Approved API decisions (summary)
| # | Decision |
|---|---|
| API-D3 | 403 for another Student's records. 404 for a missing record, and for a Student requesting a non-Available Found Item |
| API-D5 | The Handover request must carry `identityConfirmed: true` (not stored) |
| API-D6 | Notification texts are fixed and derived from the type, never stored |
| API-D7 | No pagination |
| API-D9 | Keyword and location filters are case-insensitive "contains"; dateFrom and dateTo are inclusive |

## Endpoints
| EP | Method + route | Access | Owner ticket |
|---|---|---|---|
| EP-01 | POST /api/auth/register/student | Anonymous | FR-01 |
| EP-02 | POST /api/auth/register/officer | Anonymous | FR-02 |
| EP-03 | POST /api/auth/login | Anonymous | FR-03 |
| EP-04 | POST /api/auth/logout | Authenticated | FR-04 |
| EP-05 | POST /api/lost-reports | Student | FR-06 |
| EP-06 | GET /api/lost-reports/my | Student | FR-07 |
| EP-07 | GET /api/lost-reports | Officer | FR-11 |
| EP-08 | GET /api/lost-reports/{id} | Owner Student or Officer | FR-08 |
| EP-09 | PUT /api/lost-reports/{id} | Owner Student | FR-08 |
| EP-10 | DELETE /api/lost-reports/{id} | Owner Student | FR-09 |
| EP-11 | POST /api/lost-reports/{id}/resolve | Owner Student | FR-10 |
| EP-12 | POST /api/found-items | Officer | FR-12 |
| EP-13 | GET /api/found-items?keyword=&location=&dateFrom=&dateTo= | Student (Available only) or Officer (all statuses) | FR-15 |
| EP-14 | GET /api/found-items/{id} | Student (404 if not Available) or Officer | FR-15 |
| EP-15 | PUT /api/found-items/{id} | Officer | FR-13 |
| EP-16 | DELETE /api/found-items/{id} | Officer | FR-14 |
| EP-17 | POST /api/claims  body `{ foundItemId, proofDetails }` | Student | FR-16 |
| EP-18 | GET /api/claims/my | Student | FR-17 |
| EP-19 | GET /api/claims?status= | Officer | FR-18 |
| EP-20 | GET /api/claims/{id} | Owner Student or Officer | FR-17 |
| EP-21 | POST /api/claims/{id}/approve | Officer | FR-19 |
| EP-22 | POST /api/claims/{id}/reject | Officer | FR-20 |
| EP-23 | GET /api/notifications  → `{ items, unreadCount }` | Student | FR-21 |
| EP-24 | GET /api/notifications/unread-count → `{ unreadCount }` | Student | FR-21 |
| EP-25 | POST /api/notifications/{id}/read | Owner Student | FR-21 |
| EP-26 | POST /api/handovers  body `{ claimId, identityConfirmed }` | Officer | FR-22 |

## Response shapes
- FoundItem (Student view, US-12 AC-3): `{ id, itemName, description, location, dateFound, status }` — nothing else.
- FoundItem (Officer view): the same plus `createdAt`.
- Claim (Student, EP-18/EP-20): `{ id, foundItemId, itemName, claimStatus, itemStatus, proofDetails, createdAt }`.
- Claim (Officer, EP-19/EP-20): the same plus `claimant: { firstName, lastName, studentId }`, `reviewedAt`.
- Notification: `{ id, claimId, type, message, isRead, createdAt }` (`message` from NotificationMessages, not stored).
- Handover: `{ id, claimId, officerId, handoverAt }`.

## Pages (Razor page shells, data through /api with wwwroot/js/api.js)
| PG | Route | Access | Built in |
|---|---|---|---|
| PG-01 | /Account/Register | Anonymous | US-01, US-02 |
| PG-02 | /Account/Login | Anonymous | US-03 |
| PG-03 | /FoundItems | Student | US-15 (placeholder from US-03) |
| PG-04 | /FoundItems/Details/{id} | Student | US-17 |
| PG-05 | /Claims/My | Student | US-18 |
| PG-06 | /LostReports/My | Student | US-07 (+ actions US-09, US-10) |
| PG-07 | /LostReports/Create and /LostReports/Edit/{id} | Student | US-06, US-08 |
| PG-08 | delete and resolve actions on PG-06 | Student | US-09, US-10 |
| PG-09 | /Notifications | Student | US-22 |
| PG-10 | /FoundItems/Manage | Officer | US-16 (+ delete US-14; placeholder from US-03) |
| PG-11 | /FoundItems/Create and /FoundItems/Edit/{id} | Officer | US-12, US-13 |
| PG-12 | /Claims/Review | Officer | US-19 |
| PG-13 | /Claims/Review/{id} | Officer | US-19 (+ approve US-20, reject US-21) |
| PG-14 | /Handovers/Create/{claimId} | Officer | US-23 |
| PG-15 | /LostReports/All | Officer | US-11 |
| PG-16 | navigation bar in _Layout | all | TT-10 (counter working in US-22) |

Page rules for every Story: MVC controller action + Razor view with the role requirement, Fetch calls through api.js,
loading / validation / error states, messages next to the field in plain language (NFR-06), API data as text only (NFR-04).
