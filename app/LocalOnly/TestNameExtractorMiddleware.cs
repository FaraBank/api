using Microsoft.Extensions.Primitives;
using Serilog.Context;

namespace No1.FaraBank.Api.LocalOnly;

public class TestNameExtractorMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context) {
		ArgumentNullException.ThrowIfNull(context);

		if (context.Request.Headers.TryGetValue("X-Test", out StringValues value)) {
			LogContext.PushProperty("TestName", value.ToString());
		}

		await next(context);
	}
}