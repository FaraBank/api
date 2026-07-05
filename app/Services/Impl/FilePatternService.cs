using NHibernate.Linq;
using No1.Commons.Utility;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables;
using No1.FaraBank.Api.Services.Core;
using static No1.Commons.Utility.CodeUtility;

namespace No1.FaraBank.Api.Services.Impl;

public class FilePatternService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<FilePatternEntity>(session, clock), IFilePatternContract
{
	async Task<FilePatternProtectedPortable?> IFilePatternContract.PersistAsync(FilePatternProtectedParam input, CancellationToken cancellationToken) {
		var entityType = TypeUtility.ResolveType(input.EntityType) ?? throw new BadHttpRequestException($"Type `{input.EntityType}` specified in {ExpressionOf(() => input.EntityType)} can not be loaded.");
		var property = entityType.GetProperty(input.PropertName) ?? throw new BadHttpRequestException($"Property `{input.PropertName}` specified in {ExpressionOf(() => input.PropertName)} does not exist in type {entityType.Name}.");
		if (property.PropertyType != typeof(FileEntity)) {
			throw new BadHttpRequestException($"Property `{input.PropertName}` specified in {ExpressionOf(() => input.PropertName)} has type ({property.PropertyType}) other than ({typeof(FileEntity).Name})");
		}

		var key = $"{entityType.Name}.{property.Name}";

		if ((await session.Query<FilePatternEntity>().Where(x => x.Deleted == null && x.Key == key && x.GlobalID != input.GlobalID).SingleOrDefaultAsync(cancellationToken)) is { } duplicate) {
			throw new BadHttpRequestException($"File pattern ({duplicate.GlobalID}) already uses key {key}");
		}

		var pattern = input.GlobalID.HasValue
			? (await this.GetByGlobalIdAsync(input.GlobalID.Value, cancellationToken)) ?? throw new EntityNotFoundGenericException<FilePatternEntity>(input.GlobalID.Value)
			: new FilePatternEntity();

		pattern.EntityType = entityType;
		pattern.Extensions = input.Extensions;
		pattern.Key = key;
		pattern.PropertName = input.PropertName;
		pattern.StorageLocation = input.StorageLocation;
		pattern.AuthorizationExpression = input.AuthorizationExpression;
		await session.SaveOrUpdateAsync(pattern, cancellationToken);

		return FilePatternProtectedPortable.Create(pattern);
	}

	async Task<FilePatternEntity?> IFilePatternContract.GetByKeyAsync(string patternKey, CancellationToken cancellationToken) {
		return await session.Query<FilePatternEntity>().Where(x => x.Deleted == null && x.Key == patternKey).SingleOrDefaultAsync(cancellationToken);
	}
}