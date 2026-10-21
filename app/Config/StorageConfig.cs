using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Config;

public record StorageConfig(string ServiceUrl, string PublicUrl, string AccessKey, string SecretKey, string PrivateBucketName, string PublicBucketName, TimeSpan DownloadUrlTimeout) : IConfig;