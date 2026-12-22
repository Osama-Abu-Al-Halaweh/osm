using System.Text.Json.Serialization;

namespace Laqeetha.Web.Business.DTOs;

// The FoundItem shape.
// Student view (BR-08, US-12 AC-3): { id, itemName, description, location, dateFound, status } - nothing else.
// Officer view: the same plus createdAt.
public class FoundItemResponse
{
    public int Id { get; set; }

    public string ItemName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public DateOnly DateFound { get; set; }       // "YYYY-MM-DD"

    public string Status { get; set; } = string.Empty;

    // Only set for Officers (ISO 8601 UTC); when it is null the field is left out of the JSON.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public DateTime? CreatedAt { get; set; }
}
