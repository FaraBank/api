using NodaTime;
using System.Runtime.CompilerServices;

namespace No1.FaraBank.Api.Contracts;

public interface IClockContract
{
	Instant Now(string? usage = null, [CallerFilePath] string file = "", [CallerMemberName] string member = "", [CallerLineNumber] int line = 0);
}