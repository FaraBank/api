using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Modules.FileVersionProperty;

public record FileVersionPropertyProtected(
	string Key,
	string Value
)
{
	public static FileVersionPropertyProtected Create(FileVersionPropertyEntity property) {
		return new FileVersionPropertyProtected(
			property.Key,
			property.Value
		);
	}
}