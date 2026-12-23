namespace MinimalApi.Middleware;

public sealed record ApiErrorResponse(string Error)
{
    internal static string MessageForStatusCode(int statusCode) =>
        statusCode switch
        {
            StatusCodes.Status400BadRequest => "Bad request.",
            StatusCodes.Status401Unauthorized => "Unauthorized.",
            StatusCodes.Status403Forbidden => "Forbidden.",
            StatusCodes.Status404NotFound => "Not found.",
            StatusCodes.Status409Conflict => "Conflict.",
            StatusCodes.Status413PayloadTooLarge => "Request too large.",
            StatusCodes.Status415UnsupportedMediaType => "Unsupported media type.",
            _ when statusCode >= StatusCodes.Status500InternalServerError => "Internal server error.",
            _ => "The request could not be processed."
        };
}
