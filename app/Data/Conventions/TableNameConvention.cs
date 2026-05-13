using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Repos.Conventions;

namespace No1.FaraBank.Api.Data.Conventions;

public partial class TableNameConvention : IClassConvention
{
	public void Apply(IClassInstance instance)
	{
		string entityName = instance.EntityType.Name[..^"Entity".Length];
		string entityPlural = entityName;
		string tableName = entityPlural.SnakeCase();
		instance.Table(tableName);
	}
}