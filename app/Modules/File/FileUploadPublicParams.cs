namespace No1.FaraBank.Api.Modules.File;

public record FileUploadPublicParams(Guid? OwnerGlobalID, Guid? GlobalID, IFormFile File, Guid EntityGlobalID, string PatternKey);