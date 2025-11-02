using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using System.Text.RegularExpressions; // Install-Package Humanizer.Core


namespace No1.FaraBank.Api.Repos.Shared
{
    /// <summary>
    /// 
    /// </summary>
    public partial class TableNameConvention : IClassConvention
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="instance"></param>
        public void Apply(IClassInstance instance)
        {
            string entityName = instance.EntityType.Name[..^"Entity".Length];
            string entityPlural = entityName;//.Pluralize();
            string tableName = WordPattern().Replace(entityPlural, "$1_$2").ToLower();
            instance.Table(tableName);
        }

        [GeneratedRegex(@"([a-z\d])([A-Z])")]
        private static partial Regex WordPattern();
    }
}
