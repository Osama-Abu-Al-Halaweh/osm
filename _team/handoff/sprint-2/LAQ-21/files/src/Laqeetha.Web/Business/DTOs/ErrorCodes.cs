namespace Laqeetha.Web.Business.DTOs;

// The error codes used in ApiError.Code (exact strings).
public static class ErrorCodes
{
    // Sprint 2
    public const string ValidationFailed = "VALIDATION_FAILED";               // 400
    public const string InvalidAntiforgeryToken = "INVALID_ANTIFORGERY_TOKEN"; // 400
    public const string RegistrationRejected = "REGISTRATION_REJECTED";       // 400
    public const string InvalidCredentials = "INVALID_CREDENTIALS";           // 401
    public const string Unauthenticated = "UNAUTHENTICATED";                  // 401
    public const string Forbidden = "FORBIDDEN";                              // 403
    public const string NotFound = "NOT_FOUND";                               // 404
    public const string DuplicateValue = "DUPLICATE_VALUE";                   // 409
    public const string InternalError = "INTERNAL_ERROR";                     // 500

    // Later sprints (business-rule conflicts, all 409)
    public const string ReportResolved = "REPORT_RESOLVED";
    public const string ItemNotAvailable = "ITEM_NOT_AVAILABLE";
    public const string ItemHasClaims = "ITEM_HAS_CLAIMS";
    public const string ClaimAlreadyPending = "CLAIM_ALREADY_PENDING";
    public const string ClaimNotPending = "CLAIM_NOT_PENDING";
    public const string ClaimNotApproved = "CLAIM_NOT_APPROVED";
    public const string ItemNotReserved = "ITEM_NOT_RESERVED";
    public const string HandoverNotConfirmed = "HANDOVER_NOT_CONFIRMED";
}
