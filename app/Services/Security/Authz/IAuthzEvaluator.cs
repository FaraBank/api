namespace No1.FaraBank.Api.Services.Security.Authz;

public interface IAuthzEvaluator
{
	Task<bool> EvaluateAsync(AuthzContext context);
}