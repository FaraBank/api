using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace No1.FaraBank.Api.Services.Security.Authz;

/// <summary>
/// Dynamically creates authorization policies for expressions.
///
/// Example:
/// Policy = "Expr:User.Id == @IBankAccountRepository.Load($id).Owner.Id".
/// </summary>
public sealed class ExpressionPolicyProvider : DefaultAuthorizationPolicyProvider
{
	public ExpressionPolicyProvider(
		IOptions<AuthorizationOptions> options)
		: base(options) {
	}

	public override Task<AuthorizationPolicy?> GetPolicyAsync(
		string policyName) {
		if (!policyName.StartsWith(
				AuthorizeExpressionAttribute.PolicyPrefix,
				StringComparison.Ordinal)) {
			return base.GetPolicyAsync(policyName);
		}

		var expression =
			policyName.Substring(
				AuthorizeExpressionAttribute.PolicyPrefix.Length);

		var policy =
			new AuthorizationPolicyBuilder()
				.RequireAuthenticatedUser()
				.AddRequirements(
					new ExpressionRequirement(expression))
				.Build();

		return Task.FromResult<AuthorizationPolicy?>(policy);
	}
}