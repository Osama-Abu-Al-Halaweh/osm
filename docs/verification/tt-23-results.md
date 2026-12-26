# TT-23 Verification results (LAQ-79)

Checks for the access matrix (FR-05), NFR-04 (plain text only) and NFR-06 (3-click reach and field messages).

## Summary

| Area | Result |
|---|---|
| Access matrix EP-01 to EP-26 (FR-05) | Passed. Every endpoint has its 401 and 403 tests where they apply. A new test checks that the application has exactly these 26 API endpoints with their access rules. |
| NFR-04 SQL text and script text | Passed for every text field, the search and the login. **One check failed**: an email with characters that are not allowed in a user name gives 500 on registration (see "Tickets to raise"). Fixed later in LAQ-81. |
| NFR-04 pages | Passed. No page inserts API data as HTML, and the stored texts show as plain text for both roles. |
| NFR-06 3-click reach | Passed. Every main operation is reachable in 1 to 3 clicks. |
| NFR-06 validation messages | Passed. Every message is next to its field in plain language. |

All tests pass: `dotnet test` runs 519 tests (484 before this ticket, 35 new) with 0 failures.

How the checks were run:
- Integration tests run against SQL Server (the docker compose database).
- The browser checks used the application in the Development environment with a separate demo database, in Microsoft Edge, for a Student and a Security Officer.

## Access matrix (FR-05)

N/A means the cell does not apply, with the reason. The test names are `Class.Method` in `tests/Laqeetha.Tests/Integration`.

| EP | Endpoint | Allowed callers | 401 (not logged in) | 403 (wrong role) | 403 (another Student's record) |
|---|---|---|---|---|---|
| EP-01 | POST /api/auth/register/student | Anonymous | N/A: anonymous endpoint | AccessControlTests.AnonymousOnlyEndpoints_LoggedIn_Get403 (logged-in Student and Officer, API-D8); RegisterStudentTests.LoggedInCaller_Returns403Forbidden | N/A: no record |
| EP-02 | POST /api/auth/register/officer | Anonymous | N/A: anonymous endpoint | AccessControlTests.AnonymousOnlyEndpoints_LoggedIn_Get403; RegisterOfficerTests.LoggedInCaller_Returns403Forbidden | N/A: no record |
| EP-03 | POST /api/auth/login | Anonymous | N/A: anonymous endpoint | AccessControlTests.AnonymousOnlyEndpoints_LoggedIn_Get403; LoginTests.LoggedInCaller_Returns403Forbidden | N/A: no record |
| EP-04 | POST /api/auth/logout | Any logged-in user | AccessControlTests.Logout_Anonymous_Gets401 | N/A: both roles allowed (AccessControlTests.Logout_BothRoles_Get204) | N/A: no record |
| EP-05 | POST /api/lost-reports | Student | CreateLostReportTests.Anonymous_Gets401 | CreateLostReportTests.Officer_Gets403 | N/A: creates a report owned by the caller |
| EP-06 | GET /api/lost-reports/my | Student | MyLostReportsTests.Anonymous_Gets401 | MyLostReportsTests.Officer_Gets403 | N/A: returns only the caller's reports (MyLostReportsTests.Student_SeesOnlyOwnReports_NewestFirst) |
| EP-07 | GET /api/lost-reports | Officer | OfficerLostReportsTests.Anonymous_Gets401 | OfficerLostReportsTests.Student_Gets403 | N/A: officers see every report |
| EP-08 | GET /api/lost-reports/{id} | Owner Student or Officer | EditLostReportTests.Get_Anonymous_Gets401 | N/A: both roles allowed | EditLostReportTests.Get_OtherStudent_Gets403_WithoutData |
| EP-09 | PUT /api/lost-reports/{id} | Owner Student | EditLostReportTests.Put_Anonymous_Gets401 | EditLostReportTests.Put_Officer_Gets403 | EditLostReportTests.Put_OtherStudent_Gets403_AndNothingChanges |
| EP-10 | DELETE /api/lost-reports/{id} | Owner Student | DeleteLostReportTests.Anonymous_Gets401 | DeleteLostReportTests.Officer_Gets403_AndTheReportRemains | DeleteLostReportTests.OtherStudent_Gets403_AndTheReportRemains |
| EP-11 | POST /api/lost-reports/{id}/resolve | Owner Student | ResolveLostReportTests.Anonymous_Gets401 | ResolveLostReportTests.Officer_Gets403 | ResolveLostReportTests.OtherStudent_Gets403_AndTheReportStaysOpen |
| EP-12 | POST /api/found-items | Officer | RegisterFoundItemTests.Anonymous_Gets401 | RegisterFoundItemTests.Student_Gets403 | N/A: found items have no owner |
| EP-13 | GET /api/found-items | Student (Available only) or Officer | BrowseFoundItemsTests.List_Anonymous_Gets401 | N/A: both roles allowed; a Student gets only Available items (BrowseFoundItemsTests.Student_GetsOnlyAvailableItems) | N/A: found items have no owner |
| EP-14 | GET /api/found-items/{id} | Student (404 if not Available) or Officer | BrowseFoundItemsTests.GetById_Anonymous_Gets401 | N/A: both roles allowed; a Student gets 404 for an item that is not Available (BrowseFoundItemsTests.GetById_Student_NotAvailableItem_Gets404_WithoutData) | N/A: found items have no owner |
| EP-15 | PUT /api/found-items/{id} | Officer | EditFoundItemTests.Anonymous_Gets401 | EditFoundItemTests.Student_Gets403_AndNothingChanges | N/A: found items have no owner |
| EP-16 | DELETE /api/found-items/{id} | Officer | DeleteFoundItemTests.Anonymous_Gets401 | DeleteFoundItemTests.Student_Gets403_AndTheItemRemains | N/A: found items have no owner |
| EP-17 | POST /api/claims | Student | SubmitClaimTests.Anonymous_Gets401 | SubmitClaimTests.Officer_Gets403_AndNothingIsSaved | N/A: the claimant is always the caller |
| EP-18 | GET /api/claims/my | Student | MyClaimsTests.Anonymous_Gets401 | MyClaimsTests.My_Officer_Gets403 | N/A: returns only the caller's claims (MyClaimsTests.My_ReturnsOnlyTheCallersClaims_NewestFirst_WithTheCurrentItemStatus) |
| EP-19 | GET /api/claims | Officer | ClaimsReviewApiTests.Anonymous_Gets401 | ClaimsReviewApiTests.Student_Gets403 | N/A: officers see every claim |
| EP-20 | GET /api/claims/{id} | Owner Student or Officer | MyClaimsTests.Anonymous_Gets401 | N/A: both roles allowed (MyClaimsTests.ById_Officer_Gets200) | MyClaimsTests.ById_AnotherStudentsClaim_Gets403WithNoData |
| EP-21 | POST /api/claims/{id}/approve | Officer | ApproveClaimTests.Anonymous_Gets401 | ApproveClaimTests.Student_Gets403_AndNothingChanges | N/A: any officer may decide |
| EP-22 | POST /api/claims/{id}/reject | Officer | RejectClaimTests.Anonymous_Gets401 | RejectClaimTests.Student_Gets403_AndNothingChanges | N/A: any officer may decide |
| EP-23 | GET /api/notifications | Student | NotificationsApiTests.Anonymous_Gets401 | NotificationsApiTests.Officer_Gets403_OnAllThreeEndpoints | N/A: returns only the caller's notifications (NotificationsApiTests.List_OnlyMyNotifications_NewestFirst_WithTheUnreadCount_AndTheFixedMessages) |
| EP-24 | GET /api/notifications/unread-count | Student | NotificationsApiTests.Anonymous_Gets401 | NotificationsApiTests.Officer_Gets403_OnAllThreeEndpoints | N/A: counts only the caller's notifications (NotificationsApiTests.UnreadCount_CountsOnlyMyUnreadNotifications) |
| EP-25 | POST /api/notifications/{id}/read | Owner Student | NotificationsApiTests.Anonymous_Gets401 | NotificationsApiTests.Officer_Gets403_OnAllThreeEndpoints | NotificationsApiTests.MarkAsRead_AnotherStudentsNotification_Gets403_AndItStaysUnread |
| EP-26 | POST /api/handovers | Officer | RecordHandoverTests.Anonymous_Gets401 | RecordHandoverTests.Student_Gets403_AndNothingIsRecorded | N/A: any officer may record a handover |

| Check | How it was verified | Result |
|---|---|---|
| Every cell above has a test | The access rule of every API action was read in `Controllers/Api` and matched with the existing tests. No 401 or 403 test was missing. | Passed |
| No endpoint outside the matrix | AccessMatrixCompletenessTests.ApiEndpoints_AreExactlyEp01ToEp26_WithTheirAccessRules reads the routing table of the running application. The /api endpoints must be exactly EP-01 to EP-26, each with the same method, route and access rule. | Passed |

## NFR-04: SQL text and script text are stored and returned as plain text

The two values: `' OR 1=1 --` and `<script>alert(1)</script>`. "Exactly" means the value in the database and the value in the API response (after JSON parsing) are the same as the value that was sent.

| Check | How it was verified | Result |
|---|---|---|
| Lost Report: Item Name, Description, Location (create and edit) | PlainTextInputTests.LostReport_CreateAndEdit_StoresAndReturnsTheTextExactly (both values): database, EP-08 for the owner and an officer, EP-06, EP-07 | Passed |
| Found Item: Item Name, Description, Location (create and edit) | PlainTextInputTests.FoundItem_CreateAndEdit_StoresAndReturnsTheTextExactly: database, EP-14 for an officer and a Student, EP-13 for both | Passed |
| Claim: Proof Details | PlainTextInputTests.Claim_ProofDetails_StoredAndReturnedExactly: database, EP-20 for the owner and an officer, EP-18, EP-19 | Passed |
| Registration: First Name, Last Name | PlainTextInputTests.StudentRegistration_Names_StoredAndReturnedExactly and OfficerRegistration_Names_StoredAndReturnedExactly: database, login response, claimant on EP-20 | Passed |
| Registration: Student ID | The SQL text (11 characters) is stored and returned on EP-07 as text (PlainTextInputTests.StudentId_SqlText_StoredAndReturnedExactly). The script text (25 characters) is longer than the 20-character limit: 400 VALIDATION_FAILED on studentId, no user created (StudentId_ScriptText_Gets400OnStudentId_AndNoUserIsCreated) | Passed |
| Registration: Employee Number | The SQL text gives the normal 400 REGISTRATION_REJECTED with the generic message (EmployeeNumber_SqlText_GetsRegistrationRejected_AndNoUserIsCreated). The script text gives 400 VALIDATION_FAILED on employeeNumber (EmployeeNumber_ScriptText_Gets400OnEmployeeNumber_AndNoUserIsCreated). No user is created and no Employee Number is marked as registered | Passed |
| Registration: Email with the two values | Neither value has an @: 400 VALIDATION_FAILED on email, no user created, on EP-01 and EP-02 (PlainTextInputTests.Email_SqlOrScriptText_Gets400OnEmail_AndNoUserIsCreated) | Passed |
| Registration: Email `o'brien@ppu.edu` and `<script>alert(1)</script>@ppu.edu` | Sent to EP-01 and EP-02 of the running application (EP-02 with an unused authorized Employee Number). Both emails pass the email format check, but the user name check refuses them. All four requests returned **500** `{"code":"INTERNAL_ERROR","message":"Something went wrong. Please try again later.","errors":null}`. The server log shows `InvalidOperationException: Creating the user failed: InvalidUserName`. No user was created and the Employee Number stayed not registered. Expected: 400 VALIDATION_FAILED on email. No automated test was added for this case. | **Failed** (ticket below) |
| Registration: the same emails, after the fix | **Fixed in LAQ-81.** The row above is kept as history. Both emails, and an email with Arabic letters, now give 400 VALIDATION_FAILED on email, on EP-01 and EP-02. The message is "The email can only contain English letters, digits and - . _ @ +.". No user is created and the Employee Number stays not registered. New tests: RegisterStudentTests.EmailWithCharactersNotAllowed_Returns400OnEmail_AndNoUserIsCreated, RegisterStudentTests.BadEmailAndBadPassword_Returns400_WithBothFieldErrors, RegisterOfficerTests.EmailWithCharactersNotAllowed_Returns400OnEmail_AndTheEmployeeNumberStaysFree and RegisterOfficerTests.BadEmailAndBadPassword_Returns400_WithBothFieldErrors_BeforeTheEmployeeNumberCheck | Passed |
| Found item search | SqlInjectionTests.Search_WithSqlText_ReturnsNoItems_AndChangesNothing: `' OR 1=1 --` as keyword and as location returns no item, for an officer and a Student. The table list, the row count of every table and every found item are the same before and after | Passed |
| Login | SqlInjectionTests.Login_WithSqlTextAsEmail_Gets401_AndNoOneIsLoggedIn: `' OR 1=1 --` and `student@test.ppu.edu' OR 1=1 --` as the email with a real password: 401 INVALID_CREDENTIALS, no authentication cookie, the next protected call gets 401 | Passed |

## NFR-04: pages show API data as text only

| Check | How it was verified | Result |
|---|---|---|
| No raw HTML insertion in scripts and views | NoRawHtmlInPagesTests.ScriptsAndViews_NeverInsertRawHtml (unit test) reads every file in `wwwroot/js` and every `.cshtml` view, with comments removed. It fails with the file name if it finds `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write` or `Html.Raw`. NoRawHtmlInPagesTests.Check_FindsRawHtml_AndIgnoresComments shows that the check finds each word and ignores comments | Passed (none found) |
| Stored values in the browser, Student | Opened /LostReports/My, /LostReports/Edit/{id}, /FoundItems, /FoundItems/Details/{id} (two items) and /Claims/My. The records used the two values in every text field, in the Student's names and as the Student ID. Each value appears as typed (in the edit form: as the input value), no alert opened, and the page has no injected script element. /Notifications (fixed texts only) also opened no alert | Passed |
| Stored values in the browser, Officer | Opened /LostReports/All, /FoundItems/Manage, /FoundItems/Edit/{id}, /Claims/Review, /Claims/Review/{id} (before and after approving) and /Handovers/Create/{id} (recipient name and Student ID). Same result | Passed |

## NFR-06: main operations within 3 clicks

Counting rule: start on the landing page after login (Student: /FoundItems, Security Officer: /FoundItems/Manage). Count each click until the form or the action button is on screen. Typing, the final submit and the confirmation dialog are not counted.

| Operation | Path walked in the browser | Clicks | Result |
|---|---|---|---|
| Create Lost Report (Student) | My Lost Reports (navigation bar) → Report a Lost Item → the form is on screen | 2 | Passed |
| Submit Claim (Student) | View details (on the item's row in Found Items) → the claim form is on screen | 1 | Passed |
| Approve Claim (Officer) | Claims Review (navigation bar) → View (on the claim's row) → Approve Claim is on screen | 2 | Passed |
| Reject Claim (Officer) | Claims Review (navigation bar) → View (on the claim's row) → Reject Claim is on screen | 2 | Passed |
| Record Handover (Officer) | Claims Review (navigation bar) → View (on the Approved claim's row) → Record Handover → Confirm Recipient Identity and Complete Handover are on screen | 3 | Passed |

On the handover page, Confirm Recipient Identity and Complete Handover are on the same screen. Complete Handover stays disabled until the identity is confirmed.

## NFR-06: validation messages next to the field in plain language

Each form was submitted empty and with invalid values in the browser. "Next to the field" means the message is inside the same field box as the input.

| Form | Empty submit | Invalid values (message shown) | Result |
|---|---|---|---|
| Student registration | "This field is required." next to each of the 5 fields | Bad email: "Enter a valid email address."; short password: "Passwords must be at least 8 characters. The password must contain at least one letter and at least one digit."; password without a digit: "The password must contain at least one letter and at least one digit."; duplicate Student ID and email: "This Student ID is already registered." and "This email is already registered." | Passed |
| Officer registration | "This field is required." next to each of the 5 fields | Bad email: "Enter a valid email address."; duplicate email: "This email is already registered."; unknown Employee Number: one general message "Registration could not be completed. Please check your details." | Passed |
| Login | "This field is required." next to Email and Password | Wrong password, unknown email and an email without @: one general message "The email or password is incorrect." | Passed |
| Lost Report create | "This field is required." next to each of the 4 fields | Blank text (spaces only): "This field is required."; future date: "Date lost cannot be in the future." | Passed |
| Lost Report edit | All fields cleared: "This field is required." next to each field | Future date: "Date lost cannot be in the future." | Passed |
| Found Item create | "This field is required." next to each of the 4 fields | Blank Item Name: "This field is required."; future date: "Date found cannot be in the future." | Passed |
| Found Item edit | All fields cleared: "This field is required." next to each field | Future date: "Date found cannot be in the future." | Passed |
| Claim | "This field is required." next to Proof Details | Spaces only: "This field is required."; a second claim while one is Pending: general message "You already have a pending claim on this item." | Passed |

Notes:
- The login message and the unknown Employee Number message are general on purpose (security): they never say which part was wrong. This is correct.
- When a form has two different problems (for example a bad email and a weak password), the first answer shows one of them. The other one is shown after the first is fixed. Each message is still next to its own field.
- Text inputs have a `maxlength` equal to the server limit, so an over-long value cannot be typed in the browser. The server limits are covered by the existing integration tests.

## Tickets to raise

### Registration returns 500 for emails with characters not allowed in user names

**Status: fixed in LAQ-81** (the test names are in the NFR-04 table). The original description is kept below as history.

- **Description:** EP-01 (POST /api/auth/register/student) and EP-02 (POST /api/auth/register/officer) accept `o'brien@ppu.edu` and `<script>alert(1)</script>@ppu.edu`, because both pass the `[EmailAddress]` check. The user name is the email, and ASP.NET Core Identity refuses these characters in a user name (default `AllowedUserNameCharacters`). `CreateUserWithRoleAsync` then throws `InvalidOperationException` ("Creating the user failed: InvalidUserName"), which is returned as 500 INTERNAL_ERROR. Nothing is saved (no user, Employee Number not marked as registered), but the user sees a general error instead of a message next to the Email field.
- **Expected:** 400 VALIDATION_FAILED with a plain-language message on `email` (for example "The email can only contain letters, digits and - . _ @ +."), nothing saved, on both endpoints.
- **Suggested fix:** in `AuthService`, before creating the user, check the email against `UserManager.Options.User.AllowedUserNameCharacters` (or turn Identity's `InvalidUserName` and `InvalidEmail` errors into a 400 on `email`). Add integration tests for both endpoints with both emails.
