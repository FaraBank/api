namespace No1.FaraBank.Api.Modules.File;

public record FileUploadProtectedParam(Guid? GlobalID, IFormFile File, Guid EntityGlobalID, string PatternKey, string? Path);