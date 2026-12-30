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
using AuthConfig = No1.FaraBank.Api.Config.AuthConfig;

namespace test.Core;

[SuppressMessage("Usage", "CA2213:Disposable fields should be disposed", Justification = "_")]
public sealed class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
	private const bool ReuseContainers = false;

	private const string FallbackTag = "main";

	private static readonly bool UseLocalDatabase = Environment.GetEnvironmentVariable("FAB_TC_LOCAL_IMAGES")?.ParseAs<bool>() ?? true;

	private static readonly Func<ImageInspectResponse, bool> DatabasePullPolicy = UseLocalDatabase ? PullPolicy.Never : PullPolicy.Always;

	private static readonly INetwork TestContainerNetwork = new NetworkBuilder().WithReuse(ReuseContainers).Build();

	private static readonly string FabTag = ReadDockerTag();

	private readonly PostgreSqlContainer dbContainer = new PostgreSqlBuilder(ResolveImage("ghcr.io/farabank/pgxdb-go", allowLocal: UseLocalDatabase, allowRemote: !UseLocalDatabase))
		.WithReuse(ReuseContainers)
		.WithDatabase("testdb")
		.WithUsername("postgres")
		.WithPassword("postgres")
		.WithNetwork(TestContainerNetwork)
		.WithNetworkAliases("pgdb")
		.WithCommand("-c", "log_statement=all", "-c", "log_destination=stderr", "-c", "logging_collector=off")

		// Secret files read by the image's /docker-entrypoint-initdb.d/01-init.sh
		.WithResourceMapping("password"u8.ToArray(), "/run/secrets/pg_fab_owner_password")
		.WithResourceMapping("password"u8.ToArray(), "/run/secrets/pg_fab_ddl_fw_password")
		.WithResourceMapping("password"u8.ToArray(), "/run/secrets/pg_fab_dml_api_password")
		.WithResourceMapping("password"u8.ToArray(), "/run/secrets/pg_kc_owner_password")
		.WithWaitStrategy(Wait.ForUnixContainer().UntilCommandIsCompleted("pg_isready -U postgres"))
		.WithImagePullPolicy(DatabasePullPolicy)
		.Build();

	[SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1118:Parameter should not span multiple lines", Justification = "<>")]
	private readonly IContainer kcContainer = new ContainerBuilder(ResolveImage("ghcr.io/farabank/kcxkc-go", allowLocal: true, allowRemote: true))
		.WithReuse(ReuseContainers)
		.WithNetwork(TestContainerNetwork)
		.WithResourceMapping("password"u8.ToArray(), "/run/secrets/pg_kc_owner_password")
		.WithResourceMapping("password"u8.ToArray(), "/run/secrets/kc_admin_password")
		.WithPortBinding(8080, true)
		.WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(r => r.ForPort(8080).ForPath("/health/ready")))
		.WithOutputConsumer(Consume.RedirectStdoutAndStderrToConsole())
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

		// App startup queries mapped tables, so the schema must exist before the host is built.
		TestUtility.CreateSchema(DbConnectionString());
		Console.WriteLine("Schema created");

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

	// Same KeyCloak under another host name, so its tokens have another issuer.
	[SuppressMessage("Design", "CA1055:URI-like return values should not be strings", Justification = "_")]
	public string PrivateKcUrl() {
		return $"http://127.0.0.1:{kcContainer.GetMappedPublicPort(8080)}";
	}

	protected override void ConfigureWebHost(IWebHostBuilder builder) {
		ArgumentNullException.ThrowIfNull(builder);
		builder.UseEnvironment("test");

		Console.WriteLine($"PG is available at {dbContainer.GetConnectionString()}");

		builder.UseSetting($"{nameof(NHibernateExtendedConfig)}:{nameof(NHibernateExtendedConfig.ConnectionString)}", DbConnectionString());

		string kcUrl = KcUrl();
		builder.UseSetting($"{nameof(AuthConfig)}:{nameof(AuthConfig.PublicRealmUrl)}", $"{kcUrl}/realms/fab");
		builder.UseSetting($"{nameof(AuthConfig)}:{nameof(AuthConfig.PrivateRealmUrl)}", $"{PrivateKcUrl()}/realms/fab");
		builder.UseSetting($"{nameof(AuthConfig)}:{nameof(AuthConfig.HealthUrl)}", $"{kcUrl}/health/ready");

		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.ServiceUrl)}", $"http://localhost:{swContainer.GetMappedPublicPort(8333)}");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.PublicUrl)}", $"http://localhost:{swContainer.GetMappedPublicPort(8333)}");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.AccessKey)}", "FILE_S3_KEY");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.SecretKey)}", "SECRET33");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.PrivateBucketName)}", "uploads");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.PublicBucketName)}", "public");
		builder.UseSetting($"{nameof(StorageConfig)}:{nameof(StorageConfig.DownloadUrlTimeout)}", "00:05:00");
	}

	private static string ReadDockerTag() {
		// CI: GITHUB_HEAD_REF is set for pull requests, GITHUB_REF_NAME for pushes; locally fall back to git.
		string? branch = Environment.GetEnvironmentVariable("GITHUB_HEAD_REF");
		if (branch.IsUseless()) {
			branch = Environment.GetEnvironmentVariable("GITHUB_REF_NAME");
		}

		if (branch.IsUseless()) {
			branch = GitCurrentBranch();
		}

		if (branch.IsUseless()) {
			throw new InvalidOperationException("Unable to detect current git branch for docker tag.");
		}

		// Docker tags allow only [A-Za-z0-9_.-]; replace anything else (e.g. '/' in feature/x).
		string tag = new([.. branch!.Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '.' or '-' ? c : '-')]);
		Console.WriteLine($"Using docker tag `{tag}` from branch `{branch}`.");
		return tag;
	}

	private static string GitCurrentBranch() {
		return TryRun("git", out string branch, "branch", "--show-current") ? branch : string.Empty;
	}

	/// <summary>
	/// Resolves the image for the current branch, or the `main` one when the branch has no image.
	/// </summary>
	private static string ResolveImage(string repository, bool allowLocal, bool allowRemote) {
		string image = $"{repository}:{FabTag}";
		if (FabTag == FallbackTag
			|| (allowLocal && TryRun("docker", out _, "image", "inspect", image))
			|| (allowRemote && TryRun("docker", out _, "manifest", "inspect", image))) {
			return image;
		}

		string fallback = $"{repository}:{FallbackTag}";
		Console.WriteLine($"Image `{image}` is not available, falling back to `{fallback}`.");
		return fallback;
	}

	private static bool TryRun(string fileName, out string output, params string[] arguments) {
		output = string.Empty;
		try {
			using var process = new Process();
			process.StartInfo = new ProcessStartInfo(fileName, arguments) {
				RedirectStandardOutput = true,
				UseShellExecute = false,
				CreateNoWindow = true,
			};
			process.Start();
			output = process.StandardOutput.ReadToEnd().Trim();
			process.WaitForExit();
			return process.ExitCode == 0;
		} catch (System.ComponentModel.Win32Exception) {
			return false;
		}
	}

	private string DbConnectionString() {
		return $"Server=localhost;Port={dbContainer.GetMappedPublicPort(5432)};Database=fab;uid=fab_dml_api;pwd=password";
	}
}