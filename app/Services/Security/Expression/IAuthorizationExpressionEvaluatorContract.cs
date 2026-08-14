using FluentNHibernate.Conventions.Helpers;
using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Shared;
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