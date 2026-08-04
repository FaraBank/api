using No1.FaraBank.Api.Enums;
using No1.FaraBank.Api.Models;

namespace test.Tests.Protecteds.FilePattern;

internal static class FilePatternTestUtility
{
	internal static async Task<FilePatternEntity> EnsureFilePatternAsync(NHibernate.ISession session) {
		var entity = new FilePatternEntity() { EntityType = typeof(BankEnterpriseEntity), PropertyName = nameof(BankEnterpriseEntity.Logo), Extensions = "jpg", Key = "BankEnterpriseEntity.Logo", MaxLength = 10_000_000, DownloadMode = UploadedFileDownloadMode.Proxy };
		await session.SaveAsync(entity);
		await session.FlushAsync();
		return entity;
	}
}