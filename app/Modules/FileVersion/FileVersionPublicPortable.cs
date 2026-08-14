using No1.FaraBank.Api.Modules.FileVersionProperty;

namespace No1.FaraBank.Api.Modules.FileVersion;

public record FileVersionPublicPortable(
	Guid GlobalID,
	string Extension,
	string MimeType,
	long BytesCount,
	Guid FileGlobalID
)
{
	public static FileVersionPublicPortable Create(FileVersionEntity fileVersion) {
		return new FileVersionPublicPortable(
			fileVersion.GlobalID,
			fileVersion.Extension,
			fileVersion.MimeType,
			fileVersion.BytesCount,
			fileVersion.File.GlobalID
		);
	}
}