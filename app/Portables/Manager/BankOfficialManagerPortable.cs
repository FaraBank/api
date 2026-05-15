using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables.Manager;

public record BankOfficialManagerPortable(long ID, Guid GlobalID, string Name, FileManagerPortable? Logo)
{
	internal static BankOfficialManagerPortable New(BankOfficialEntity bank) => new BankOfficialManagerPortable(
		bank.ID,
		bank.GlobalID,
		bank.Name,
		bank.Logo?.New()
	);
}