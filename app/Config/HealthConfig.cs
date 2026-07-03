using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record HealthConfig(bool Enabled, string AuthorizationExpression, string NeededPermission, string Url = "/app/health/status") : IConfig;