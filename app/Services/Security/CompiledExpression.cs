namespace No1.FaraBank.Api.Services.Security;

using DynamicExpresso;
using System.Collections.Generic;

public sealed record CompiledExpression(Lambda Lambda, List<Binding> Bindings);