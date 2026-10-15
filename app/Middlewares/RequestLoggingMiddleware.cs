using System.Text;

namespace No1.FaraBank.Api.Middlewares;

public class RequestLoggingMiddleware(RequestDelegate next)
{
	public async Task InvokeAsync(HttpContext context) {
		ArgumentNullException.ThrowIfNull(context);

		Console.WriteLine($"--- {context.Request.Method} {context.Request.Path} ---");

		foreach (var header in context.Request.Headers) {
			Console.WriteLine($"{header.Key}: {header.Value}");
		}

		foreach (var query in context.Request.Query) {
			Console.WriteLine($"Query {query.Key}: {query.Value}");
		}

		foreach (var pathParam in context.Request.RouteValues) {
			if (pathParam.Key is "controller" or "action") {
				continue;
			}

			Console.WriteLine($"Path {pathParam.Key}: {pathParam.Value}");
		}

		await LogRequestBodyAsync(context.Request);
		await next(context);
	}

	private static async Task LogRequestBodyAsync(HttpRequest request) {
		try {
			string? mediaType = GetMediaType(request.ContentType);
			if (IsMultipartForm(mediaType)) {
				await LogMultipartBodyAsync(request);
				return;
			}

			if (!IsTextMediaType(mediaType)) {
				LogRawFile(request);
				return;
			}

			if (MayHaveBody(request)) {
				await LogTextBodyAsync(request);
			}
		} catch (Exception exception) {
			Console.WriteLine($"Body: <failed to read: {exception.Message}>");
		}
	}

	private static async Task LogMultipartBodyAsync(HttpRequest request) {
		IFormCollection form = await request.ReadFormAsync(request.HttpContext.RequestAborted);
		foreach (var field in form) {
			Console.WriteLine($"Body {field.Key}: {field.Value}");
		}

		foreach (IFormFile file in form.Files) {
			Console.WriteLine($"File {file.Name}: FileName={file.FileName}, ContentType={file.ContentType}, ContentDisposition={file.ContentDisposition}, Size={file.Length}");
		}
	}

	private static async Task LogTextBodyAsync(HttpRequest request) {
		request.EnableBuffering();
		try {
			request.Body.Position = 0;
			using StreamReader reader = new(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, bufferSize: 1024, leaveOpen: true);
			string body = await reader.ReadToEndAsync(request.HttpContext.RequestAborted);
			if (body.Length > 0) {
				Console.WriteLine($"Body: {body}");
			}
		} finally {
			request.Body.Position = 0;
		}
	}

	private static void LogRawFile(HttpRequest request) {
		Console.WriteLine($"File: ContentType={request.ContentType}, ContentDisposition={request.Headers["Content-Disposition"]}, Size={request.ContentLength}");
	}

	private static bool MayHaveBody(HttpRequest request) {
		if (request.ContentLength is 0) {
			return false;
		}

		if (request.ContentLength is > 0 || request.Headers.ContainsKey("Transfer-Encoding")) {
			return true;
		}

		return request.ContentType is not null
			&& !HttpMethods.IsGet(request.Method)
			&& !HttpMethods.IsHead(request.Method)
			&& !HttpMethods.IsDelete(request.Method)
			&& !HttpMethods.IsOptions(request.Method)
			&& !HttpMethods.IsTrace(request.Method);
	}

	private static string? GetMediaType(string? contentType) {
		if (string.IsNullOrEmpty(contentType)) {
			return null;
		}

		int separator = contentType.IndexOf(';');
		return (separator >= 0 ? contentType[..separator] : contentType).Trim();
	}

	private static bool IsMultipartForm(string? mediaType) {
		return mediaType is not null && mediaType.Equals("multipart/form-data", StringComparison.InvariantCultureIgnoreCase);
	}

	private static bool IsTextMediaType(string? mediaType) {
		if (string.IsNullOrEmpty(mediaType)) {
			return true;
		}

		if (mediaType.StartsWith("text/", StringComparison.InvariantCultureIgnoreCase)) {
			return true;
		}

		return mediaType.Equals("application/json", StringComparison.InvariantCultureIgnoreCase)
			|| mediaType.Equals("application/xml", StringComparison.InvariantCultureIgnoreCase)
			|| mediaType.Equals("application/javascript", StringComparison.InvariantCultureIgnoreCase)
			|| mediaType.Equals("application/x-www-form-urlencoded", StringComparison.InvariantCultureIgnoreCase)
			|| mediaType.EndsWith("+json", StringComparison.InvariantCultureIgnoreCase)
			|| mediaType.EndsWith("+xml", StringComparison.InvariantCultureIgnoreCase);
	}
}