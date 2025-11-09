using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using JetBrains.Annotations;

namespace No1.FaraBank.Api.Repos.Conventions;

/// <summary>
/// 
/// </summary>
[UsedImplicitly]
public class SnakeCaseIdConvention : IIdConvention
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="instance"></param>
    public void Apply(IIdentityInstance instance)
    {
        instance.Column("id"); // or instance.Property.Name.Underscore()
    }
}