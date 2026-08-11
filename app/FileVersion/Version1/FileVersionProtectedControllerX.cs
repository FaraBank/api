using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Controllers.Core;
using No1.FaraBank.Api.Security;
using No1.FaraBank.Api.Services.Security.Permission;

namespace No1.FaraBank.Api.FileVersion.Version1;

[Route($"{VersionedAudiencedEndpoint.Version1Protected.Prefix}/FileVersionsX")]
[ApiController]
public class FileVersionProtectedControllerX(StorageConfig storageConfig, IAmazonS3 s3) : ControllerBase
{
	[HttpGet("{key}/Stream")]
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

	[HttpGet("{key}/Url")]
	[AuthorizationPermission(Permissions.ProtectedFileVersionRead)]
	public async Task<string> Download(string key) {
		var request = new GetPreSignedUrlRequest {
			BucketName = storageConfig.BucketName,
			Key = key,
			Verb = HttpVerb.GET,
			Expires = DateTime.UtcNow.AddMinutes(5),
		};

		var url = await s3.GetPreSignedURLAsync(request);
		if (url.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase) && storageConfig.PublicUrl.StartsWith("http://", StringComparison.InvariantCultureIgnoreCase)) {
			url = url.Replace("https://", "http://");
		}

		return url.Replace(storageConfig.ServiceUrl, storageConfig.PublicUrl);
	}
}