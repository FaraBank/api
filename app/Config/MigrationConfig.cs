using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

/// <summary>
///     Controls the database migrations that run at startup.
/// </summary>
/// <param name="Enabled">Whether to apply pending migrations at startup.</param>
/// <param name="ConnectionString">Connection of a user that may change the schema. Empty means the NHibernate connection.</param>
/// <param name="Role">Database role that runs the migrations and owns the created objects. Empty means the connected user.</param>
public record MigrationConfig(bool Enabled, string ConnectionString, string Role) : IConfig;