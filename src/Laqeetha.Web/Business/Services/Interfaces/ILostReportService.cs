using Laqeetha.Web.Business.DTOs;

namespace Laqeetha.Web.Business.Services.Interfaces;

// Lost Report rules (BR-03, BR-04, BR-05). The caller always comes from ICurrentUser (the cookie).
public interface ILostReportService
{
    // FR-06: the logged-in Student creates a report (status Open).
    Task<LostReportResponse> CreateAsync(LostReportRequest request);

    // FR-07: the logged-in Student's own reports, newest first.
    Task<ListResponse<LostReportResponse>> GetMyReportsAsync();
}
