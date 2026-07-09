namespace No1.FaraBank.Api.Services.Security;

using System;

public sealed record Binding(BindingKind Kind, string Name, Type Type);