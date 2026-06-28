namespace No1.FaraBank.Api.Services.Security.Authz;

public interface IAuthzHandler
{
	int Order { get; }

	Task<bool> HandleAsync(AuthzContext context);
}