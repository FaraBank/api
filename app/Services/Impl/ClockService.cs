using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts;
using NodaTime;

namespace No1.FaraBank.Api.Services.Impl;

public class ClockService : IClockContract, IContract
{
	Instant IClockContract.Now(string? usage, string file, string member, int line) {
		return SystemClock.Instance.GetCurrentInstant();
	}
}