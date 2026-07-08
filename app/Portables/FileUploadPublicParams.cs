namespace No1.FaraBank.Api.Portables;

public record FileUploadPublicParams(Guid? OwnerGlobalID, Guid? GlobalID, IFormFile File, Guid EntityGlobalID, string PatternKey);