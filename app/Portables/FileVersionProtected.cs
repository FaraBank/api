using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public record FileVersionProtected(
	long ID,
	Guid GlobalID,
	string Extension,
	string MimeType,
	long BytesCount,
	Guid FileGlobalID,
	IEnumerable<FilePropertyProtected> Properties
)
{
	public static FileVersionProtected Create(FileVersionEntity fileVersion) {
		return new FileVersionProtected(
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