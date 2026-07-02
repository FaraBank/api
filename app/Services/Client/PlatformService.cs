using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Models.Client;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Client;

public class PlatformService(NHibernate.ISession session, IClockContract clock) : ModelServiceBase<PlatformEntity>(session, clock), IPlatformContract
{
}