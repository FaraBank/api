using Amazon.S3;
using Amazon.S3.Model;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;
using NodaTime.Extensions;

namespace No1.FaraBank.Api.Modules.FileVersion;

public class FileVersionCoreService(Nession session, IClockContract clock, StorageConfig storageConfig, IAmazonS3 s3) : ModelServiceBase<FileVersionEntity>(session), IFileVersionCoreContract
{
	private readonly string httpServiceUrl = storageConfig.ServiceUrl.Replace("https://", "http://", StringComparison.InvariantCultureIgnoreCase);

	private readonly string secureServiceUrl = storageConfig.ServiceUrl.Replace("http://", "https://", StringComparison.InvariantCultureIgnoreCase);

	Task<int> IFileVersionCoreContract.DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken) {
		return filter.DeleteResultAsync<FileVersionEntity>(session, cancellationToken);
	}

	async Task<string> IFileVersionCoreContract.SignedUrl(Guid globalId, CancellationToken cancellationToken) {
		FileVersionEntity version = await ((IFileVersionCoreContract)this).GetByGlobalIdAsync(globalId, x => x, cancellationToken) ?? throw new StaticEntityNotFoundException<FileVersionEntity>(globalId);
		GetPreSignedUrlRequest request = new() {
			BucketName = storageConfig.BucketName(version.File.Pattern.DownloadMode),
			Key = version.GlobalID.ToString(),
			Verb = HttpVerb.GET,
			Expires = clock.Now().Plus(storageConfig.DownloadUrlTimeout.ToDuration()).ToDateTimeUtc(),
		};

		string? url = await s3.GetPreSignedURLAsync(request);

		if (url.StartsWith(httpServiceUrl)) {
			return url.Replace(httpServiceUrl, storageConfig.PublicUrl);
		} else if (url.StartsWith(secureServiceUrl)) {
			return url.Replace(secureServiceUrl, storageConfig.PublicUrl);
		} else {
			throw new InvalidOperationException($"Url `{url}` is not starting with neigher {httpServiceUrl} nor {secureServiceUrl}");
		}
	}

	async Task<string> IFileVersionCoreContract.PermanentUrl(Guid globalId, CancellationToken cancellationToken) {
		FileVersionEntity version = await ((IFileVersionCoreContract)this).GetByGlobalIdAsync(globalId, x => x, cancellationToken) ?? throw new StaticEntityNotFoundException<FileVersionEntity>(globalId);
		return $"/v1/Public/Files/{version.GlobalID}";
	}
}