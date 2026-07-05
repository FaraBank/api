using No1.FaraBank.Api.Models;
using NodaTime;

namespace No1.FaraBank.Api.Portables;

public record FileProtected(
	string PatternKey,
	Guid EntityGlobalID,
	string FileName,
	string Title,
	string Description,
	Guid? OwnerGlobalID,
	Guid UploaderID,
	long DownloadsCount,
	Instant? LastDownloaded,
	IEnumerable<FilePropertyProtected> Properties
)
{
	public static FileProtected Create(FileEntity file) {
		return new FileProtected(
			file.Pattern.Key,
			file.EntityGlobalID,
			file.FileName,
			file.Title,
			file.Description,
			file.OwnerGlobalID,
			file.UploaderID,
			file.DownloadsCount,
			file.LastDownloaded,
			file.Properties.Select(FilePropertyProtected.Create)
		);
	}
}