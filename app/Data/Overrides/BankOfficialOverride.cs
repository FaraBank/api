using FluentNHibernate.Automapping;
using FluentNHibernate.Automapping.Alterations;
using No1.FaraBank.Api.Models;
using static No1.NHibernateNodaTime.NHibernateNodaTimeModule;

namespace No1.FaraBank.Api.Data.Overrides;

public class BankOfficialOverride : IAutoMappingOverride<BankOfficialEntity>
{
	void IAutoMappingOverride<BankOfficialEntity>.Override(AutoMapping<BankOfficialEntity> mapping)
	{
		MapInstantProperty(mapping.Map(x => x.Created), nameof(BankOfficialEntity.Created));
		MapInstantProperty(mapping.Map(x => x.Updated), nameof(BankOfficialEntity.Updated));
	}
}