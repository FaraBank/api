using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record ClientConfig(bool CheckForVersion) : IConfig;