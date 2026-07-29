using NHibernate;
using No1.Commons.Exceptions;

namespace No1.FaraBank.Api.Data.Query;

public static class QueryUtility
{
	public static IQuery Query<TEntity>(this EntityFilterBase filter, NHibernate.ISession session) {
		var queryParts = new List<ParameterizedValuedQuery>();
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

		string queryString = ("From {alias} as {alias} WHERE " + string.Join(" and ", queryParts.Select(x => x.Text))).Replace("{alias}", typeof(TEntity).Name);
		IQuery queryObject = TryThrow(() => session.CreateQuery(queryString), ex => throw new InvalidOperationException($"Exception while building query `{queryString}`", ex));

		int position = 0;
		foreach (var queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (var value in queryPart.Values) {
				queryObject.SetParameter(position++, value);
			}
		}

		return queryObject;
	}

	internal static PropertyConditionOperators GetPropertyConditionOperators(CompareWithValueOperators valueOperator) => valueOperator switch {
		CompareWithValueOperators.Equal => PropertyConditionOperators.Equal,
		CompareWithValueOperators.GreatorThan => PropertyConditionOperators.GreatorThan,
		CompareWithValueOperators.GreatorThanOrEqual => PropertyConditionOperators.GreatorThanOrEqual,
		CompareWithValueOperators.LessThan => PropertyConditionOperators.LessThan,
		CompareWithValueOperators.LessThanOrEquel => PropertyConditionOperators.LessThanOrEquel,
		CompareWithValueOperators.NotEqual => PropertyConditionOperators.NotEqual,
		_ => throw new UnsupportedEnumException<CompareWithValueOperators>(valueOperator),
	};

	internal static PropertyConditionOperators GetPropertyConditionOperators(CompareWithoutValueOperators valueOperator) => valueOperator switch {
		CompareWithoutValueOperators.Null => PropertyConditionOperators.IsNull,
		CompareWithoutValueOperators.Valuable => PropertyConditionOperators.IsNotNull,
		_ => throw new UnsupportedEnumException<CompareWithoutValueOperators>(valueOperator),
	};
}