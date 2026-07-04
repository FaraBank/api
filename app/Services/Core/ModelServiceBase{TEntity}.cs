using NHibernate.Linq;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Services.Core;

public abstract class ModelServiceBase<TEntity>(NHibernate.ISession session, IClockContract clock) : ISelf
where TEntity : EntityBase
{
	public async Task<IList<TEntity>> PagedAsync(Pagination<TEntity> pagination, CancellationToken cancellationToken = default) {
		return await session
			.Query<TEntity>()
			.Where(x => x.Deleted == null)
			.OrderBy(x => x.ID)
			.Skip(pagination.StartRowIndex)
			.Take(pagination.Size)
			.ToListAsync(cancellationToken);
	}

	public async Task PersistAsync(TEntity item, CancellationToken cancellationToken = default) {
		await session.SaveOrUpdateAsync(item, cancellationToken);
	}

	public async Task DeleteAsync(TEntity entity, CancellationToken cancellationToken = default) {
		entity.Deleted = clock.Now();
		await session.UpdateAsync(entity, cancellationToken);
	}

	public async Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default) {
		return await session.Query<TEntity>().Where(x => x.ID == id && x.Deleted == null).SingleOrDefaultAsync(cancellationToken);
	}

	public async Task<TEntity?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default) {
		return await session.Query<TEntity>().Where(x => x.GlobalID == globalId && x.Deleted == null).SingleOrDefaultAsync(cancellationToken);
	}

	public async Task<bool> AnyAsync(CancellationToken cancellationToken = default) => (await session.Query<TEntity>().Where(x => x.Deleted == null).Select(x => (long?)x.ID).Take(1).FirstOrDefaultAsync(cancellationToken: cancellationToken)).HasValue();
}