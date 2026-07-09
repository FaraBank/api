using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record StorageConfig(string ServiceUrl, string AccessKey, string SecretKey, string BucketName) : IConfig
{
}