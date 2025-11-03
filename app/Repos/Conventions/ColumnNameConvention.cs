using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using System.Text.RegularExpressions; // Install-Package Humanizer.Core


namespace No1.FaraBank.Api.Repos.Conventions;

using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;

/// <summary>
/// 
/// </summary>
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

/// <summary>
/// 
/// </summary>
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

/// <summary>
/// 
/// </summary>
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
