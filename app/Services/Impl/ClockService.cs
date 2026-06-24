using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Contracts;
using NodaTime;

namespace No1.FaraBank.Api.Services.Impl;

public class ClockService : IClockContract, IAutoRegisterContractService
{
	Instant IClockContract.Now(string? usage) => SystemClock.Instance.GetCurrentInstant();
}