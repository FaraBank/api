using Microsoft.AspNetCore.Authorization;

namespace No1.FaraBank.Api.Services.Security.Authz;

/// <summary>
/// Represents an authorization requirement backed by a dynamic expression.
/// </summary>
public sealed class ExpressionRequirement : IAuthorizationRequirement
{
	public string Expression { get; }

	public ExpressionRequirement(string expression) {
		if (string.IsNullOrWhiteSpace(expression)) {
			throw new ArgumentException("Expression cannot be null or empty.", nameof(expression));
		}

		this.Expression = expression;
	}

	public override string ToString() {
		return this.Expression;
	}
}