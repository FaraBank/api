using FluentNHibernate.Automapping;
using FluentNHibernate.Automapping.Alterations;
using No1.FaraBank.Api.Modules.AuthorizationRolePermission;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.ClientPlatform;
using No1.FaraBank.Api.Modules.ClientVersion;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using No1.FaraBank.Api.Modules.FileVersionProperty;
using No1.FaraBank.Api.Modules.LocalizedResource;
using No1.FaraBank.Api.Modules.Platform;
using No1.FaraBank.Api.Modules.Transaction;
using No1.FaraBank.Api.Modules.TransactionReference;
using No1.FaraBank.Api.Repos.Conventions;
using No1.NHibernateNodaTime;

namespace No1.FaraBank.Api.Data.Overrides;

public class Overrides :
	IAutoMappingOverride<TransactionReferenceEntity>,
	IAutoMappingOverride<CurrencyEntity>,
	IAutoMappingOverride<LocalizedResourceEntity>,
	IAutoMappingOverride<TransactionEntity>,
	IAutoMappingOverride<ClientEntity>,
	IAutoMappingOverride<ClientVersionEntity>,
	IAutoMappingOverride<EndpointsVersionClientEntity>,
	IAutoMappingOverride<PlatformEntity>,
	IAutoMappingOverride<ClientPlatformEntity>,
	IAutoMappingOverride<BankAccountEntity>,
	IAutoMappingOverride<BankEnterpriseEntity>,
	IAutoMappingOverride<FileEntity>,
	IAutoMappingOverride<FileVersionPropertyEntity>,
	IAutoMappingOverride<FilePatternEntity>,
	IAutoMappingOverride<FileVersionEntity>,
	IAutoMappingOverride<AuthorizationRolePermissionEntity>
{
	void IAutoMappingOverride<AuthorizationRolePermissionEntity>.Override(AutoMapping<AuthorizationRolePermissionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<BankAccountEntity>.Override(AutoMapping<BankAccountEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<BankEnterpriseEntity>.Override(AutoMapping<BankEnterpriseEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<ClientEntity>.Override(AutoMapping<ClientEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<ClientPlatformEntity>.Override(AutoMapping<ClientPlatformEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<ClientVersionEntity>.Override(AutoMapping<ClientVersionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<EndpointsVersionClientEntity>.Override(AutoMapping<EndpointsVersionClientEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FileEntity>.Override(AutoMapping<FileEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FilePatternEntity>.Override(AutoMapping<FilePatternEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FileVersionEntity>.Override(AutoMapping<FileVersionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FileVersionPropertyEntity>.Override(AutoMapping<FileVersionPropertyEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<PlatformEntity>.Override(AutoMapping<PlatformEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<TransactionEntity>.Override(AutoMapping<TransactionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<CurrencyEntity>.Override(AutoMapping<CurrencyEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<LocalizedResourceEntity>.Override(AutoMapping<LocalizedResourceEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<TransactionReferenceEntity>.Override(AutoMapping<TransactionReferenceEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}
}