using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public record FilePropertyProtected(
	string Key,
	string Value
)
{
	public static FilePropertyProtected Create(FileVersionPropertyEntity property) {
		return new FilePropertyProtected(
			property.Key,
			property.Value
		);
	}
}