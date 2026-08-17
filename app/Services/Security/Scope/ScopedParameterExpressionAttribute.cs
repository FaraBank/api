namespace No1.FaraBank.Api.Services.Security.Scope;

/// <summary>
/// Applied on a specific action parameter. Its evaluated value replaces the parameter's actual value.
/// </summary>
/// <param name="conditionExpression">If provided, will be evaluated and only was true, the <see cref="ProviderExpression"/> will be evaluated. Output of this expression must be of type boolean. If was not provided, then <see cref="ProviderExpression"/> will be evaluated.</param>
/// <param name="propertyPath">Returned value of <see cref="ProviderExpression"/> will be set to argument with this attribute if <see cref="PropertyPath"/> is not provided. If <see cref="PropertyPath"/> was provided, output of <see cref="ProviderExpression"/> will be assigned to <see cref="PropertyPath"/>.</param>
/// <param name="providerExpression">This expression supposed to change the input value for applying security requirement. For example imagine user wants to search between entities and then create and pass a filter object. This expression must get that object and alter it (for example set the current user to Owner property of filter) in the way that no security breach happen.</param>
[AttributeUsage(AttributeTargets.Parameter, AllowMultiple = true)]
public class ScopedParameterExpressionAttribute(string? conditionExpression, string? propertyPath, string providerExpression) : Attribute
{
	public ScopedParameterExpressionAttribute(string expression) : this(null, null, expression) {
	}

	public ScopedParameterExpressionAttribute(string propertyPath, string expression) : this(null, propertyPath, expression) {
	}

	public string ProviderExpression { get; } = providerExpression ?? throw new ArgumentNullException(nameof(providerExpression));

	/// <summary>
	///     Gets optional dot-separated path to a property/field on the parameter object to update
	///     (e.g. "OwnerId" or "Owner.Id"). If null/empty, the whole parameter value is replaced.
	/// </summary>
	public string? PropertyPath { get; } = propertyPath;

	/// <summary>
	///     Gets optional boolean expression. If specified and evaluates to false, the value change
	///     is skipped. If not specified, the value change is always applied.
	///     Has access to the same variables as Expression (action arguments, User, @Service tokens).
	/// </summary>
	public string? ConditionExpression { get; } = conditionExpression;
}