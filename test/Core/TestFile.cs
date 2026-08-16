using Microsoft.AspNetCore.Http;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace test.Core;

[SuppressMessage("Performance", "CA1819:Properties should not return arrays", Justification = "_")]
public record TestFile(byte[] Content, string FileName, string MimeType) : IFormFile
{
	public static readonly TestFile SampleTextFile = new("Hello", "Sample.txt", "text/plain");

	public static readonly TestFile SampleEmptyFile = new(string.Empty, "Sample.txt", "text/plain");

	public static readonly TestFile SampleExtlessFile = new("Something", "Sample", "text/plain");

	public static readonly Lazy<TestFile> SamplePNGFile = new(() => new TestFile(
		new StreamReader(typeof(TestFile).Assembly.GetManifestResourceStream("test.Res.farabank_logo.png")!).ReadToEnd(),
		"farabank_logo.png",
		"image/png"
	));

	public static readonly Lazy<TestFile> SampleSVGFile = new(() => new TestFile(
		new StreamReader(typeof(TestFile).Assembly.GetManifestResourceStream("test.Res.farabank_logo.svg")!).ReadToEnd(),
		"farabank_logo.svg",
		"image/svg"
	));

	public TestFile(string content, string fileName, string mimeType) : this(Encoding.UTF8.GetBytes(content), fileName, mimeType) {
	}

	string IFormFile.ContentType => throw new NotImplementedException();

	string IFormFile.ContentDisposition => throw new NotImplementedException();

	IHeaderDictionary IFormFile.Headers => throw new NotImplementedException();

	long IFormFile.Length => throw new NotImplementedException();

	string IFormFile.Name => throw new NotImplementedException();

	string IFormFile.FileName => throw new NotImplementedException();

	void IFormFile.CopyTo(Stream target) {
		throw new NotImplementedException();
	}

	Task IFormFile.CopyToAsync(Stream target, CancellationToken cancellationToken) {
		throw new NotImplementedException();
	}

	Stream IFormFile.OpenReadStream() {
		throw new NotImplementedException();
	}
}