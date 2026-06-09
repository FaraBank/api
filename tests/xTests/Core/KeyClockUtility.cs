using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace xTests.Core;

internal static class KeyClockUtility
{
	internal static async Task<string> Token(HttpClient httpClient, string kcUrl, string realm, string clientId, string clientSecret, string user, string pass) {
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