namespace No1.FaraBank.Api.Config
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="ConnectionString"></param>
    /// <param name="MappingsExportFolder"></param>
    public record NHibernateExtendedConfig(string ConnectionString, string MappingsExportFolder)
    {
    }
}
