using NHibernate.Cfg;
using No1.FaraBank.Api.Repos.Conventions;

namespace No1.FaraBank.Api.Data.Conventions;

// Conventions cover only the properties of entities. This also covers the version column and everything that Envers generates.
public class SnakeCaseNamingStrategy : INamingStrategy
{
	private static readonly Dictionary<string, string> EnversNames = new() {
		{ "REVINFO", "rev_info" },
		{ "REVTYPE", "rev_type" },
		{ "REVTSTMP", "rev_timestamp" },
	};

	public string ClassToTableName(string className) => Convert(DefaultNamingStrategy.Instance.ClassToTableName(className));

	public string PropertyToColumnName(string propertyName) => Convert(DefaultNamingStrategy.Instance.PropertyToColumnName(propertyName));

	public string TableName(string tableName) => Convert(tableName);

	public string ColumnName(string columnName) => Convert(columnName);

	public string PropertyToTableName(string className, string propertyName) => Convert(DefaultNamingStrategy.Instance.PropertyToTableName(className, propertyName));

	public string LogicalColumnName(string columnName, string propertyName) => Convert(DefaultNamingStrategy.Instance.LogicalColumnName(columnName, propertyName));

	private static string Convert(string name) => EnversNames.GetValueOrDefault(name) ?? name.SnakeCase();
}