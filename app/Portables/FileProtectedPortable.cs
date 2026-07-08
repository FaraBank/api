using No1.FaraBank.Api.Models;
using NodaTime;

namespace No1.FaraBank.Api.Portables;

public record FileProtectedPortable(
	long ID,
	Guid GlobalID,
	Guid TheFileVersionGlobalID,
	string PatternKey,
	Guid EntityGlobalID,
	string FileName,
	string Title,
	string Description,
	Guid? OwnerGlobalID,
	Guid UploaderID,
	long DownloadsCount,
	Instant? LastDownloaded,
	IEnumerable<FileVersionProtectedPortable> Versions
)
{
	public static FileProtectedPortable Create(FileEntity file) {
		return new FileProtectedPortable(
			file.ID,
			file.GlobalID,
			file.TheFileVersionGlobalID,
			file.Pattern.Key,
			file.EntityGlobalID,
			file.FileName,
			file.Title,
			file.Description,
			file.OwnerGlobalID,
			file.UploaderID,
			file.DownloadsCount,
			file.LastDownloaded,
			file.Versions.Select(FileVersionProtectedPortable.Create)
		);
	}
}