using No1.FaraBank.Api.Models.ModelsCommons;

namespace No1.FaraBank.Api.Models;

public class BankOfficialEntity : EntityBase
{
	public virtual string Name { get; set; } = string.Empty;

	public virtual string BIC { get; set; } = string.Empty;

	public virtual FileEntity? Logo { get; set; }
}