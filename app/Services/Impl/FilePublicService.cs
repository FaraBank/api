using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FilePublicService(IFileEntityContract fileService, NHibernate.ISession session) : ModelServiceBase<FileEntity>(session), IFilePublicContract
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1871:Do not pass a nullable struct to 'ArgumentNullException.ThrowIfNull'", Justification = "_")]
	async Task<FilePublicPortable?> IFilePublicContract.PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input.OwnerGlobalID);

		var fileEntity = await fileService.UploadAsync(input.OwnerGlobalID, input.GlobalID, input.PatternKey, input.EntityGlobalID, input.File, () => fileService.GetByGlobalIdAndOwnerIdAsync(input.GlobalID!.Value, input.OwnerGlobalID!.Value, cancellationToken), cancellationToken);

		return FilePublicPortable.Create(fileEntity);
	}
}