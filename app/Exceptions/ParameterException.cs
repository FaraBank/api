using No1.FaraBank.Api.Exceptions.Core;
using System.Linq.Expressions;
using System.Net;

namespace No1.FaraBank.Api.Exceptions;

public class ParameterException(object value, string param, string reason) : HttpExceptionBase(HttpStatusCode.BadRequest, $"Value `{value}` specified in `{param}` is not valid because `{reason}`.")
{
}