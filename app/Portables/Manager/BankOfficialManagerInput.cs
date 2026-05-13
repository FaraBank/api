namespace No1.FaraBank.Api.Portables.Manager;

public record BankOfficialManagerInput(Guid? GlobalID, string Name, FileManagerInput Logo);