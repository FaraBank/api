namespace No1.FaraBank.Api.Modules.BankEnterprise;

public record BankEnterpriseProtectedPortable(
	Guid GlobalID,
	string Name,
	string BIC,
	Guid? LogoID,
	string? LogoUrl,
	int OrderIndex
)
{
	public static BankEnterpriseProtectedPortable Create(BankEnterpriseEntity entity) {
		return new BankEnterpriseProtectedPortable(
			entity.GlobalID,
			entity.Name,
			entity.BIC,
			entity.Logo?.VersionGlobalID,
			entity.Logo?.VersionPermanentUrl,
			entity.OrderIndex
		);
	}
}