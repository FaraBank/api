using FluentNHibernate.Conventions;
using No1.FaraBank.Api.Modules;

namespace No1.FaraBank.Api.Data.Query;

public class EntityFilter<TEntity> : IPropertyFilter
	where TEntity : EntityBase
{
	public EntityFilter() {
	}

	public EntityFilter(params TEntity[] vals) {
		if (vals.IsUsable()) {
			if (vals.Length == 1) {
				Exact = new ExactValue<TEntity>(vals[0]);
			} else {
				foreach (TEntity item in vals.Where(x => x.HasValue())) {
					Any.Add(item!);
				}
			}
		}
	}

	public EntityFilter(IEnumerable<TEntity> vals) {
		if (vals.IsUsable()) {
			if (vals.Count() == 1) {
				Exact = new ExactValue<TEntity>(vals.First());
			} else {
				foreach (TEntity item in vals.Where(x => x.HasValue())) {
					Any.Add(item);
				}
			}
		}
	}

	public ExactValue<TEntity>? Exact { get; set; }

	public IList<TEntity> Any { get; } = [];

	public IList<TEntity> None { get; } = [];

	IQueryPart? IPropertyFilter.BuildQuery(string propertyName) {
		List<IQueryPart> queryParts = new();
		if (Any.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.In, Any));
		}

		if (None.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.NotIn, None));
		}

		if (Exact.HasValue() && Exact.QueryPart(propertyName) is { } qp) {
			queryParts.Add(qp);
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		string queryString = string.Join(" and ", queryParts.Select(x => x.Query));
		object[] values = queryParts.SelectMany(x => x.Values).ToArray();

		return new ParameterizedValuedQuery(queryString, values);
	}
}