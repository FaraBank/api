using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using Humanizer;
using No1.FaraBank.Api.Repos.Conventions;

namespace No1.FaraBank.Api.Data.Conventions;

public class TableNameConvention : IClassConvention
{
	public static string TableName(Type entityType) {
		string entityName = entityType.Name[..^"Entity".Length];
		string entityPlural = entityName.Pluralize();
		return entityPlural.SnakeCase();
	}

	public void Apply(IClassInstance instance) {
		instance.Table(TableName(instance.EntityType));
	}
}