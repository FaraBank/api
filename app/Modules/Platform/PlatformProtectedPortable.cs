namespace No1.FaraBank.Api.Modules.Platform;

public record PlatformProtectedPortable(string Name)
{
	internal static PlatformProtectedPortable Create(PlatformEntity entity) {
		return new PlatformProtectedPortable(entity.Name);
	}
}