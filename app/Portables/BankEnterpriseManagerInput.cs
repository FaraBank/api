namespace No1.FaraBank.Api.Portables;

public record BankEnterpriseManagerInput(Guid? GlobalID, string Name, FileUploadProtectedParam Logo);