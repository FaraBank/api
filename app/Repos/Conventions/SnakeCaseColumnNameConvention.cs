using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using System.Text.RegularExpressions;
using JetBrains.Annotations; // Install-Package Humanizer.Core


namespace No1.FaraBank.Api.Repos.Conventions;

using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

/// <summary>
/// 
/// </summary>
[UsedImplicitly]
public class SnakeCaseColumnNameConvention : IPropertyConvention
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="instance"></param>
    public void Apply(IPropertyInstance instance)
    {
        instance.Column(instance.Property.Name.SnakeCase());
    }
}