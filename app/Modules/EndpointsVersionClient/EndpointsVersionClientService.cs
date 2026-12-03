using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.EndpointsVersionClient;

public class EndpointsVersionClientService(Nession session) : ModelServiceBase<EndpointsVersionClientEntity>(session), IEndpointsVersionClientContract;