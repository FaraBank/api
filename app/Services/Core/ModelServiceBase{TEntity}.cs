using NHibernate.Linq;
using No1.Commons.Utility;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Models.Core;
using System.Diagnostics;

namespace No1.FaraBank.Api.Services.Core;

public abstract class ModelServiceBase<TEntity>(NHibernate.ISession session) : ISelf
	where TEntity : EntityBase
{
	private static Guid? ParseAsGuid(string s) {
		if (Guid.TryParse(s, out var parsed)) {
			return parsed;
		} else {
			return null;
		}
	}

	public async Task<IList<TEntity>> PagedAsync(PagedInput pagination, CancellationToken cancellationToken = default) {
		return await session
			.Query<TEntity>()
			.OrderBy(x => x.ID)
			.Skip(pagination.StartRowIndex())
			.Take(pagination.Size)
			.ToListAsync(cancellationToken);
	}

	public virtual async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default) {
		await session.DeleteAsync(entity, cancellationToken);
	}

	public async Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default) {
		return await session.Query<TEntity>().Where(x => x.ID == id).SingleOrDefaultAsync(cancellationToken);
	}

	public async Task<TEntity?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default) {
		return await session.Query<TEntity>().Where(x => x.GlobalID == globalId).SingleOrDefaultAsync(cancellationToken);
	}

	public async Task<bool> AnyAsync(CancellationToken cancellationToken = default) =>
		(await session.Query<TEntity>().Select(x => (long?)x.ID).Take(1).FirstOrDefaultAsync(cancellationToken: cancellationToken)).HasValue;

	public async Task DeleteByIDs(string[] ids, CancellationToken cancellationToken) {
		if (ids.IsUseless()) {
			throw new BadHttpRequestException("No ID specified");
		}

		var entities = await TryLongIdAsync(ids, cancellationToken)
					   ?? await TryLongGuidAsync(ids, cancellationToken)
					   ?? throw new BadHttpRequestException("No parsable IDs specified");

		foreach (var entity in entities) {
			await session.DeleteAsync(entity, cancellationToken);
		}
	}

	private async Task<IEnumerable<TEntity>?> TryLongIdAsync(string[] ids, CancellationToken cancellationToken) {
		var parsedIDs = ids.Select(x => x.GetLong()).Where(x => x.HasValue).Select(x => x.Value).ToList();
		if (parsedIDs.IsUseless()) {
			return null;
		}

		if (parsedIDs.Count != ids.Length) {
			throw new BadHttpRequestException("Some ids are not long.");
		}

		var entities = await session.Query<TEntity>().Where(x => parsedIDs.Contains(x.ID)).ToListAsync(cancellationToken);

		if (entities.Count != ids.Length) {
			var notFoundIds = parsedIDs.Except(entities.Select(x => x.ID)).ToList();
			throw new StaticEntityNotFoundException<TEntity>(notFoundIds[0]);
		}

		return entities;
	}

	private async Task<IEnumerable<TEntity>?> TryLongGuidAsync(string[] ids, CancellationToken cancellationToken) {
		var parsedIDs = ids.Select(ParseAsGuid).Where(x => x.HasValue).Select(x => x.Value).ToList();
		if (parsedIDs.IsUseless()) {
			return null;
		}

		if (parsedIDs.Count != ids.Length) {
			throw new BadHttpRequestException("Some ids are not Guid.");
		}

		var entities = await session.Query<TEntity>().Where(x => parsedIDs.Contains(x.GlobalID)).ToListAsync(cancellationToken);

		if (entities.Count != ids.Length) {
			var notFoundIds = parsedIDs.Except(entities.Select(x => x.GlobalID)).ToList();
			throw new StaticEntityNotFoundException<TEntity>(notFoundIds[0]);
		}

		return entities;
	}
}