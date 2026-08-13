using No1.FaraBank.Api.Contracts.Client;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Client;

public class ClientService(NHibernate.ISession session) : ModelServiceBase<ClientEntity>(session), IClientContract
{
}