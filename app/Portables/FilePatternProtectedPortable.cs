using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Models;

namespace No1.FaraBank.Api.Portables;

public record FilePatternProtectedPortable(Guid GlobalID, UploadedFileDownloadMode DownloadMode, string Key, string EntityType, string PropertName, string Extensions)
{
	public static FilePatternProtectedPortable Create(FilePatternEntity entity) => new(entity.GlobalID, entity.DownloadMode, entity.Key, entity.EntityType.Name, entity.PropertyName, entity.Extensions);
}