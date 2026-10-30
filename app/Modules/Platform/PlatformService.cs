using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.Platform;

public class PlatformService(Nession session) : ModelServiceBase<PlatformEntity>(session), IPlatformContract;