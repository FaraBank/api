using No1.Commons.Exceptions;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Enums;

namespace No1.FaraBank.Api.Config;

public record StorageConfig(string ServiceUrl, string PublicUrl, string AccessKey, string SecretKey, string PrivateBucketName, string PublicBucketName, TimeSpan DownloadUrlTimeout) : IConfig
{
	public string BucketName(UploadedFileDownloadMode mode) {
		return mode switch {
			UploadedFileDownloadMode.Direct => PublicBucketName,
			UploadedFileDownloadMode.Proxy => PrivateBucketName,
			_ => throw new UnsupportedEnumException<UploadedFileDownloadMode>(mode),
		};
	}
}