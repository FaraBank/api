using No1.FaraBank.Api.Exceptions.Core;
using System.Linq.Expressions;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class ParameterException<TParam>(TParam input, Expression<Func<TParam, object>> param, string reason) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Value `{param.Compile()(input)}` specified in `{GetPropertyPath(param)}` is not valid because `{reason}`.")
{
	public static void ThrowIf(bool condition, TParam input, Expression<Func<TParam, object>> param, string reason) {
		if (condition) {
			throw new ParameterException<TParam>(input, param, reason);
		}
	}

	private static string GetPropertyPath<T>(Expression<Func<T, object>> expression) {
		Expression? body = expression.Body;

		if (body is UnaryExpression unary &&
			unary.NodeType == ExpressionType.Convert) {
			body = unary.Operand;
		}

		var members = new Stack<string>();

		while (body is MemberExpression member) {
			members.Push(member.Member.Name);
			body = member.Expression;
		}

		return string.Join(".", members);
	}
}