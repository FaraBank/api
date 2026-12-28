using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using JetBrains.Annotations;
using No1.FaraBank.Api.Repos.Conventions;

namespace No1.FaraBank.Api.Data.Conventions;

[UsedImplicitly]
public class SnakeCaseForeignKeyConvention : IReferenceConvention
{
	public void Apply(IManyToOneInstance instance) {
		string column = instance.Property.Name.SnakeCase() + "_id";
		instance.Column(column);
		instance.ForeignKey($"fk__{TableNameConvention.TableName(instance.EntityType)}__{column}");
	}
}