namespace No1.FaraBank.Api.Services.Security.Authz;

/// <summary>
/// Represents an action parameter reference found in an authorization expression.
///
/// Example:
///
///     $bankAccountId
///
/// ParameterName = "bankAccountId"
/// VariableName  = "bankAccountId".
/// </summary>
internal sealed class ParameterToken
{
	public string ParameterName { get; }

	/// <summary>
	/// Gets the variable name that will be injected into the expression interpreter.
	/// </summary>
	public string VariableName { get; }

	public ParameterToken(string parameterName) {
		if (string.IsNullOrWhiteSpace(parameterName)) {
			throw new ArgumentException(
				"Parameter name cannot be null or empty.",
				nameof(parameterName));
		}

		this.ParameterName = parameterName;
		this.VariableName = parameterName;
	}

	public override string ToString() {
		return $"${this.ParameterName}";
	}
}