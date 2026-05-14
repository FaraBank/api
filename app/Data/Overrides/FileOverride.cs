using FluentNHibernate.Automapping;
using FluentNHibernate.Automapping.Alterations;
using No1.FaraBank.Api.Models;
using static No1.NHibernateNodaTime.NHibernateNodaTimeModule;

namespace No1.FaraBank.Api.Data.Overrides;

public class FileOverride : IAutoMappingOverride<FileEntity>
{
	void IAutoMappingOverride<FileEntity>.Override(AutoMapping<FileEntity> mapping)
	{
		MapInstantProperty(mapping.Map(x => x.Created), nameof(FileEntity.Created));
		MapInstantProperty(mapping.Map(x => x.Updated), nameof(FileEntity.Updated));
	}
}