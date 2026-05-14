namespace No1.FaraBank.Api.Config;

public record NHibernateExtendedConfig(string ConnectionString, string MappingsExportFolder, bool PrintSchema);