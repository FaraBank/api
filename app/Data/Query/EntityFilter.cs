using FluentNHibernate.Conventions;
using No1.FaraBank.Api.Models.Core;

namespace No1.FaraBank.Api.Data.Query;

[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S2326:Unused type parameters should be removed", Justification = "_")]
public class EntityFilter<TEntity> : IPropertyFilter
where TEntity : EntityBase
{
	public EntityFilter() {
	}

	public EntityFilter(params TEntity[] vals) {
		if (vals.IsUsable()) {
			if (vals.Length == 1) {
				this.Exact = new ExactValue<TEntity>(vals[0]);
			} else {
				foreach (var item in vals.Where(x => x.HasValue())) {
					this.Any.Add(item!);
				}
			}
		}
	}

	public EntityFilter(IEnumerable<TEntity> vals) {
		if (vals.IsUsable()) {
			if (vals.Count() == 1) {
				this.Exact = new ExactValue<TEntity>(vals.First());
			} else {
				foreach (var item in vals.Where(x => x.HasValue())) {
					this.Any.Add(item);
				}
			}
		}
	}

	public ExactValue<TEntity>? Exact { get; set; }

	public IList<TEntity> Any { get; } = [];

	public IList<TEntity> None { get; } = [];

	IQueryPart? IPropertyFilter.BuildQuery(string propertyName) {
		var queryParts = new List<IQueryPart>();
		if (Any.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.In, Any.Cast<object>()));
		}

		if (None.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.NotIn, None.Cast<object>()));
		}

		if (Exact.HasValue() && Exact.QueryPart(propertyName) is { } qp) {
			queryParts.Add(qp);
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		var queryString = string.Join(" and ", queryParts.Select(x => x.Query));
		var values = queryParts.SelectMany(x => x.Values).ToArray();

		return new ParameterizedValuedQuery(queryString, values);
	}
}