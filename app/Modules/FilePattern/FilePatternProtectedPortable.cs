using No1.FaraBank.Api.Enums;

namespace No1.FaraBank.Api.Modules.FilePattern;

public record FilePatternProtectedPortable(Guid GlobalID, UploadedFileDownloadMode DownloadMode, string Key, string EntityType, string PropertyName, string Extensions, long MaxLength, string AuthorizationExpression)
{
	public static FilePatternProtectedPortable Create(FilePatternEntity entity) {
		return new FilePatternProtectedPortable(entity.GlobalID, entity.DownloadMode, entity.Key, entity.EntityType, entity.PropertyName, entity.Extensions, entity.MaxLength, entity.AuthorizationExpression);
	}
}