namespace No1.FaraBank.Api.Modules.BankEnterprise;

public record BankEnterprisePublicPortable(
	Guid GlobalID,
	string Name,
	string BIC,
	string? Logo,
	int OrderIndex
)
{
	public static BankEnterprisePublicPortable Create(BankEnterpriseEntity entity) {
		return new BankEnterprisePublicPortable(
			entity.GlobalID,
			entity.Name,
			entity.BIC,
			entity.Logo?.VersionPermanentUrl,
			entity.OrderIndex
		);
	}
}