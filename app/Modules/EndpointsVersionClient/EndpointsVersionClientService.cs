using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.EndpointsVersionClient;

public class EndpointsVersionClientService(ISession session) : ModelServiceBase<EndpointsVersionClientEntity>(session), IEndpointsVersionClientContract;