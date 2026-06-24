using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Contracts.Security;
using System.Security.Claims;

namespace No1.FaraBank.Api.Services.Security.Requirements;

public class OwnedResourceRequirementHandler : IAuthorizationRequirementHandler
{
	Type IAuthorizationRequirementHandler.SupportedRequirementType => throw new NotImplementedException();

	Task<bool> IAuthorizationRequirementHandler.EvaluateAsync(ClaimsPrincipal user, object? resource, IAuthorizationRequirement requirement) {
		if (requirement is not OwnedResourceRequirement) {
			return Task.FromResult(false);
		}

		return Task.FromResult(true);
	}
}