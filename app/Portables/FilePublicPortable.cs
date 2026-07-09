using No1.FaraBank.Api.Models;
using NodaTime;

namespace No1.FaraBank.Api.Portables;

public record FilePublicPortable(
	Guid GlobalID,
	Guid VersionGlobalID,
	string PatternKey,
	Guid EntityGlobalID,
	string FileName,
	string Title,
	string Description,
	Guid UploaderID,
	long DownloadsCount,
	Instant? LastDownloaded
)
{
	public static FilePublicPortable Create(FileEntity file) {
		return new FilePublicPortable(
			file.GlobalID,
			file.VersionGlobalID,
			file.Pattern.Key,
			file.EntityGlobalID,
			file.FileName,
			file.Title,
			file.Description,
			file.UploaderID,
			file.DownloadsCount,
			file.LastDownloaded
		);
	}
}