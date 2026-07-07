namespace test.Core;

internal static class TestUtility
{
	public static HttpRequestMessage WithTestName(this HttpRequestMessage request, [System.Runtime.CompilerServices.CallerMemberName] string testName = "") {
		request.Headers.Add("X-TEST", testName);
		return request;
	}
}