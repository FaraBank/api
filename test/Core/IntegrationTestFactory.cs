using Docker.DotNet.Models;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using DotNet.Testcontainers.Images;
using DotNet.Testcontainers.Networks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using No1.Commons.Extensions;
using No1.Commons.Utility;
using No1.FaraBank.Api;
using No1.FaraBank.Api.Config;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Testcontainers.PostgreSql;

namespace test.Core;

[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "_")]
public sealed class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private const bool ReuseContainers = false;

	private static readonly bool UseLocalDatabase = Environment.GetEnvironmentVariable("FB_TC_LOCAL_IMAGES")?.ParseAs<bool>() ?? true;

	private static readonly Func<ImageInspectResponse, bool> DatabasePullPolicy = UseLocalDatabase ? PullPolicy.Never : PullPolicy.Always;

	private static readonly INetwork TestContainerNetwork = new NetworkBuilder().WithReuse(ReuseContainers).Build();

	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder($"ghcr.io/farabank/pgxdb-go:{ReadDockerTag()}")
		.WithReuse(ReuseContainers)
		.WithDatabase("testdb")
		.WithUsername("postgres")
		.WithPassword("postgres")
		.WithNetwork(TestContainerNetwork)
		.WithNetworkAliases("pgdb")
		.WithCommand("-c", "log_statement=all", "-c", "log_destination=stderr", "-c", "logging_collector=off")
		.WithWaitStrategy(Wait.ForUnixContainer().UntilCommandIsCompleted("pg_isready -U postgres"))
		.WithImagePullPolicy(DatabasePullPolicy)
		.Build();

	[SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1118:Parameter should not span multiple lines", Justification = "<>")]
	private readonly IContainer kcContainer = new ContainerBuilder("ghcr.io/farabank/kcxkc:dev")
		.WithReuse(ReuseContainers)
		.WithNetwork(TestContainerNetwork)
		.WithPortBinding(8080, true)
		.WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(8080).ForPath("/health/ready")))
		.WithOutputConsumer(Consume.RedirectStdoutAndStderrToConsole())
		.WithImagePullPolicy(PullPolicy.Always)
		.Build();

	private readonly IContainer swContainer = new ContainerBuilder($"chrislusf/seaweedfs:{EnvUtility.GetEnvFileKey("SW_EG_VER")}")
		.WithReuse(ReuseContainers)
		.WithCommand("server", "-s3")
		.WithNetwork(TestContainerNetwork)
		.WithNetworkAliases("sw")
		.WithEnvironment(new Dictionary<string, string> {
			{ "AWS_ACCESS_KEY_ID", "FILE_S3_KEY" },
			{ "AWS_SECRET_ACCESS_KEY", "SECRET33" },
			{ "S3_BUCKET", "uploads" },
		})
		.WithPortBinding(8333, true) // S3 API
		.WithPortBinding(9333, true) // master
		.WithPortBinding(8080, true) // volume
		.WithWaitStrategy(Wait.ForUnixContainer().UntilInternalTcpPortIsAvailable(8333))
		.WithImagePullPolicy(PullPolicy.Always)
		.Build();

	[SuppressMessage("Globalization", "CA1303:Do not pass literals as localized parameters", Justification = "_")]
	async Task IAsyncLifetime.InitializeAsync() {
		await TestContainerNetwork.CreateAsync();
		Console.WriteLine("Network created");

		await dbContainer.StartAsync();
		Console.WriteLine("Database created");

		await kcContainer.StartAsync();
		Console.WriteLine("KeyCloak created");

		await swContainer.StartAsync();
		Console.WriteLine("Seewead created");
	}

	async Task IAsyncLifetime.DisposeAsync() {
		await dbContainer.StopAsync();
		await kcContainer.StopAsync();
		await swContainer.StopAsync();
	}

	[SuppressMessage("Design", "CA1055:URI-like return values should not be strings", Justification = "_")]
	public string KcUrl() {
		return $"http://localhost:{kcContainer.GetMappedPublicPort(8080)}";
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder) {
		ArgumentNullException.ThrowIfNull(builder);
		builder.UseEnvironment("test");

		Console.WriteLine($"PG is available at {dbContainer.GetConnectionString()}");

		builder.UseSetting($"{nameof(NHibernateExtendedConfig)}:{nameof(NHibernateExtendedConfig.ConnectionString)}", $"Server=localhost;Port={dbContainer.GetMappedPublicPort(5432)};Database=fb;uid=fb_dml_api;pwd=password");

		string kcUrl = KcUrl();
		builder.UseSetting($"{nameof(OAuth2Config)}:{nameof(OAuth2Config.PublicRealmUrl)}", $"{kcUrl}/realms/fb");
		builder.UseSetting($"{nameof(OAuth2Config)}:{nameof(OAuth2Config.PrivateRealmUrl)}", $"{kcUrl}/realms/fb");
		builder.UseSetting($"{nameof(OAuth2Config)}:{nameof(OAuth2Config.HealthUrl)}", $"{kcUrl}/health/ready");

		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.ServiceUrl)}", $"http://localhost:{swContainer.GetMappedPublicPort(8333)}");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.PublicUrl)}", $"http://localhost:{swContainer.GetMappedPublicPort(8333)}");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.AccessKey)}", "FILE_S3_KEY");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.SecretKey)}", "SECRET33");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.PrivateBucketName)}", "uploads");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.PublicBucketName)}", "public");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.DownloadUrlTimeout)}", "00:05:00");
	}

	[SuppressMessage("Critical Code Smell", "S2692:\"IndexOf\" checks should not be for positive numbers", Justification = "This is ok")]
	private static string ReadDockerTag() {
		if (IsMainBranch()) {
			return "main";
		}

		string tag = string.Empty;
		string path = Path.GetFullPath(".").Replace("\\", "/", StringComparison.InvariantCultureIgnoreCase).TrimEnd('/');
		string file = "docker.tag";
		var logs = new List<string>();
		do {
			var tagFile = path + "/" + file;
			if (File.Exists(tagFile)) {
				Console.WriteLine($"Tag file `{tagFile}` found.");
				var line = File.ReadAllLines(tagFile).FirstOrDefault();
				if (line.IsUseful() && line.StartsWith("TAG=", StringComparison.OrdinalIgnoreCase)) {
					tag = line["TAG=".Length..].Trim('"').Trim('\'');
					if (tag.IsUseful()) {
						return tag;
					} else {
						logs.Add($"Tag file `{tagFile}` contains invalid value: {line}");
					}
				}
			} else {
				logs.Add($"Tag file `{tagFile}` does not exist.");
			}

			path = path.LastIndexOf('/') > 0
				? path[..path.LastIndexOf('/')].TrimEnd('/')
				: throw new InvalidOperationException("value docker.tag file not found. logs:\n" + string.Join("\n", logs));
		} while (tag.IsUseless());

		throw new InvalidOperationException("value docker.tag file not found");
	}

	private static bool IsMainBranch() {
		string? githubRef = Environment.GetEnvironmentVariable("GITHUB_REF");
		if (githubRef.IsUseful()) {
			return string.Equals(githubRef, "refs/heads/main", StringComparison.Ordinal);
		}

		return string.Equals(GitCurrentBranch(), "main", StringComparison.Ordinal);
	}

	private static string GitCurrentBranch() {
		try {
			using var process = new Process();
			process.StartInfo = new ProcessStartInfo {
				FileName = "git",
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true,
			};
			process.StartInfo.ArgumentList.Add("branch");
			process.StartInfo.ArgumentList.Add("--show-current");
			process.Start();
			string branch = process.StandardOutput.ReadToEnd().Trim();
			process.WaitForExit();
			return process.ExitCode == 0 ? branch : string.Empty;
		} catch (System.ComponentModel.Win32Exception) {
			return string.Empty;
		}
	}
}