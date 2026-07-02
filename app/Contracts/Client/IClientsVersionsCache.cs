using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Portables.Protected;

namespace No1.FaraBank.Api.Contracts.Client;

public interface IClientsVersionsCache : ISingleton
{
	IReadOnlyDictionary<string, ClientVersionProtected> Cache { get; }
}