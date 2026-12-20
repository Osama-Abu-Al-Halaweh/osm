namespace Laqeetha.Web.Domain.Entities;

// The record of an approved claim's item being handed to the student.
public class Handover
{
    public int HandoverId { get; set; }
    public int ClaimId { get; set; }                            // FK -> Claim, unique
    public int OfficerId { get; set; }                          // FK -> User (officer)
    public DateTime HandoverAt { get; set; }                    // UTC

    // Navigation properties
    public Claim? Claim { get; set; }
    public User? Officer { get; set; }
}
