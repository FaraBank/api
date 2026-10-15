using NHibernate;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.BankEnterprise;
using No1.FaraBank.Api.Modules.Client;
using No1.FaraBank.Api.Modules.ClientPlatform;
using No1.FaraBank.Api.Modules.ClientVersion;
using No1.FaraBank.Api.Modules.EndpointsVersionClient;
using No1.FaraBank.Api.Modules.File;
using No1.FaraBank.Api.Modules.FilePattern;
using No1.FaraBank.Api.Modules.FileVersion;
using No1.FaraBank.Api.Modules.Platform;
using No1.FaraBank.Api.Modules.Transaction;
using System.Runtime.CompilerServices;

namespace test.Core;

internal static class TestUtility
{
	public static HttpRequestMessage WithTestName(this HttpRequestMessage request, [CallerMemberName] string testName = "") {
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

	public static async Task ResetAsync(ISession session) {
		session.Clear();
		await ClearAsync(session);

		ClientEntity swaggerClient = new() { Name = "Swagger", };
		await session.SaveAsync(swaggerClient);
		ClientVersionEntity swaggerVersion = new() { Client = swaggerClient, VersionNumber = 1, };
		await session.SaveAsync(swaggerVersion);
		EndpointsVersionClientEntity swaggerEndpoint = new() { ClientVersion = swaggerVersion, Version = 1, };
		await session.SaveAsync(swaggerEndpoint);
		await session.FlushAsync();
	}

	private static async Task ClearAsync(ISession session) {
		await session.DeleteAsync($"from {nameof(TransactionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(BankAccountEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(BankEnterpriseEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientPlatformEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(EndpointsVersionClientEntity)}");
		await session.FlushAsync();
		await session.CreateQuery($"update {nameof(ClientEntity)} set {nameof(ClientEntity.LatestVersion)} = null").ExecuteUpdateAsync();
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientVersionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(ClientEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(PlatformEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(FileVersionEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(FileEntity)}");
		await session.FlushAsync();
		await session.DeleteAsync($"from {nameof(FilePatternEntity)}");
		await session.FlushAsync();
	}
}