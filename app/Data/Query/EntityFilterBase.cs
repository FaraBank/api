namespace No1.FaraBank.Api.Data.Query;

public abstract class EntityFilterBase
{
	public ComparableFilter<long>? ID { get; set; }

	public ComparableFilter<Guid>? GlobalID { get; set; }
}