namespace No1.FaraBank.Api.Services.Security.Scope;

using System;

public sealed record Binding(BindingKind Kind, string Name, Type Type);