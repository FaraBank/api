using NHibernate.Linq;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Services.Core;

public abstract class ModelServiceBase<TEntity>(NHibernate.ISession session) : ISelf
where TEntity : EntityBase
{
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

	public async Task<bool> AnyAsync(CancellationToken cancellationToken = default) => (await session.Query<TEntity>().Select(x => (long?)x.ID).Take(1).FirstOrDefaultAsync(cancellationToken: cancellationToken)).HasValue;

	public async Task DeleteByIDs(string[] ids, CancellationToken cancellationToken) {
		if (ids.IsUseless()) {
			throw new BadHttpRequestException("No ID specified");
		}

		var longIds = new List<long>();
		var guidIds = new List<Guid>();

		foreach (var id in ids) {
			if (id.IsUseless()) {
				continue;
			}

			if (long.TryParse(id, out var parsedLong)) {
				longIds.Add(parsedLong);
			} else if (Guid.TryParse(id, out var parsedGuid)) {
				guidIds.Add(parsedGuid);
			} else {
				throw new BadHttpRequestException($"Value {id} is not valid ID.");
			}
		}

		if (longIds.Count > 0 && guidIds.Count > 0) {
			throw new BadHttpRequestException("Only one kind of identifier must be provided.");
		}

		if (longIds.Count == 0 && guidIds.Count == 0) {
			throw new BadHttpRequestException("At least one id must be provided");
		}

		var entities = longIds.IsUsable()
			? await session.Query<TEntity>().Where(x => longIds.Contains(x.ID)).ToListAsync(cancellationToken)
			: await session.Query<TEntity>().Where(x => guidIds.Contains(x.GlobalID)).ToListAsync(cancellationToken);

		foreach (var entity in entities) {
			await session.DeleteAsync(entity, cancellationToken);
		}
	}
}