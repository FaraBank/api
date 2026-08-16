using No1.FaraBank.Api.Services.Core;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Modules.Client;

public class ClientService(ISession session) : ModelServiceBase<ClientEntity>(session), IClientContract;