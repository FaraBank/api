using No1.FaraBank.Api.Models.Client;

namespace No1.FaraBank.Api.Portables;

public record PlatformProtectedPortable(string Name)
{
	internal static PlatformProtectedPortable Create(PlatformEntity entity) => new PlatformProtectedPortable(entity.Name);
}