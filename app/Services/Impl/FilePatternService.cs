using NHibernate;
using NHibernate.Linq;
using No1.Commons.Utility;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Query;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FilePatternService(ISessionFactory sessionFactory, NHibernate.ISession session) : ModelServiceBase<FilePatternEntity>(session), IFilePatternContract
{
	async Task<FilePatternProtectedPortable?> IFilePatternContract.PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken) {
		var entityType = TypeUtility.ResolveType(input.EntityType) ?? throw new ParameterException<FilePatternProtectedParam>(input, x => x.EntityType, "Type can not be loaded.");
		_ = sessionFactory.GetClassMetadata(entityType) ?? throw new ParameterException<FilePatternProtectedParam>(input, x => x.EntityType, "Type is not an entity.");
		var property = entityType.GetProperty(input.PropertyName) ?? throw new ParameterException<FilePatternProtectedParam>(input, x => x.PropertyName, $"Property does not exist in type {entityType.Name}.");
		ParameterException<FilePatternProtectedParam>.ThrowIf(property.PropertyType != typeof(FileEntity), input, x => x.PropertyName, $"Property has type `{property.PropertyType.Name}` instead of `{typeof(FileEntity).Name}`");

		var key = $"{entityType.Name}.{property.Name}";

		if ((await session.Query<FilePatternEntity>().Where(x => x.Key == key && x.GlobalID != input.GlobalID).SingleOrDefaultAsync(cancellationToken)) is { } duplicate) {
			throw new ParameterException<FilePatternProtectedParam>(input, x => x.EntityType, $"pattern `{duplicate.GlobalID}` already uses key `{key}`");
		}

		var pattern = input.GlobalID.HasValue
			? (await this.GetByGlobalIdAsync(input.GlobalID.Value, cancellationToken)) ?? throw new StaticEntityNotFoundException<FilePatternEntity>(input.GlobalID.Value)
			: new FilePatternEntity();

		pattern.EntityType = entityType;
		pattern.Extensions = input.Extensions;
		pattern.Key = key;
		pattern.PropertyName = input.PropertyName;
		pattern.DownloadMode = input.DownloadMode;
		pattern.AuthorizationExpression = input.AuthorizationExpression;
		pattern.MaxLength = input.MaxLength;
		await session.SaveOrUpdateAsync(pattern, cancellationToken);

		return FilePatternProtectedPortable.Create(pattern);
	}

	async Task<FilePatternEntity?> IFilePatternContract.GetByKeyAsync(string patternKey, CancellationToken cancellationToken) {
		return await session.Query<FilePatternEntity>().Where(x => x.Key == patternKey).SingleOrDefaultAsync(cancellationToken);
	}

	async Task<PagedOutput<FilePatternProtectedPortable>> IFilePatternContract.PagedAsync(FilePatternProtectedFilter filter, PagedInput sortPagination, CancellationToken cancellationToken) {
		return await filter.PagedResultAsync<FilePatternEntity, FilePatternProtectedPortable>(session, sortPagination, FilePatternProtectedPortable.Create);
	}

	async Task<FilePatternProtectedPortable?> IFilePatternContract.GetByIdAsync(long id, CancellationToken cancellationToken) {
		return (await GetByIdAsync(id, cancellationToken))?.If(FilePatternProtectedPortable.Create);
	}

	async Task<FilePatternProtectedPortable?> IFilePatternContract.GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		return (await GetByGlobalIdAsync(globalId, cancellationToken))?.If(FilePatternProtectedPortable.Create);
	}

	async Task<FilePatternProtectedPortable> IFilePatternContract.DeleteByIdAsync(long id, CancellationToken cancellationToken) {
		var entity = await session.Query<FilePatternEntity>().Where(x => x.ID == id).SingleOrDefaultAsync(cancellationToken) ?? throw new StaticEntityNotFoundException<FilePatternEntity>(id);
		return await DeleteAsync(entity, cancellationToken);
	}

	async Task<FilePatternProtectedPortable> IFilePatternContract.DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken) {
		var entity = await session.Query<FilePatternEntity>().Where(x => x.GlobalID == globalId).SingleOrDefaultAsync(cancellationToken) ?? throw new StaticEntityNotFoundException<FilePatternEntity>(globalId);
		return await DeleteAsync(entity, cancellationToken);
	}

	async Task<int> IFilePatternContract.DeleteAsync(FilePatternProtectedFilter filter, CancellationToken cancellationToken) {
		return await filter.DeleteResultAsync<FilePatternEntity>(session, cancellationToken);
	}

	public override async Task<FilePatternProtectedPortable> DeleteAsync(FilePatternEntity entity, CancellationToken cancellationToken = default) {
		var filesCount = await session.Query<FileEntity>().Where(x => x.Pattern == entity).CountAsync(cancellationToken);
		if (filesCount > 0) {
			throw new BadHttpRequestException($"Unable to delete FilePattern. It is being used for {filesCount} files");
		}

		await session.DeleteAsync(entity, cancellationToken);
		return FilePatternProtectedPortable.Create(entity);
	}
}