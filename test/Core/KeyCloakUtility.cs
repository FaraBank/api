using System.Net.Http.Json;

namespace test.Core;

internal static partial class KeyCloakUtility
{
	private static readonly HttpClient HttpClient = new();

	internal static async Task<string> Token(IntegrationTestFactory factory, string user, string pass) {
		return await Token(factory.KcUrl(), "fb", "SwaggerUI", string.Empty, user, pass);
	}

	internal static async Task<string> Token(string kcUrl, string realm, string clientId, string clientSecret, string user, string pass) {
		using var content = new FormUrlEncodedContent(new Dictionary<string, string> {
			["grant_type"] = "password",
			["client_id"] = clientId,
			["client_secret"] = string.Empty,
			["username"] = user,
			["password"] = pass,
		});

		var response = await HttpClient.PostAsync(
			new Uri($"{kcUrl.TrimEnd('/')}/realms/{realm}/protocol/openid-connect/token"),
			content
		);

		response.EnsureSuccessStatusCode();

		var json = await response.Content.ReadFromJsonAsync<TokenResponse>();

		return json!.AccessToken;
	}
}