using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.Platform;

public class PlatformService(ISession session) : ModelServiceBase<PlatformEntity>(session), IPlatformContract;