using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using System.Text.RegularExpressions; // Install-Package Humanizer.Core


namespace No1.FaraBank.Api.Repos.Shared
{
    /// <summary>
    /// 
    /// </summary>
    public class TableNameConvention : IClassConvention
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IClassInstance instance)
        {
            string entityName = instance.EntityType.Name[..^"Entity".Length];
            string entityPlural = entityName;//.Pluralize();
            string v = Regex.Replace(entityPlural, @"([A-Z])([A-Z][a-z])", "$1_$2");
            string tableName = Regex.Replace(v, @"([a-z\d])([A-Z])", "$1_$2").ToLower();
            instance.Table(tableName);
        }
    }
}
