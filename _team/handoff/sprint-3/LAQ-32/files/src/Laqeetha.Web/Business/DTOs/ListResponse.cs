namespace Laqeetha.Web.Business.DTOs;

// Every list response: { "items": [ ... ] }. An empty list is 200 with "items": [] (no pagination, API-D7).
public class ListResponse<T>
{
    public List<T> Items { get; }

    public ListResponse(List<T> items)
    {
        Items = items;
    }
}
