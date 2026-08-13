using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.ClientVersion;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;

namespace test.Core;

internal static class TestUtility
{
	public static HttpRequestMessage WithTestName(this HttpRequestMessage request, [System.Runtime.CompilerServices.CallerMemberName] string testName = "") {
		request.Headers.Add("X-TEST", testName);
		return request;
	}

	public static void VerifyTextsAreEqual(string expected, string actual) {
		Assert.True(expected == actual, $"↓expected↓\n{expected}\n{actual}\n↑actual↑");
	}

	public static T Out<T>(T val, out T var)
	where T : notnull {
		var = val;
		return val;
	}

	public static T Out<T>(out T var, T val)
	where T : notnull {
		var = val;
		return val;
	}

	public static async Task ResetAsync(NHibernate.ISession session) {
		session.Clear();
		await ClearAsync(session);

		var swaggerClient = new ClientEntity() { Name = "Swagger" };
		await session.SaveAsync(swaggerClient);
		var swaggerVersion = new ClientVersionEntity() { Client = swaggerClient, VersionNumber = 1, };
		await session.SaveAsync(swaggerVersion);
		var swaggerEndpoint = new EndpointsVersionClientEntity() { ClientVersion = swaggerVersion, Version = 1, };
		await session.SaveAsync(swaggerEndpoint);
		await session.FlushAsync();
	}

	private static async Task ClearAsync(NHibernate.ISession session) {
		await session.DeleteAsync("from TransactionEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from BankEnterpriseEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from ClientPlatformEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from EndpointsVersionClientEntity");
		await session.FlushAsync();
		await session.CreateQuery("update ClientEntity set LatestVersion = null").ExecuteUpdateAsync();
		await session.FlushAsync();
		await session.DeleteAsync("from ClientVersionEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from ClientEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from PlatformEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from FileVersionEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from FileEntity");
		await session.FlushAsync();
		await session.DeleteAsync("from FilePatternEntity");
		await session.FlushAsync();
	}
}