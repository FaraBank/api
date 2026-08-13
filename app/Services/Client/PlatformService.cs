using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Modules.Platform;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Client;

public class PlatformService(NHibernate.ISession session) : ModelServiceBase<PlatformEntity>(session), IPlatformContract
{
}