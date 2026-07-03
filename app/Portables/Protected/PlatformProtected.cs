using No1.FaraBank.Api.Models.Client;

namespace No1.FaraBank.Api.Portables.Protected;

public record PlatformProtected(string Name)
{
	internal static PlatformProtected Create(PlatformEntity entity) => new PlatformProtected(entity.Name);
}