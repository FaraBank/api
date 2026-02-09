using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using JetBrains.Annotations;

namespace No1.FaraBank.Api.Repos.Conventions;

[UsedImplicitly]
public class SnakeCaseForeignKeyConvention : IReferenceConvention
{
    public void Apply(IManyToOneInstance instance)
    {
        instance.Column(instance.Property.Name.SnakeCase() + "_id");
    }
}