using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public record FilePropertyPublic(
	string Key,
	string Value
)
{
	public static FilePropertyPublic Create(FileVersionPropertyEntity property) {
		return new FilePropertyPublic(
			property.Key,
			property.Value
		);
	}
}