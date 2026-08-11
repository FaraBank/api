using Amazon.S3;
using Amazon.S3.Model;
using No1.asp.NET.Commons.Extensions;
using No1.FaraBank.Api.Config;

namespace No1.FaraBank.Api.Extensions;

public static class ProgramStorageExtensions
{
	public static void EnableStorage(this WebApplicationBuilder builder) {
		var storageConfig = builder.Configuration.GetNeededConfig<StorageConfig>();

		builder.Services.AddSingleton<IAmazonS3>(_ => {
			return new AmazonS3Client(
				storageConfig.AccessKey,
				storageConfig.SecretKey,
				new AmazonS3Config {
					ServiceURL = storageConfig.ServiceUrl,
					ForcePathStyle = true,
				});
		});
	}

	public static async Task UseStorage(this WebApplication app) {
		using var scope = app.Services.CreateScope();
		var s3 = scope.ServiceProvider.GetRequiredService<IAmazonS3>();
		var storageConfig = scope.ServiceProvider.GetRequiredService<StorageConfig>();

		try {
			await s3.HeadBucketAsync(new HeadBucketRequest { BucketName = storageConfig.BucketName, });
		} catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) {
			await s3.PutBucketAsync(new PutBucketRequest { BucketName = storageConfig.BucketName, });
		}
	}
}