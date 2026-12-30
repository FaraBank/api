using No1.FaraBank.Api.Autofac;
using System.Net;

namespace No1.FaraBank.Api.Config;

public record SwaggerConfig(string ClientID, IEnumerable<string> AllowedCIDRs) : IConfig
{
	public IEnumerable<IPNetwork> AllowedNetworks { get; set; } = AllowedCIDRs.Where(x => x.IsUsable()).Select(IPNetwork.Parse);
}