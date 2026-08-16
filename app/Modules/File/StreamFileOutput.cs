using Microsoft.Net.Http.Headers;

namespace No1.FaraBank.Api.Modules.File;

public record StreamFileOutput(Stream FileStream, string ContentType, string? FileDownloadName, DateTimeOffset? LastModified, EntityTagHeaderValue EntityTag, bool EnableRangeProcessing);