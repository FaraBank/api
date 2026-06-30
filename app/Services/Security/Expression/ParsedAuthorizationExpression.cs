namespace No1.FaraBank.Api.Services.Security.Expression;

internal sealed record ParsedAuthorizationExpression(
	string ProcessedExpression,
	IReadOnlyList<string> ServiceNames,
	IReadOnlyList<string> ParameterNames
);