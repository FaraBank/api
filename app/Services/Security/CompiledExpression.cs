using DynamicExpresso;

namespace No1.FaraBank.Api.Services.Security;

public sealed record CompiledExpression(Lambda Lambda, List<Binding> Bindings);