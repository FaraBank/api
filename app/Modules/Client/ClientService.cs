using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Modules.Client;

public class ClientService(NHibernate.ISession session) : ModelServiceBase<ClientEntity>(session), IClientContract
{
}