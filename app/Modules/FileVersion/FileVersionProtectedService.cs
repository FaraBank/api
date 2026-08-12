using Amazon.S3;
using Amazon.S3.Model;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using NodaTime.Extensions;

namespace No1.FaraBank.Api.Modules.FileVersion;

public class FileVersionProtectedService(IFileVersionEntityContract fileVersionProvider, NHibernate.ISession session, IClockContract clock, StorageConfig storageConfig, IAmazonS3 s3) : IFileVersionProtectedContract
{
	Task<PagedOutput<FileVersionProtectedPortable>> IFileVersionProtectedContract.PagedAsync(FileVersionProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken) {
		return filter.PagedResultAsync<FileVersionEntity, FileVersionProtectedPortable>(session, sortPagination, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable?> IFileVersionProtectedContract.GetByIdAsync(long id, CancellationToken cancellationToken) {
		return fileVersionProvider.GetByIdAsync(id, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable?> IFileVersionProtectedContract.GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return fileVersionProvider.GetByGlobalIdAsync(globalId, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable> IFileVersionProtectedContract.DeleteByIdAsync(long id, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteByIdAsync(id, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<FileVersionProtectedPortable> IFileVersionProtectedContract.DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteByGlobalIdAsync(globalId, FileVersionProtectedPortable.Create, cancellationToken);
	}

	Task<int> IFileVersionProtectedContract.DeleteAsync(FileVersionProtectedFilter filter, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteAsync(filter, cancellationToken);
	}

	Task<string[]> IFileVersionProtectedContract.DeleteByIDs(string[] ids, CancellationToken cancellationToken) {
		return fileVersionProvider.DeleteByIDs(ids, cancellationToken);
	}

	async Task<string> IFileVersionProtectedContract.Url(Guid globalId, CancellationToken cancellationToken) {
		var version = await ((IFileVersionProtectedContract)this).GetByGlobalIdAsync(globalId, cancellationToken) ?? throw new StaticEntityNotFoundException<FileVersionEntity>(globalId);
		var request = new GetPreSignedUrlRequest {
			BucketName = storageConfig.BucketName,
			Key = version.GlobalID.ToString(),
			Verb = HttpVerb.GET,
			Expires = clock.Now().Plus(storageConfig.DownloadUrlTimeout.ToDuration()).ToDateTimeUtc(),
		};

		var url = await s3.GetPreSignedURLAsync(request);
		if (url.StartsWith("https://", StringComparison.InvariantCultureIgnoreCase) && storageConfig.PublicUrl.StartsWith("http://", StringComparison.InvariantCultureIgnoreCase)) {
			url = url.Replace("https://", "http://", StringComparison.InvariantCultureIgnoreCase);
		}

		return url.Replace(storageConfig.ServiceUrl, storageConfig.PublicUrl);
	}
}