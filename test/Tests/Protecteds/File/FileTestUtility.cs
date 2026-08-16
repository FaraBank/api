using NHibernate;
using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using test.Tests.Protecteds.FilePattern;

namespace test.Tests.Protecteds.File;

internal static class FileTestUtility
{
	public static async Task<FileEntity> EnsureFileAsync(ISession session) {
		FilePatternEntity filePattern = await FilePatternTestUtility.EnsureFilePatternAsync(session);
		BankEnterpriseEntity bankEnterprise = await EnsureBankEnterprise(session);

		FileEntity file = new() { EntityGlobalID = bankEnterprise.GlobalID, Pattern = filePattern, };
		FileVersionEntity version = new() { File = file, Extension = "jpg", };
		file.VersionGlobalID = version.GlobalID;

		await session.SaveAsync(file);
		await session.SaveAsync(version);

		return file;
	}

	public static async Task<BankEnterpriseEntity> EnsureBankEnterprise(ISession session) {
		if (await session.Query<BankEnterpriseEntity>().SingleOrDefaultAsync() is BankEnterpriseEntity entity) {
			return entity;
		}

		BankEnterpriseEntity e = new();
		await session.SaveOrUpdateAsync(e);
		return e;
	}
}