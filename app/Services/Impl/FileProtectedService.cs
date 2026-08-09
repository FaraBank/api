using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FileProtectedService(IFileEntityContract fileService, NHibernate.ISession session) : ModelServiceBase<FileEntity>(session), IFileProtectedContract
{
	Task<FileProtectedPortable> IFileProtectedContract.DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return fileService.DeleteByGlobalIdAsync(globalId, FileProtectedPortable.Create, cancellationToken);
	}

	Task<FileProtectedPortable> IFileProtectedContract.DeleteByIdAsync(long id, CancellationToken cancellationToken) {
		return fileService.DeleteByIdAsync(id, FileProtectedPortable.Create, cancellationToken);
	}

	Task<FileProtectedPortable?> IFileProtectedContract.GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return fileService.GetByGlobalIdAsync(globalId, FileProtectedPortable.Create, cancellationToken);
	}

	Task<FileProtectedPortable?> IFileProtectedContract.GetByIdAsync(long id, CancellationToken cancellationToken) {
		return fileService.GetByIdAsync(id, FileProtectedPortable.Create, cancellationToken);
	}

	Task<PagedOutput<FileProtectedPortable>> IFileProtectedContract.PagedAsync(FileProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken) {
		return filter.PagedResultAsync<FileEntity, FileProtectedPortable>(session, sortPagination, FileProtectedPortable.Create, cancellationToken);
	}

	async Task<FileProtectedPortable?> IFileProtectedContract.ProtectedUploadAsync(FileUploadProtectedParam input, CancellationToken cancellationToken) {
		var fileEntity = await fileService.UploadAsync(null, input.GlobalID, input.PatternKey, input.EntityGlobalID, input.File, CurrentFile, cancellationToken);

		return FileProtectedPortable.Create(fileEntity);
	}

	private async Task<FileEntity?> CurrentFile(Guid? globalId, Guid? ownerGlobalId, Guid entityGloabalId, FilePatternEntity pattern) {
		var filter = new FileProtectedFilter() {
			GlobalID = globalId.HasValue ? new ComparableFilter<Guid>(globalId.Value) : null,
		};

		return await filter.UniqueResultAsync<FileEntity>(session);
	}
}