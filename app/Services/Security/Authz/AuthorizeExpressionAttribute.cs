namespace No1.FaraBank.Api.Services.Security.Authz;

using Microsoft.AspNetCore.Authorization;

/// <summary>
/// Declares an authorization expression to evaluate before executing the action.
///
/// Special syntax:
///
/// @IService.Method(...)   Resolve IService from IServiceProvider
/// $parameter             Action parameter / Route value
///
/// Example:
/// User.Id == @IBankAccountRepository.Load($id).Owner.Id.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public sealed class AuthorizeExpressionAttribute : AuthorizeAttribute
{
	public const string PolicyPrefix = "Expr:";

	public AuthorizeExpressionAttribute(string expression) {
		this.Policy = PolicyPrefix + expression;
	}
}