using No1.FaraBank.Api.Models;
using NodaTime;

namespace No1.FaraBank.Api.Portables.Protected;

public record FileProtected(
	Type EntityType,
	long EntityID,
	string EntityProperty,
	string FileName,
	string Title,
	string Description,
	string Extension,
	long BytesCount,
	string MimeType,
	string PhysicalPath,
	string VirtualPath,
	Guid? OwnerID,
	Guid UploaderID,
	string? AuthorizationExpression,
	long DownloadsCount,
	Instant LastDownloaded,
	IEnumerable<FilePropertyProtected> Properties
)
{
	public static FileProtected Create(FileEntity file) {
		return new FileProtected(
			file.EntityType,
			file.EntityID,
			file.EntityProperty,
			file.FileName,
			file.Title,
			file.Description,
			file.Extension,
			file.BytesCount,
			file.MimeType,
			file.PhysicalPath,
			file.VirtualPath,
			file.OwnerID,
			file.UploaderID,
			file.AuthorizationExpression,
			file.DownloadsCount,
			file.LastDownloaded,
			file.Properties.Select(FilePropertyProtected.Create)
		);
	}
}