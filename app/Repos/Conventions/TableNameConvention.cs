using FluentNHibernate.Conventions;
using FluentNHibernate.Conventions.Instances;
using No1.FaraBank.Api.Repos.Conventions;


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
            string tableName = NamingConventionsConvertor.SnakeCase(entityPlural);
            instance.Table(tableName);
        }
    }
}
