using No1.FaraBank.Api.Autofac;
using System.Reflection;

namespace No1.FaraBank.Api.Services.Security.Expression;

public interface IAuthorizationExpressionEvaluatorContract : IContract
{
	bool Evaluate(
		string expression,
		IDictionary<string, object?>? arguments = null,
		ParameterInfo[]? methodParams = null
	);
}