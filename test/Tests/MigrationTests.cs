using No1.FaraBank.Api.Migrations;

namespace test.Tests;

public class MigrationTests
{
	// Values written by Flyway itself. A mismatch would stop the API on databases that Flyway migrated.
	[Theory]
	[InlineData(1, "00001", "20260702 2048 create sequence", -293232618)]
	[InlineData(2, "00002", "20260702 2048 init schema", 1347844908)]
	[InlineData(3, "00003", "20260702 2106 insert clients", -1093787668)]
	public void WhenMigrationIsLoadedThenItMatchesFlywayHistory(long version, string versionText, string description, int checksum) {
		Migration migration = Assert.Single(Migration.LoadAll(), m => m.Version == version);

		Assert.Equal(versionText, migration.VersionText);
		Assert.Equal(description, migration.Description);
		Assert.Equal(checksum, migration.Checksum);
	}

	[Fact]
	public void WhenLineEndingsDifferThenChecksumIsSame() {
		Assert.Equal(Migration.FlywayChecksum("select 1;\nselect 2;\n"), Migration.FlywayChecksum("\uFEFFselect 1;\r\nselect 2;"));
	}

	[Theory]
	[InlineData("R__view.sql")]
	[InlineData("V1_no_separator.sql")]
	public void WhenScriptNameIsUnsupportedThenThrows(string script) {
		Assert.Throws<InvalidOperationException>(() => Migration.Create(script, "select 1;"));
	}
}