using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public record BankEnterpriseProtectedPortable(long ID, Guid GlobalID, string Name, FileProtectedPortable? Logo)
{
	internal static BankEnterpriseProtectedPortable Create(BankEnterpriseEntity bank) => new(
		bank.ID,
		bank.GlobalID,
		bank.Name,
		bank.Logo.If(FileProtectedPortable.Create)
	);
}