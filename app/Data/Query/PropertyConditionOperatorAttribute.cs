using No1.Commons.Exceptions;
using System.Collections.Concurrent;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Query;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
internal class PropertyConditionOperatorAttribute(string conditionTemplate) : Attribute
{
	private static readonly ConcurrentDictionary<PropertyConditionOperators, string> Templates = new();

	internal string ConditionTemplate { get; } = conditionTemplate;

	internal static string GetQuery(PropertyConditionOperators @operator) {
		return Templates.GetOrAdd(@operator, GetTemplate);
	}

	private static string GetTemplate(PropertyConditionOperators op) {
		var field = NullExpressionException.Valuable(typeof(PropertyConditionOperators).GetField(op.ToString()));
		var attribute = NullExpressionException.Valuable(field.GetCustomAttribute<PropertyConditionOperatorAttribute>());
		return attribute.ConditionTemplate;
	}
}