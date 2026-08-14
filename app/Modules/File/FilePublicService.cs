using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;
using No1.FaraBank.Api.Services.Security.Expression;

namespace No1.FaraBank.Api.Modules.File;

public class FilePublicService(
	IAuthorizationExpressionEvaluatorContract authorizationExpressionEvaluator,
	IFileCoreContract fileCoreService,
	NHibernate.ISession session,
	StorageConfig storageConfig,
	IAmazonS3 s3
) : ModelServiceBase<FileEntity>(session), IFilePublicContract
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

	async Task<StreamFileOutput> IFilePublicContract.Stream(Guid versionGlobalId) {
		var file = (await fileCoreService.GetByVersionGlobalID(versionGlobalId)) ?? throw new StaticEntityNotFoundException<FileEntity>(x => x.VersionGlobalID, versionGlobalId);
		if (file.Pattern.AuthorizationExpression.IsUsable() && !authorizationExpressionEvaluator.Evaluate(file.Pattern.AuthorizationExpression)) {
			throw new ForbiddenException();
		}

		var request = new GetObjectRequest {
			BucketName = storageConfig.BucketName,
			Key = versionGlobalId.ToString(),
		};

		try {
			var response = await s3.GetObjectAsync(request);
			return new(
				response.ResponseStream,
				response.Headers.ContentType,
				file.FileName,
				file.Updated.ToDateTimeOffset(),
				new($"\"{versionGlobalId}\""),
				true
			);
		} catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound) {
			throw new StaticEntityNotFoundException<FileEntity>(x => x.VersionGlobalID, versionGlobalId);
		}
	}
}