namespace HRM.Onboarding.Common.Files;

/// <summary>A file to send to the browser.</summary>
internal sealed record StoredFile(Stream Content, string ContentType, string Name)
{
    public IResult ToHttpResult(HttpContext http, bool download)
    {
        http.Response.Headers.CacheControl = "no-store";
        http.Response.Headers.XContentTypeOptions = "nosniff";
        return Results.File(Content, ContentType, download ? Name : null);
    }
}
