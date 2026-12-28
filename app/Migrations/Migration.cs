using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

namespace No1.FaraBank.Api.Migrations;

/// <summary>
///     A versioned Flyway script (<c>V00001__description.sql</c>) embedded in this assembly.
/// </summary>
internal sealed partial record Migration(long Version, string VersionText, string Description, string Script, string Sql, int Checksum)
{
	private const string ResourcePrefix = "Migrations/";

	internal static IReadOnlyList<Migration> LoadAll() {
		Assembly assembly = typeof(Migration).Assembly;
		Migration[] migrations = [
			.. assembly.GetManifestResourceNames()
				.Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
				.Select(name => {
					using StreamReader reader = new(assembly.GetManifestResourceStream(name)!, Encoding.UTF8);
					return Create(name[ResourcePrefix.Length..], reader.ReadToEnd());
				})
				.OrderBy(migration => migration.Version),
		];

		IGrouping<long, Migration>? duplicate = migrations.GroupBy(migration => migration.Version).FirstOrDefault(group => group.Count() > 1);
		return duplicate is null
			? migrations
			: throw new InvalidOperationException($"More than one migration has version {duplicate.Key}: {string.Join(", ", duplicate.Select(migration => migration.Script))}");
	}

	internal static Migration Create(string script, string sql) {
		Match match = ScriptName().Match(script);
		if (!match.Success) {
			throw new InvalidOperationException($"Migration `{script}` is not named like `V00001__description.sql`.");
		}

		string version = match.Groups["version"].Value;
		string description = match.Groups["description"].Value.Replace('_', ' ');
		return new Migration(long.Parse(version, CultureInfo.InvariantCulture), version, description, script, sql, FlywayChecksum(sql));
	}

	// Same value as Flyway: CRC32 of the UTF-8 lines, without line endings and byte order mark.
	internal static int FlywayChecksum(string sql) {
		uint crc = uint.MaxValue;
		using StringReader reader = new(sql.TrimStart('\uFEFF'));
		while (reader.ReadLine() is { } line) {
			foreach (byte value in Encoding.UTF8.GetBytes(line)) {
				crc ^= value;
				for (int bit = 0; bit < 8; bit++) {
					crc = (crc & 1) == 0 ? crc >> 1 : (crc >> 1) ^ 0xEDB88320;
				}
			}
		}

		return unchecked((int)~crc);
	}

	[GeneratedRegex(@"^V(?<version>[0-9]+)__(?<description>.+)\.sql$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, 1000)]
	private static partial Regex ScriptName();
}