using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Expression;

/// <summary>
/// Applies a boolean authorization expression to a controller class or action.
/// </summary>
/// <remarks>
/// <para><c>User</c> — the current logged-in user (<see cref="Shared.LoggedInUser"/>).</para>
/// <para><c>@ServiceName</c> — a service resolved from the ASP.NET Core service provider (type name, e.g. <c>@IBankAccountContract</c>).</para>
/// <para><c>#parameterName</c> — an action parameter bound from route or query (e.g. <c>#id</c>).</para>
/// <para>Example: <c>User.Roles.Contains("Owner") &amp;&amp; #id &gt; 0</c>.</para>
/// </remarks>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class AuthorizationExpressionAttribute : AuthorizeAttribute
{
	public const string PolicyPrefix = nameof(AuthorizationExpressionAttribute) + ";";

	public AuthorizationExpressionAttribute(string expression) {
		ArgumentException.ThrowIfNullOrWhiteSpace(expression);
		this.Policy = PolicyPrefix + expression;
	}
}