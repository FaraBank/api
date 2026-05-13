namespace No1.FaraBank.Api.Models;

public class BankOfficialEntity : EntityBase
{
	public string Name { get; set; } = string.Empty;

	public string BIC { get; set; } = string.Empty;

	public FileEntity? Logo { get; set; }
}