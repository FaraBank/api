using NHibernate;
using No1.Commons.Exceptions;

namespace No1.FaraBank.Api.Data.Query;

public static class QueryUtility
{
	public static IQuery Query<TEntity>(this EntityFilter filter, NHibernate.ISession session) {
		var queryParts = new List<QueryPart>();
		foreach (var property in filter.GetType().GetProperties()) {
			var value = property.GetValue(filter);
			if (value is not IPropertyFilter propertyFilter) {
				continue;
			}

			var qp = propertyFilter.BuildQuery(property.Name);
			if (qp.HasValue()) {
				queryParts.Add(qp);
			}
		}

		string queryString = ("From {alias} as {alias} WHERE " + string.Join(" and ", queryParts.Select(x => x.QueryText))).Replace("{alias}", typeof(TEntity).Name);
		IQuery queryObject = TryThrow(() => session.CreateQuery(queryString), ex => throw new InvalidOperationException($"Exception while building query `{queryString}`", ex));

		int position = 0;
		foreach (var queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (var value in queryPart.Values) {
				queryObject.SetParameter(position++, value);
			}
		}

		return queryObject;
	}

	public static PropertyConditionOperators GetPropertyConditionOperators(CompareOperatorsOnProvidedValue valueOperator) => valueOperator switch {
		CompareOperatorsOnProvidedValue.Equal => PropertyConditionOperators.Equal,
		CompareOperatorsOnProvidedValue.GreatorThan => PropertyConditionOperators.GreatorThan,
		CompareOperatorsOnProvidedValue.GreatorThanOrEqual => PropertyConditionOperators.GreatorThanOrEqual,
		CompareOperatorsOnProvidedValue.LessThan => PropertyConditionOperators.LessThan,
		CompareOperatorsOnProvidedValue.LessThanOrEquel => PropertyConditionOperators.LessThanOrEquel,
		CompareOperatorsOnProvidedValue.NotEqual => PropertyConditionOperators.NotEqual,
		_ => throw new UnsupportedEnumException<CompareOperatorsOnProvidedValue>(valueOperator),
	};

	public static PropertyConditionOperators GetPropertyConditionOperators(CompareOperatorsOnEmptyValue valueOperator) => valueOperator switch {
		CompareOperatorsOnEmptyValue.Null => PropertyConditionOperators.IsNull,
		CompareOperatorsOnEmptyValue.Valuable => PropertyConditionOperators.IsNotNull,
		_ => throw new UnsupportedEnumException<CompareOperatorsOnEmptyValue>(valueOperator),
	};
}