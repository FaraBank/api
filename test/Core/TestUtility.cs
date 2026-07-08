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
}