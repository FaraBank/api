using System.Diagnostics.CodeAnalysis;

namespace test.Core;

[SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "_")]
public class TestSetupException(string message) : Exception(message);