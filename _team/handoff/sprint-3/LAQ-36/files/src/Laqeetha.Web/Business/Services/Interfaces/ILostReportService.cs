using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Lost Report rules (BR-03, BR-04, BR-05). The caller always comes from ICurrentUser (the cookie).
public interface ILostReportService
{
    // FR-06: the logged-in Student creates a report (status Open).
    Task<LostReportResponse> CreateAsync(LostReportRequest request);

    // FR-07: the logged-in Student's own reports, newest first.
    Task<ListResponse<LostReportResponse>> GetMyReportsAsync();

    // FR-08: one report for its owner Student or any Officer (Officers also get the owner).
    Task<LostReportResponse> GetByIdAsync(int lostReportId);

    // FR-08: the owner Student edits the report while it is Open.
    Task<LostReportResponse> UpdateAsync(int lostReportId, LostReportRequest request);

    // FR-09: the owner Student deletes the report while it is Open.
    Task DeleteAsync(int lostReportId);

    // FR-10: the owner Student marks the report Resolved (only Open -> Resolved; final).
    Task<LostReportResponse> ResolveAsync(int lostReportId);

    // FR-11: every report with its owner, newest first (Officer read-only view).
    Task<ListResponse<LostReportResponse>> GetAllAsync();
}
