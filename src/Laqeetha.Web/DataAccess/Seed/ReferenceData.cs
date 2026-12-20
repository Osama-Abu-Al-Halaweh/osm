using Laqeetha.Web.Domain.Entities;

namespace Laqeetha.Web.DataAccess.Seed;

// Reference data needed in every environment. It is written into the migration with HasData
// (see AppRoleConfiguration and AuthorizedOfficerConfiguration), so it is inserted exactly once.
public static class ReferenceData
{
    // The two roles of the system. There is no Admin role.
    // Ids and concurrency stamps are fixed so the migration does not change on every build.
    public static readonly AppRole[] Roles =
    {
        new AppRole
        {
            Id = 1,
            Name = "Student",
            NormalizedName = "STUDENT",
            ConcurrencyStamp = "6e538664-5f9a-41ab-94b5-4d338abb57de"
        },
        new AppRole
        {
            Id = 2,
            Name = "SecurityOfficer",
            NormalizedName = "SECURITYOFFICER",
            ConcurrencyStamp = "3e66f908-8fc0-4846-93ac-21bbfb05b0c5"
        }
    };

    // Sample Employee Numbers that are allowed to register as Security Officers.
    public static readonly AuthorizedOfficer[] AuthorizedOfficers =
    {
        new AuthorizedOfficer { AuthorizedOfficerId = 1, EmployeeNumber = "EMP1001", IsRegistered = false },
        new AuthorizedOfficer { AuthorizedOfficerId = 2, EmployeeNumber = "EMP1002", IsRegistered = false },
        new AuthorizedOfficer { AuthorizedOfficerId = 3, EmployeeNumber = "EMP1003", IsRegistered = false },
        new AuthorizedOfficer { AuthorizedOfficerId = 4, EmployeeNumber = "EMP1004", IsRegistered = false }
    };
}
