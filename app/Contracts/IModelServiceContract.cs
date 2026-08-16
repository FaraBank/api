using No1.FaraBank.Api.Autofac;

namespace No1.FaraBank.Api.Contracts;

public interface IModelServiceContract<TEntity> : IContract
{
	Task<bool> AnyAsync(CancellationToken cancellationToken = default);

	Task<TOutput?> GetByIdAsync<TOutput>(long id, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default);

	Task<TOutput?> GetByGlobalIdAsync<TOutput>(Guid globalId, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default);

	Task<TOutput> DeleteByIdAsync<TOutput>(long id, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default);

	Task<TOutput> DeleteByGlobalIdAsync<TOutput>(Guid globalId, Func<TEntity, TOutput> converter, CancellationToken cancellationToken = default);

	Task<string[]> DeleteByIDsAsync(string[] ids, CancellationToken cancellationToken = default);
}