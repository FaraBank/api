using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;

namespace No1.FaraBank.Api.Modules.File;

public interface IFilePublicContract : IModelServiceContract<FileEntity>
{
	Task<FilePublicPortable?> PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken = default);

	Task<(string ContentType, Stream Stream)?> Stream(Guid versionGlobalId);
}