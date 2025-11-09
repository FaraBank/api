using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using JetBrains.Annotations;

namespace No1.FaraBank.Api.Repos.Conventions;

/// <summary>
/// 
/// </summary>
[UsedImplicitly]
public class SnakeCaseForeignKeyConvention : IReferenceConvention
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="instance"></param>
    public void Apply(IManyToOneInstance instance)
    {
        instance.Column(instance.Property.Name.SnakeCase() + "_id");
    }
}