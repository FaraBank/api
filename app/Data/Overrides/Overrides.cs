using FluentNHibernate.Automapping;
using FluentNHibernate.Automapping.Alterations;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Security;
using No1.FaraBank.Api.Repos.Conventions;
using No1.NHibernateNodaTime;

namespace No1.FaraBank.Api.Data.Overrides;

public class Overrides :
	IAutoMappingOverride<BankAccountEntity>,
	IAutoMappingOverride<BankEnterpriseEntity>,
	IAutoMappingOverride<FileEntity>,
	IAutoMappingOverride<AuthorizationRequirementEntity>,
	IAutoMappingOverride<AuthorizationPermissionEntity>,
	IAutoMappingOverride<AuthorizationRoleEntity>,
	IAutoMappingOverride<AuthorizationRolePermissionEntity>,
	IAutoMappingOverride<AuthorizationRolePermissionRequirementEntity>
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

	void IAutoMappingOverride<AuthorizationPermissionEntity>.Override(AutoMapping<AuthorizationPermissionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<AuthorizationRequirementEntity>.Override(AutoMapping<AuthorizationRequirementEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<AuthorizationRolePermissionEntity>.Override(AutoMapping<AuthorizationRolePermissionEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<AuthorizationRoleEntity>.Override(AutoMapping<AuthorizationRoleEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}

	void IAutoMappingOverride<AuthorizationRolePermissionRequirementEntity>.Override(AutoMapping<AuthorizationRolePermissionRequirementEntity> mapping) {
		NodaTimeUtility.OverrideEntity(mapping, NamingConventionsConvertor.SnakeCase);
	}
}