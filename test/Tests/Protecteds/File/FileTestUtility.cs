using NHibernate.Linq;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FileVersion;
using test.Tests.Protecteds.FilePattern;

namespace test.Tests.Protecteds.File;

internal static class FileTestUtility
{
	public static async Task<FileEntity> EnsureFileAsync(NHibernate.ISession session) {
		var filePattern = await FilePatternTestUtility.EnsureFilePatternAsync(session);
		var bankEnterprise = await EnsureBankEnterprise(session);

		var file = new FileEntity() { EntityGlobalID = bankEnterprise.GlobalID, Pattern = filePattern };
		var version = new FileVersionEntity() { File = file, Extension = "jpg" };
		file.VersionGlobalID = version.GlobalID;

		await session.SaveAsync(file);
		await session.SaveAsync(version);

		return file;
	}

	public static async Task<BankEnterpriseEntity> EnsureBankEnterprise(NHibernate.ISession session) {
		if ((await session.Query<BankEnterpriseEntity>().SingleOrDefaultAsync()) is BankEnterpriseEntity entity) {
			return entity;
		}

		var e = new BankEnterpriseEntity();
		await session.SaveOrUpdateAsync(e);
		return e;
	}
}