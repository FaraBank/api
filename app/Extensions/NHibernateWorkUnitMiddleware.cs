namespace No1.FaraBank.Api.Extensions;

public class NHibernateWorkUnitMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context, NHibernate.ISession session) {
		using var tx = session.BeginTransaction();

		try {
			await next(context);

			if (context.Response.StatusCode < 400) {
				await session.FlushAsync();
				await tx.CommitAsync();
			} else {
				await tx.RollbackAsync();
			}
		} catch {
			if (tx.IsActive) {
				await tx.RollbackAsync();
			}

			throw;
		}
	}
}