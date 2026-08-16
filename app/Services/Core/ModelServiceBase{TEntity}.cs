using NHibernate.Linq;
using No1.Commons.Utility;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Services.Core;

public abstract class ModelServiceBase<TEntity>(ISession session) : IModelServiceContract<TEntity>
	where TEntity : EntityBase
{
	public async Task<TOutput?> GetByIdAsync<TOutput>(long id, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default) {
		TEntity? result = await session.Query<TEntity>().Where(x => x.ID == id).SingleOrDefaultAsync(cancellationToken);
		return result.HasValue() ? converter(result) : default;
	}

	public async Task<TOutput?> GetByGlobalIdAsync<TOutput>(Guid globalId, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default) {
		TEntity? result = await session.Query<TEntity>().Where(x => x.GlobalID == globalId).SingleOrDefaultAsync(cancellationToken);
		return result.HasValue() ? converter(result) : default;
	}

	public async Task<TOutput> DeleteByIdAsync<TOutput>(long id, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default) {
		TEntity entity = await session.Query<TEntity>().Where(x => x.ID == id).SingleOrDefaultAsync(cancellationToken) ?? throw new StaticEntityNotFoundException<TEntity>(id);
		return converter(await DeleteAsync(entity, cancellationToken));
	}

	public async Task<TOutput> DeleteByGlobalIdAsync<TOutput>(Guid globalId, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default) {
		TEntity entity = await session.Query<TEntity>().Where(x => x.GlobalID == globalId).SingleOrDefaultAsync(cancellationToken) ?? throw new StaticEntityNotFoundException<TEntity>(globalId);
		return converter(await DeleteAsync(entity, cancellationToken));
	}

	public async Task<bool> AnyAsync(CancellationToken cancellationToken = default) {
		return (await session.Query<TEntity>().Select(x => (long?)x.ID).Take(1).FirstOrDefaultAsync(cancellationToken)).HasValue;
	}

	public async Task<string[]> DeleteByIDsAsync(string[] ids, CancellationToken cancellationToken = default) {
		if (ids.IsUseless()) {
			throw new BadHttpRequestException("No ID specified");
		}

		IEnumerable<TEntity> entities = await TryLongIdAsync(ids, cancellationToken)
										?? await TryLongGuidAsync(ids, cancellationToken)
										?? throw new BadHttpRequestException("No parsable IDs specified");

		foreach (TEntity entity in entities) {
			await session.DeleteAsync(entity, cancellationToken);
		}

		return ids;
	}

	public async Task<IList<TEntity>> PagedAsync(PagedInput pagination, CancellationToken cancellationToken = default) {
		return await session
			.Query<TEntity>()
			.OrderBy(x => x.ID)
			.Skip(pagination.StartRowIndex())
			.Take(pagination.Size)
			.ToListAsync(cancellationToken);
	}

	public virtual async Task<TEntity> DeleteAsync(TEntity entity, CancellationToken cancellationToken = default) {
		await session.DeleteAsync(entity, cancellationToken);
		return entity;
	}

	private async Task<IEnumerable<TEntity>?> TryLongIdAsync(string[] ids, CancellationToken cancellationToken) {
		List<long> parsedIDs = ids.Select(x => x.ParseAs<long>()).Where(x => x.HasValue).Select(x => x!.Value).ToList();
		if (parsedIDs.IsUseless()) {
			return null;
		}

		if (parsedIDs.Count != ids.Length) {
			throw new BadHttpRequestException("Some ids are not long.");
		}

		List<TEntity>? entities = await session.Query<TEntity>().Where(x => parsedIDs.Contains(x.ID)).ToListAsync(cancellationToken);

		if (entities.Count != ids.Length) {
			List<long> notFoundIds = parsedIDs.Except(entities.Select(x => x.ID)).ToList();
			throw new BadHttpRequestException($"Entities with ID in `{string.Join(", ", notFoundIds)}` not found.");
		}

		return entities;
	}

	private async Task<IEnumerable<TEntity>?> TryLongGuidAsync(string[] ids, CancellationToken cancellationToken) {
		List<Guid> parsedIDs = ids.Select(x => x.ParseAs<Guid>()).Where(x => x.HasValue).Select(x => x!.Value).ToList();
		if (parsedIDs.IsUseless()) {
			return null;
		}

		if (parsedIDs.Count != ids.Length) {
			throw new BadHttpRequestException("Some ids are not Guid.");
		}

		List<TEntity>? entities = await session.Query<TEntity>().Where(x => parsedIDs.Contains(x.GlobalID)).ToListAsync(cancellationToken);

		if (entities.Count != ids.Length) {
			List<Guid> notFoundIds = parsedIDs.Except(entities.Select(x => x.GlobalID)).ToList();
			throw new BadHttpRequestException($"Entities with ID in `{string.Join(", ", notFoundIds)}` not found.");
		}

		return entities;
	}
}