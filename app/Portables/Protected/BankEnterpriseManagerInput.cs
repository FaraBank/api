namespace No1.FaraBank.Api.Portables.Protected;

public record BankEnterpriseManagerInput(Guid? GlobalID, string Name, FileUploadInput Logo);