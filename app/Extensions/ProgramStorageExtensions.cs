using Amazon.Runtime;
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
				RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
				ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
			}));
	}

	public static async Task UseStorage(this WebApplication app) {
		using IServiceScope scope = app.Services.CreateScope();
		IAmazonS3 s3 = scope.ServiceProvider.GetRequiredService<IAmazonS3>();
		StorageConfig storageConfig = scope.ServiceProvider.GetRequiredService<StorageConfig>();

		await EnsureBucketAsync(s3, storageConfig.PrivateBucketName);
		await EnsureBucketAsync(s3, storageConfig.PublicBucketName);
		await s3.PutBucketPolicyAsync(new PutBucketPolicyRequest {
			BucketName = storageConfig.PublicBucketName,
			Policy = PublicReadPolicy(storageConfig.PublicBucketName),
		});
	}

	private static async Task EnsureBucketAsync(IAmazonS3 s3, string bucketName) {
		try {
			await s3.HeadBucketAsync(new HeadBucketRequest { BucketName = bucketName, });
		} catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound) {
			await s3.PutBucketAsync(new PutBucketRequest { BucketName = bucketName, });
		}
	}

	private static string PublicReadPolicy(string bucketName) {
		return $$"""
			{
				"Version": "2012-10-17",
				"Statement": [
					{
						"Effect": "Allow",
						"Principal": "*",
						"Action": ["s3:GetObject"],
						"Resource": ["arn:aws:s3:::{{bucketName}}/*"]
					}
				]
			}
			""";
	}
}