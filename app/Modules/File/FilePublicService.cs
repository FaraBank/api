using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.File;

public class FilePublicService(IFileCoreContract fileCoreService, NHibernate.ISession session, StorageConfig storageConfig, IAmazonS3 s3) : ModelServiceBase<FileEntity>(session), IFilePublicContract
{
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1871:Do not pass a nullable struct to 'ArgumentNullException.ThrowIfNull'", Justification = "_")]
	async Task<FilePublicPortable?> IFilePublicContract.PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input.OwnerGlobalID);

		var fileEntity = await fileCoreService.UploadAsync(
			input.OwnerGlobalID,
			input.GlobalID,
			input.PatternKey,
			input.EntityGlobalID,
			input.File,
			cancellationToken
		);

		return FilePublicPortable.Create(fileEntity);
	}

	async Task<(string ContentType, Stream Stream)?> IFilePublicContract.Stream(Guid versionGlobalId) {
		var file = (await fileCoreService.GetByVersionGlobalID(versionGlobalId)) ?? throw new StaticEntityNotFoundException<FileEntity>(x => x.VersionGlobalID, versionGlobalId);
		if (file.Pattern.AuthorizationExpression.IsUsable()) {
		}

		var request = new GetObjectRequest {
			BucketName = storageConfig.BucketName,
			Key = versionGlobalId.ToString(),
		};

		try {
			var response = await s3.GetObjectAsync(request);
			return (response.Headers.ContentType, response.ResponseStream);
		} catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) {
			return null;
		}
	}
}