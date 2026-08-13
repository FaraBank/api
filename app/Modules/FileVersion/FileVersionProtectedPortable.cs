using No1.FaraBank.Api.Modules.FileVersionProperty;

namespace No1.FaraBank.Api.Modules.FileVersion;

public record FileVersionProtectedPortable(
	long ID,
	Guid GlobalID,
	string Extension,
	string MimeType,
	long BytesCount,
	Guid FileGlobalID,
	IEnumerable<FileVersionPropertyProtected> Properties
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
			fileVersion.Properties.Select(FileVersionPropertyProtected.Create)
		);
	}
}