using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.EndpointsVersionClient;

public class EndpointsVersionClientService(NHibernate.ISession session) : ModelServiceBase<EndpointsVersionClientEntity>(session), IEndpointsVersionClientContract
{
}