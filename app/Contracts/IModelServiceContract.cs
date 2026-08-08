using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts;

public interface IModelServiceContract<TEntity> : IContract
{
	Task<bool> AnyAsync(CancellationToken cancellationToken = default);

	Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<TEntity?> GetByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<TEntity> DeleteByIdAsync(long id, CancellationToken cancellationToken = default);

	Task<TEntity> DeleteByGlobalIdAsync(Guid globalId, CancellationToken cancellationToken = default);

	Task<string[]> DeleteByIDs(string[] ids, CancellationToken cancellationToken = default);
}