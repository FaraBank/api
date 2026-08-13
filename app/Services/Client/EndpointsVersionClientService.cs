using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Client;

public class EndpointsVersionClientService(NHibernate.ISession session) : ModelServiceBase<EndpointsVersionClientEntity>(session), IEndpointsVersionClientContract
{
}