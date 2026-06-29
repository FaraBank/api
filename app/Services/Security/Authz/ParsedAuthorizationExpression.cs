namespace No1.FaraBank.Api.Services.Security.Authz;

internal sealed record ParsedAuthorizationExpression(
	string ProcessedExpression,
	IReadOnlyList<string> ServiceNames,
	IReadOnlyList<string> ParameterNames
);