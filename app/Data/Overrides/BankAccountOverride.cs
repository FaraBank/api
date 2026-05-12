using FluentNHibernate.Automapping;
using FluentNHibernate.Automapping.Alterations;
using FluentNHibernate.Data;
using No1.FaraBank.Api.Models;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;
using static No1.NHibernateNodaTime.NHibernateNodaTimeModule;

namespace No1.FaraBank.Api.Data.Overrides;

public class BankAccountOverride : IAutoMappingOverride<BankAccountEntity>
{
	void IAutoMappingOverride<BankAccountEntity>.Override(AutoMapping<BankAccountEntity> mapping)
	{
		MapInstantProperty(mapping.Map(x => x.Created), nameof(BankAccountEntity.Created));
		MapInstantProperty(mapping.Map(x => x.Updated), nameof(BankAccountEntity.Updated));
	}
}