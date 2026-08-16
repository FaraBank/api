using No1.asp.NET.Commons.Exceptions;
using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record NHibernateExtendedConfig(string ConnectionString, string MappingsExportFolder, bool PrintSchema, bool EnableAudit, bool LogFormattedSql, bool LogSqlInConsole) : IConfig
{
	internal static NHibernateExtendedConfig Get(IConfiguration configuration) {
		return configuration.GetSection(nameof(NHibernateExtendedConfig)).Get<NHibernateExtendedConfig>() ?? throw new ConfigurationException<NHibernateExtendedConfig>();
	}
}