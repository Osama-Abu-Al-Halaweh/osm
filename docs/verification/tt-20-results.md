# TT-20 Verification results (LAQ-76)

Checks for NFR-05 (search time), NFR-07 (browsers), NFR-09 (the live application works) and NFR-10 (a test for every Business Rule).
The access matrix, NFR-04 and NFR-06 are in [tt-23-results.md](tt-23-results.md).

## Summary

| Area | Result |
|---|---|
| NFR-05 search within 2 seconds with 1,000 items, one user | Passed in a **local measurement**: the slowest of 100 searches took 0.99 seconds. It was not measured with 1,000 items on the live system (see "What this does not prove"). |
| NFR-07 main workflow in Chrome, Edge and Firefox | Not run yet |
| NFR-09 main workflow on the live site for both actors | Not run yet |
| NFR-10 every Business Rule has an automated test | Passed. BR-01 to BR-17 all have at least one test. One test was added for the second half of BR-02. |

All tests pass: `dotnet test` runs 540 tests (539 before this ticket, 1 new) with 0 failures.

## NFR-05: search time

**Requirement:** the search returns within 2 seconds for 1,000 found items, with one active user, over 10 searches.

**Method** (2026-12-26):
- The production Docker image, in the Production environment, with SQL Server 2025 (the version of the live database) in a second container on the same PC.
- A separate, empty database with 1,000 found items, all Available. This is the worst case for a Student, because every item can be returned. The live database was not used.
- One logged-in Student sent 10 different searches to `GET /api/found-items` (EP-13), one after another: no filter, keyword, location, dates and combinations. They returned between 0 and 1,000 items (217 KB of JSON).
- The time is from sending the request until the last byte of the answer. The 10 searches were repeated 5 times.
- Everything was done twice: with the normal speed of the PC, and with the container limited to 0.1 CPU and 512 MB of memory, like the free plan of the live site.

| Run (10 searches) | Normal: median | Normal: slowest | 0.1 CPU: median | 0.1 CPU: slowest |
|---|---|---|---|---|
| 1 (just after the start) | 22 ms | 102 ms | 46 ms | 993 ms |
| 2 | 20 ms | 30 ms | 16 ms | 41 ms |
| 3 | 17 ms | 41 ms | 62 ms | 199 ms |
| 4 | 19 ms | 33 ms | 25 ms | 101 ms |
| 5 | 13 ms | 26 ms | 44 ms | 197 ms |
| **All 50 searches** | **19 ms** | **102 ms** | **27 ms** | **993 ms** |

**Result:** Passed (local measurement). The slowest search was the first one after the application started.

**What this does not prove:** the requirement names the deployed system. There, the browser, the application and the database are in different places, so every search also needs time on the internet. We did not put 1,000 items in the live database, because they would stay there. Instead, 10 searches with the few items of the live site show the real network time:

| Check on the live site (few items) | How | Result |
|---|---|---|
| 10 searches on the page Found Items, one user | Chrome, F12, Network tab, column Time of the request `found-items`. The page was already open, so the wake-up time of the free service is not included | Not run yet |

## NFR-10: every Business Rule has an automated test

The test names are `Class.Method` in `tests/Laqeetha.Tests` (`Integration` or `Unit`). Some rules have more tests than the ones listed.

| Rule | Part | Tests |
|---|---|---|
| BR-01 | An officer registers only with an authorized Employee Number that is not registered yet | RegisterOfficerTests.ValidRequest_Returns201_AndMarksEmployeeNumberRegistered; RegisterOfficerTests.UnknownAndAlreadyRegisteredNumbers_ReturnTheSame400Body |
| BR-02 | Student ID, email and Employee Number are unique | RegisterStudentTests.DuplicateStudentId_Returns409DuplicateValue_OnStudentIdOnly; RegisterStudentTests.DuplicateEmail_Returns409DuplicateValue_OnEmailOnly; RegisterOfficerTests.DuplicateEmail_Returns409DuplicateValue_OnEmail; RegisterOfficerTests.UnknownAndAlreadyRegisteredNumbers_ReturnTheSame400Body |
| BR-02 | The role is set at registration and cannot be changed | RegisterStudentTests.RoleInTheRequest_IsIgnored_TheUserIsAStudent (**new in LAQ-76**); AccessMatrixCompletenessTests.ApiEndpoints_AreExactlyEp01ToEp26_WithTheirAccessRules (no endpoint changes a role) |
| BR-03 | Only Students create Lost Reports and Claims | CreateLostReportTests.Officer_Gets403; SubmitClaimTests.Officer_Gets403_AndNothingIsSaved |
| BR-03 | Only Officers manage Found Items, decide Claims and record Handovers | RegisterFoundItemTests.Student_Gets403; EditFoundItemTests.Student_Gets403_AndNothingChanges; DeleteFoundItemTests.Student_Gets403_AndTheItemRemains; ApproveClaimTests.Student_Gets403_AndNothingChanges; RejectClaimTests.Student_Gets403_AndNothingChanges; RecordHandoverTests.Student_Gets403_AndNothingIsRecorded |
| BR-04 | A Lost Report starts Open and belongs to its creator | CreateLostReportTests.Student_Gets201_WithLocation_StatusOpen_AndIsTheOwner |
| BR-04 | Only the owner and Officers see it | EditLostReportTests.Get_OtherStudent_Gets403_WithoutData; EditLostReportTests.Get_Officer_Gets200_WithTheOwner |
| BR-04 | Only the owner changes it, and only while it is Open. Resolved is final | EditLostReportTests.Put_OtherStudent_Gets403_AndNothingChanges; DeleteLostReportTests.OtherStudent_Gets403_AndTheReportRemains; ResolveLostReportTests.OtherStudent_Gets403_AndTheReportStaysOpen; ResolveLostReportTests.AfterResolved_EditAndDelete_Get409_AndNothingChanges |
| BR-05 | Item name, description, location and date are mandatory | CreateLostReportTests.EmptyField_Gets400WithTheFieldError; RegisterFoundItemTests.EmptyField_Gets400WithTheFieldError_AndNothingIsSaved |
| BR-05 | The date cannot be in the future | CreateLostReportTests.FutureDate_Gets400; RegisterFoundItemTests.FutureDateFound_Gets400 |
| BR-06 | A Found Item starts Available, then Reserved (approval), then Returned (handover) | RegisterFoundItemTests.Officer_Gets201_WithLocation_AndTheItemIsSavedAsAvailable; ApproveClaimTests.Officer_ApprovesPendingClaim_ClaimApproved_ItemReserved_WithReviewerTimeAndNotification; RecordHandoverTests.Confirmed_Gets201_RecordsClaimOfficerAndTime_AndTheItemIsReturned |
| BR-06 | No other change is possible. Returned is final | RecordHandoverTests.ItemNotReserved_Gets409ItemNotReserved_AndNothingIsRecorded; EditFoundItemTests.NotAvailableItem_Gets409_AndTheItemIsUnchanged |
| BR-07 | A Found Item is edited only while Available | EditFoundItemTests.Officer_AvailableItem_Gets200_AndTheItemIsUpdated; EditFoundItemTests.NotAvailableItem_Gets409_AndTheItemIsUnchanged |
| BR-07 | It is not deleted when it has a Claim or is not Available | DeleteFoundItemTests.AvailableItemWithAClaim_Gets409HasClaims_AndItemAndClaimRemain; DeleteFoundItemTests.NotAvailableItem_Gets409NotAvailable_AndTheItemRemains |
| BR-08 | Students see only Available items, Officers see all | BrowseFoundItemsTests.Student_GetsOnlyAvailableItems; BrowseFoundItemsTests.Officer_GetsEveryStatus_WithCreatedAt; BrowseFoundItemsTests.GetById_Student_NotAvailableItem_Gets404_WithoutData |
| BR-08 | The description stays general | FoundItemFormPageTests.Create_DescriptionField_ShowsTheGeneralDescriptionInstruction; FoundItemFormPageTests.Edit_DescriptionField_ShowsTheGeneralDescriptionInstruction (the form tells the Officer; a program cannot judge the text itself) |
| BR-09 | A Claim is possible only on an Available item and starts Pending | SubmitClaimTests.Student_AvailableItem_Gets201Pending_LinkedToTheCallerAndTheItem; SubmitClaimTests.NotAvailableItem_Gets409ItemNotAvailable_AndNothingIsSaved |
| BR-09 | A new Claim after a rejection is allowed | SubmitClaimTests.NewClaimAfterRejectedOrClosed_Gets201 |
| BR-10 | At most one Pending Claim per Student and item | SubmitClaimTests.SecondClaimWhileTheFirstIsPending_Gets409ClaimAlreadyPending |
| BR-11 | Proof details are mandatory | SubmitClaimTests.EmptyProofDetails_Gets400NextToTheField_AndNothingIsSaved |
| BR-12 | A Claim and its proof are visible only to its owner and to Officers | MyClaimsTests.ById_AnotherStudentsClaim_Gets403WithNoData; MyClaimsTests.My_ReturnsOnlyTheCallersClaims_NewestFirst_WithTheCurrentItemStatus; ClaimsReviewApiTests.ById_Officer_GetsProofItemAndClaimant |
| BR-13 | Only an Officer decides, and only a Pending Claim. The decision is final | ApproveClaimTests.Student_Gets403_AndNothingChanges; ApproveClaimTests.ClaimNotPending_Gets409ClaimNotPending_AndNothingChanges; ApproveClaimTests.AlreadyApprovedClaim_Gets409ClaimNotPending; RejectClaimTests.ClaimNotPending_Gets409ClaimNotPending_AndNothingChanges |
| BR-14 | An approval reserves the item and closes the other Pending Claims | ApproveClaimTests.Officer_ApprovesPendingClaim_ClaimApproved_ItemReserved_WithReviewerTimeAndNotification; ApproveClaimTests.OtherPendingClaims_AreClosed_WithAClaimClosedNotificationEach; ApproveClaimTests.ItemNotAvailable_Gets409ItemNotAvailable_AndNothingChanges |
| BR-14 | Never more than one Approved Claim, also with two approvals at the same time | ApproveClaimTests.TwoSimultaneousApprovals_ExactlyOneApproved_TheOtherClosedWithANotification |
| BR-15 | Approved, Rejected and Closed notify the Student | ApproveClaimTests.OtherPendingClaims_AreClosed_WithAClaimClosedNotificationEach; RejectClaimTests.Officer_RejectsPendingClaim_WithReviewerTime_OneNotification_ItemUnchanged; NotificationFactoryTests.Create_BuildsAnUnreadNotificationForTheClaimant |
| BR-15 | A notification is private and stays after it is read | NotificationsApiTests.List_OnlyMyNotifications_NewestFirst_WithTheUnreadCount_AndTheFixedMessages; NotificationsApiTests.MarkAsRead_AnotherStudentsNotification_Gets403_AndItStaysUnread; NotificationsApiTests.MarkAsRead_KeepsTheNotification_AndTheCountDecreases |
| BR-16 | A Handover only for a Reserved item and its Approved Claim | RecordHandoverTests.ItemNotReserved_Gets409ItemNotReserved_AndNothingIsRecorded; RecordHandoverTests.ClaimNotApproved_Gets409ClaimNotApproved_AndNothingIsRecorded |
| BR-17 | The Officer must confirm the identity. The Claim, the Officer and the time are recorded, and the item becomes Returned | RecordHandoverTests.NotConfirmed_Gets400HandoverNotConfirmed_AndNothingIsRecorded; RecordHandoverTests.Confirmed_Gets201_RecordsClaimOfficerAndTime_AndTheItemIsReturned |

| Check | How it was verified | Result |
|---|---|---|
| Every test in the table exists | A script searched every `Class.Method` in the test project | Passed |
| All tests pass before a merge | The check `build-and-test` is required on `main`, and the deployment runs only after it | Passed |

## NFR-07 and NFR-09: the main workflow on the live site

These are **manual** checks on https://laqeetha.onrender.com. Every result is `Passed`, or `Failed` with a short reason.

| Check | Chrome | Edge | Firefox |
|---|---|---|---|
| Date of the check | Not run yet | Not run yet | Not run yet |
| Browser version | Not run yet | Not run yet | Not run yet |

The Security Officer and Student 1 are registered once, in Chrome, because an Employee Number works only once. Student 2 is a new student in each browser, so the registration is checked in all three. Each browser uses its own found item.

| # | Step | Expected | Chrome | Edge | Firefox |
|---|---|---|---|---|---|
| 1 | Open `/health`, then the home page | `Healthy`, then the home page with a padlock (HTTPS) | Not run yet | Not run yet | Not run yet |
| 2 | The Officer registers with EMP1001 | "Account created", then the login page | Not run yet | N/A: once only | N/A: once only |
| 3 | The Officer logs in and adds a found item | "The found item was registered with status Available." | Not run yet | Not run yet | Not run yet |
| 4 | Student 1 registers | "Account created", then the login page | Not run yet | N/A: once only | N/A: once only |
| 5 | Student 1 logs in, searches the item and submits a claim | The claim is Pending | Not run yet | Not run yet | Not run yet |
| 6 | Student 2 registers | "Account created", then the login page | Not run yet | Not run yet | Not run yet |
| 7 | Student 2 logs in and submits a claim on the same item | The claim is Pending | Not run yet | Not run yet | Not run yet |
| 8 | Student 2 opens the officer page `/FoundItems/Manage` | The page "Access denied" (403) | Not run yet | Not run yet | Not run yet |
| 9 | The Officer approves the claim of Student 1 | "Claim approved. The item is now Reserved for this student." | Not run yet | Not run yet | Not run yet |
| 10 | Student 2 opens Notifications and My Claims | The claim is Closed, with the notification "Your claim was closed because another claim on this item was approved." | Not run yet | Not run yet | Not run yet |
| 11 | The Officer confirms the identity and records the handover | "Handover recorded. The item is now Returned." | Not run yet | Not run yet | Not run yet |
| 12 | Student 1 opens Notifications and My Claims | The claim is Approved, the item is Returned, and there is an approval notification | Not run yet | Not run yet | Not run yet |
| 13 | Log out, then open `/Claims/My` | The login page opens | Not run yet | Not run yet | Not run yet |

Notes:
- The other claim becomes **Closed**, not Rejected (BR-14). Rejected is only for a claim that an Officer rejects.
- The three items, their claims and the five accounts stay on the live site, because an item with a claim cannot be deleted (BR-07).
- EMP1002, EMP1003 and EMP1004 are not used. They are kept for the presentation.

## Requirements that failed

None in the checks that were run before this document was written. A manual check that fails is recorded here with a ticket.
