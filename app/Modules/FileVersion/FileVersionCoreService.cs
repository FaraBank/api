using Amazon.S3;
using Amazon.S3.Model;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;
using NodaTime.Extensions;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.FileVersion;

public class FileVersionCoreService(ISession session, IClockContract clock, StorageConfig storageConfig, IAmazonS3 s3) : ModelServiceBase<FileVersionEntity>(session), IFileVersionCoreContract
{
	Task<int> IFileVersionCoreContract.DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken) {
		return filter.DeleteResultAsync<FileVersionEntity>(session, cancellationToken);
	}

	async Task<string> IFileVersionCoreContract.SignedUrl(Guid globalId, CancellationToken cancellationToken) {
		FileVersionEntity version = await ((IFileVersionCoreContract)this).GetByGlobalIdAsync(globalId, x => x, cancellationToken) ?? throw new StaticEntityNotFoundException<FileVersionEntity>(globalId);
		GetPreSignedUrlRequest request = new() {
			BucketName = storageConfig.BucketName,
			Key = version.GlobalID.ToString(),
			Verb = HttpVerb.GET,
			Expires = clock.Now().Plus(storageConfig.DownloadUrlTimeout.ToDuration()).ToDateTimeUtc(),
		};

		string? url = await s3.GetPreSignedURLAsync(request);
		if (url.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase) && storageConfig.PublicUrl.StartsWith("http://", StringComparison.InvariantCultureIgnoreCase)) {
			url = url.Replace("https://", "http://", StringComparison.InvariantCultureIgnoreCase);
		}

		return url.Replace(storageConfig.ServiceUrl, storageConfig.PublicUrl);
	}

	async Task<string> IFileVersionCoreContract.PermanentUrl(Guid globalId, CancellationToken cancellationToken) {
		FileVersionEntity version = await ((IFileVersionCoreContract)this).GetByGlobalIdAsync(globalId, x => x, cancellationToken) ?? throw new StaticEntityNotFoundException<FileVersionEntity>(globalId);
		return $"/v1/Public/Files/{version.GlobalID}";
	}
}