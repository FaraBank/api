using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public record FileVersionProtectedPortable(
	long ID,
	Guid GlobalID,
	string Extension,
	string MimeType,
	long BytesCount,
	Guid FileGlobalID,
	IEnumerable<FilePropertyProtected> Properties
)
{
	public static FileVersionProtectedPortable Create(FileVersionEntity fileVersion) {
		return new FileVersionProtectedPortable(
			fileVersion.ID,
			fileVersion.GlobalID,
			fileVersion.Extension,
			fileVersion.MimeType,
			fileVersion.BytesCount,
			fileVersion.File.GlobalID,
			fileVersion.Properties.Select(FilePropertyProtected.Create)
		);
	}
}