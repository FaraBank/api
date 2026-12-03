using NodaTime;

namespace No1.FaraBank.Api.Modules.File;

public record FileProtectedPortable(
	long ID,
	Guid GlobalID,
	Guid VersionGlobalID,
	string PatternKey,
	string? CustomUrl,
	Guid EntityGlobalID,
	string FileName,
	string Title,
	string Description,
	Guid? OwnerGlobalID,
	Guid UploaderID,
	long DownloadsCount,
	Instant? LastDownloaded
)
{
	public static FileProtectedPortable Create(FileEntity file) {
		return new FileProtectedPortable(
			file.ID,
			file.GlobalID,
			file.VersionGlobalID,
			file.Pattern.Key,
			file.CustomUrl,
			file.EntityGlobalID,
			file.FileName,
			file.Title,
			file.Description,
			file.OwnerGlobalID,
			file.UploaderID,
			file.DownloadsCount,
			file.LastDownloaded
		);
	}
}