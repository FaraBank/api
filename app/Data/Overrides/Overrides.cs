using FluentNHibernate.Automapping;
using FluentNHibernate.Automapping.Alterations;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Client;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.FileVersion;
using No1.FaraBank.Api.Repos.Conventions;
using No1.NHibernateNodaTime;

namespace No1.FaraBank.Api.Data.Overrides;

public class Overrides :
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
	void IAutoMappingOverride<BankAccountEntity>.Override(AutoMapping<BankAccountEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<BankEnterpriseEntity>.Override(AutoMapping<BankEnterpriseEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FileEntity>.Override(AutoMapping<FileEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<AuthorizationRolePermissionEntity>.Override(AutoMapping<AuthorizationRolePermissionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<ClientEntity>.Override(AutoMapping<ClientEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<ClientVersionEntity>.Override(AutoMapping<ClientVersionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<EndpointsVersionClientEntity>.Override(AutoMapping<EndpointsVersionClientEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<PlatformEntity>.Override(AutoMapping<PlatformEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<ClientPlatformEntity>.Override(AutoMapping<ClientPlatformEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FileVersionPropertyEntity>.Override(AutoMapping<FileVersionPropertyEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FilePatternEntity>.Override(AutoMapping<FilePatternEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<FileVersionEntity>.Override(AutoMapping<FileVersionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<TransactionEntity>.Override(AutoMapping<TransactionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}
}