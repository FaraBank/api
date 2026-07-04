using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables.Protected;

public record BankEnterpriseManagerPortable(long ID, Guid GlobalID, string Name, FileProtected? Logo)
{
	internal static BankEnterpriseManagerPortable New(BankEnterpriseEntity bank) => new(
		bank.ID,
		bank.GlobalID,
		bank.Name,
		bank.Logo.If(FileProtected.Create)
	);
}