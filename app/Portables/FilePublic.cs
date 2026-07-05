using No1.FaraBank.Api.Models;
using NodaTime;

namespace No1.FaraBank.Api.Portables;

public record FilePublic(
	string PatternKey,
	Guid EntityGlobalID,
	string FileName,
	string Title,
	string Description,
	Guid UploaderID,
	long DownloadsCount,
	Instant? LastDownloaded,
	IEnumerable<FilePropertyPublic> Properties
)
{
	public static FilePublic Create(FileEntity file) {
		return new FilePublic(
			file.Pattern.Key,
			file.EntityGlobalID,
			file.FileName,
			file.Title,
			file.Description,
			file.UploaderID,
			file.DownloadsCount,
			file.LastDownloaded,
			file.Properties.Select(FilePropertyPublic.Create)
		);
	}
}