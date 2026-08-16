using NHibernate;
using NHibernate.Linq;
using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.FilePattern;

namespace test.Tests.Protecteds.FilePattern;

internal static class FilePatternTestUtility
{
	private const string Extensions = "jpg|jpeg|png|gif|webp|svg|bmp|tiff|tif|ico|avif|heic|svg";

	public static async Task<FilePatternEntity> EnsureFilePatternAsync(ISession session, Type? entityType = null, string? propertyName = null, long maxSize = 100 * 1024) {
		entityType ??= typeof(BankEnterpriseEntity);
		propertyName ??= nameof(BankEnterpriseEntity.Logo);
		string key = $"{entityType.Name}.{propertyName}";

		if (await session.Query<FilePatternEntity>().Where(x => x.Key == key).SingleOrDefaultAsync() is FilePatternEntity filePattern) {
			if (filePattern.MaxLength != maxSize) {
				filePattern.MaxLength = maxSize;
				await session.UpdateAsync(filePattern);
			}

			return filePattern;
		}

		await session.SaveOrUpdateAsync(Out(new FilePatternEntity { MaxLength = maxSize, AuthorizationExpression = string.Empty, EntityType = entityType.Name, Extensions = Extensions, Key = key, PropertyName = propertyName, DownloadMode = UploadedFileDownloadMode.DirectLink, }, out FilePatternEntity fp));
		return fp;
	}
}