namespace No1.FaraBank.Api.Services.Security.Authz;

public class ServiceProviderAuthzEvaluator : IAuthzEvaluator
{
	private readonly IServiceProvider serviceProvider;

	public ServiceProviderAuthzEvaluator(IServiceProvider serviceProvider) {
		this.serviceProvider = serviceProvider;
	}

	public async Task<bool> EvaluateAsync(AuthzContext context) {
		var handlers = this.serviceProvider.GetServices<IAuthzHandler>();

		foreach (var handler in handlers.OrderBy(h => h.Order)) {
			var result = await handler.HandleAsync(context);
			if (!result) {
				return false;
			}
		}

		return true;
	}
}