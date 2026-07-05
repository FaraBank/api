namespace No1.FaraBank.Api.Portables;

public record FileUploadProtectedParam(Guid? GlobalID, IFormFile File, Guid EntityGlobalID, string PatternKey);