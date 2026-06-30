namespace No1.FaraBank.Api.Services.Security.Scope;

using DynamicExpresso;
using System.Collections.Generic;

public sealed record CompiledScopeExpression(Lambda Lambda, List<Binding> Bindings);