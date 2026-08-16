namespace No1.FaraBank.Api.Modules.FileVersionProperty;

public record FileVersionPropertyPublic(
	string Key,
	string Value
)
{
	public static FileVersionPropertyPublic Create(FileVersionPropertyEntity property) {
		return new FileVersionPropertyPublic(
			property.Key,
			property.Value
		);
	}
}