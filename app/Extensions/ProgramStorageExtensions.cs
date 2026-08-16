using Amazon.S3;
using Amazon.S3.Model;
using No1.asp.NET.Commons.Extensions;
using No1.FaraBank.Api.Config;
using System.Net;

namespace No1.FaraBank.Api.Extensions;

public static class ProgramStorageExtensions
{
	public static void EnableStorage(this WebApplicationBuilder builder) {
		StorageConfig storageConfig = builder.Configuration.GetNeededConfig<StorageConfig>();

		builder.Services.AddSingleton<IAmazonS3>(_ => new AmazonS3Client(
			storageConfig.AccessKey,
			storageConfig.SecretKey,
			new AmazonS3Config {
				ServiceURL = storageConfig.ServiceUrl,
				ForcePathStyle = true,
			}));
	}

	public static async Task UseStorage(this WebApplication app) {
		using IServiceScope scope = app.Services.CreateScope();
		IAmazonS3 s3 = scope.ServiceProvider.GetRequiredService<IAmazonS3>();
		StorageConfig storageConfig = scope.ServiceProvider.GetRequiredService<StorageConfig>();

		try {
			await s3.HeadBucketAsync(new HeadBucketRequest { BucketName = storageConfig.BucketName, });
		} catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound) {
			await s3.PutBucketAsync(new PutBucketRequest { BucketName = storageConfig.BucketName, });
		}
	}
}