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
}