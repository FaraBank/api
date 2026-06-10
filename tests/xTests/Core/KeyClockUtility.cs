using System.Net.Http.Json;

namespace xTests.Core;

internal static class KeyClockUtility
{
	private static readonly HttpClient httpClient = new();

	internal static async Task<string> Token(IntegrationTestFactory factory, string user, string pass) {
		return await Token(factory.KcUrl(), "fb", "SwaggerUI", "UBZJJQiHzv8L5dk1X5mEAK8nFoFrWD41", user, pass);
	}

	internal static async Task<string> Token(string kcUrl, string realm, string clientId, string clientSecret, string user, string pass) {
		var response = await httpClient.PostAsync(
				$"{kcUrl}/realms/{realm}/protocol/openid-connect/token",
				new FormUrlEncodedContent(new Dictionary<string, string> {
					["grant_type"] = "password",
					["client_id"] = clientId,
					["client_secret"] = clientSecret,
					["username"] = user,
					["password"] = pass
				}));

		response.EnsureSuccessStatusCode();

		var json = await response.Content.ReadFromJsonAsync<TokenResponse>();

		return json!.AccessToken;
	}

	private sealed record TokenResponse(string access_token)
	{
		public string AccessToken => access_token;
	}
}