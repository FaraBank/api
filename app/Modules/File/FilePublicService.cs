using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Net.Http.Headers;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Services.Core;
using No1.FaraBank.Api.Services.Security.Expression;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.File;

public class FilePublicService(
	IAuthorizationExpressionEvaluatorContract authorizationExpressionEvaluator,
	IFileCoreContract fileCoreService,
	ISession session,
	StorageConfig storageConfig,
	IAmazonS3 s3
) : ModelServiceBase<FileEntity>(session), IFilePublicContract
{
	[SuppressMessage("Performance", "CA1871:Do not pass a nullable struct to 'ArgumentNullException.ThrowIfNull'", Justification = "_")]
	async Task<FilePublicPortable?> IFilePublicContract.PublicUploadAsync(FileUploadPublicParams input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input.OwnerGlobalID);

		FileEntity fileEntity = await fileCoreService.UploadAsync(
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
		FileEntity file = await fileCoreService.GetByVersionGlobalID(versionGlobalId) ?? throw new StaticEntityNotFoundException<FileEntity>(x => x.VersionGlobalID, versionGlobalId);
		if (file.Pattern.AuthorizationExpression.IsUsable() && !authorizationExpressionEvaluator.Evaluate(file.Pattern.AuthorizationExpression)) {
			throw new ForbiddenException();
		}

		GetObjectRequest request = new() {
			BucketName = storageConfig.BucketName,
			Key = versionGlobalId.ToString(),
		};

		try {
			GetObjectResponse? response = await s3.GetObjectAsync(request);
			return new StreamFileOutput(
				response.ResponseStream,
				response.Headers.ContentType,
				file.FileName,
				file.Updated.ToDateTimeOffset(),
				new EntityTagHeaderValue($"\"{versionGlobalId}\""),
				true
			);
		} catch (AmazonS3Exception ex) when (ex.StatusCode == HttpStatusCode.NotFound) {
			throw new StaticEntityNotFoundException<FileEntity>(x => x.VersionGlobalID, versionGlobalId);
		}
	}
}