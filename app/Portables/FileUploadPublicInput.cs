namespace No1.FaraBank.Api.Portables;

public record FileUploadPublicInput(Guid? OwnerGlobalID, Guid? GlobalID, IFormFile File, Guid EntityGlobalID, string PatternKey);