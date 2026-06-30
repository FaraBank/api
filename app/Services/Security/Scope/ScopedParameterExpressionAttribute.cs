namespace No1.FaraBank.Api.Services.Security.Scope;

// Applied on a specific action parameter. Its evaluated value replaces the parameter's actual value.
[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
public class ScopedParameterExpressionAttribute(string? conditionExpression, string? propertyPath, string expression) : Attribute
{
	public ScopedParameterExpressionAttribute(string expression) : this(null, null, expression) {
	}

	public ScopedParameterExpressionAttribute(string propertyPath, string expression) : this(null, propertyPath, expression) {
	}

	public string Expression { get; } = expression ?? throw new ArgumentNullException(nameof(expression));

	/// <summary>
	/// Gets optional dot-separated path to a property/field on the parameter object to update
	/// (e.g. "OwnerId" or "Owner.Id"). If null/empty, the whole parameter value is replaced.
	/// </summary>
	public string? PropertyPath { get; } = propertyPath;

	/// <summary>
	/// Gets optional boolean expression. If specified and evaluates to false, the value change
	/// is skipped. If not specified, the value change is always applied.
	/// Has access to the same variables as Expression (action arguments, User, @Service tokens).
	/// </summary>
	public string? ConditionExpression { get; } = conditionExpression;
}