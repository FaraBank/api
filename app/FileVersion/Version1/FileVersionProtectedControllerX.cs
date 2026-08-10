using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Controllers.Core;

namespace No1.FaraBank.Api.FileVersion.Version1;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FileVersionsX")]
[ApiController]
public class FileVersionProtectedControllerX(StorageConfig storageConfig, IAmazonS3 s3) : ControllerBase
{
	[HttpGet("{key}")]
	public async Task<IActionResult> GetFile(string key) {
		var response = await s3.GetObjectAsync(new GetObjectRequest {
			BucketName = storageConfig.BucketName,
			Key = key,
		});

		return File(
			response.ResponseStream,
			response.Headers.ContentType ?? "application/octet-stream",
			Path.GetFileName(key)
		);
	}
}