using System.Diagnostics.CodeAnalysis;
using System.Net;

namespace test.Core;

[SuppressMessage("Design", "CA1032:Implement standard exception constructors", Justification = "_")]
public class DeserializeException<TTarget>(HttpStatusCode status, string json, Exception exception) : Exception($"Unable to convert `{status}` response's output (below json) to {typeof(TTarget).Name} with message: {exception.Message}\n{json}", exception);