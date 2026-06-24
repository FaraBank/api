using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Autofac;
using System.Security.Claims;

namespace No1.FaraBank.Api.Contracts.Security;

public interface IAuthorizationRequirementHandler : IAutoRegisterContractService
{
	Type SupportedRequirementType { get; }

	Task<bool> EvaluateAsync(ClaimsPrincipal user, object? resource, IAuthorizationRequirement requirement);
}