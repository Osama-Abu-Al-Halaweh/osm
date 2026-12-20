using System.Net.Http.Json;

namespace Laqeetha.Tests.Integration;

// Reads the API error body { code, message, errors } from a response.
public static class ApiErrorReader
{
    public class ErrorBody
    {
        public string? Code { get; set; }
        public string? Message { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }

    public static async Task<ErrorBody> ReadAsync(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<ErrorBody>()
            ?? throw new InvalidOperationException("The response has no JSON body.");
    }
}
