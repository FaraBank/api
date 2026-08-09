using NHibernate;
using NHibernate.Multi;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using System.Reflection;

namespace No1.FaraBank.Api.Data.Query;

public static class QueryUtility
{
	public static async Task<PagedOutput<TPortable>> PagedResultAsync<TEntity, TPortable>(
		this EntityFilterBase filter,
		NHibernate.ISession session,
		PagedInput sortPagination,
		Func<TEntity, TPortable> func,
		CancellationToken cancellationToken = default
	) {
		var queryParts = filter.Queries();

		string conditions = string.Join(" and ", queryParts.Select(x => x.Query));
		string where = conditions.IsUsable() ? $"where {conditions}" : string.Empty;

		string sort = sortPagination.SortOrders.IsUsable() ? string.Join(", ", sortPagination.SortOrders.Select(x => SortQuery<TEntity>(x))) : string.Empty;
		string order = sort.IsUsable() ? $"order by {sort}" : string.Empty;

		string dataHql = $"from {{alias}} as {{alias}} {where} {order}".Replace("{alias}", typeof(TEntity).Name);
		IQuery dataQuery = TryThrow(() => session.CreateQuery(dataHql), ex => throw new InvalidOperationException($"Exception while building query `{dataHql}`", ex));
		dataQuery.SetFirstResult(sortPagination.StartRowIndex());
		dataQuery.SetMaxResults(sortPagination.Size);

		string countHql = $"select count(*) from {{alias}} as {{alias}} {where}".Replace("{alias}", typeof(TEntity).Name);
		IQuery countQuery = TryThrow(() => session.CreateQuery(countHql), ex => throw new InvalidOperationException($"Exception while building query `{countHql}`", ex));

		int position = 0;
		foreach (var queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (var value in queryPart.Values) {
				dataQuery.SetParameter(position, value);
				countQuery.SetParameter(position, value);
				position++;
			}
		}

		var batch = session.CreateQueryBatch();

		var entities = batch.AddAsFuture<TEntity>(dataQuery);
		var count = batch.AddAsFutureValue<long>(countQuery);
		await batch.ExecuteAsync(cancellationToken);
		var result = entities.Select(func).ToList();

		return new PagedOutput<TPortable>(result, (int)count.Value, sortPagination);
	}

	public static async Task<TEntity?> UniqueResultAsync<TEntity>(
		this EntityFilterBase filter,
		NHibernate.ISession session,
		CancellationToken cancellationToken = default
	) {
		var queryParts = filter.Queries();

		string conditions = string.Join(" and ", queryParts.Select(x => x.Query));
		string where = conditions.IsUsable() ? $"where {conditions}" : string.Empty;

		string dataHql = $"from {{alias}} as {{alias}} {where}".Replace("{alias}", typeof(TEntity).Name);
		IQuery dataQuery = TryThrow(() => session.CreateQuery(dataHql), ex => throw new InvalidOperationException($"Exception while building query `{dataHql}`", ex));

		int position = 0;
		foreach (var queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (var value in queryPart.Values) {
				dataQuery.SetParameter(position++, value);
			}
		}

		return await dataQuery.UniqueResultAsync<TEntity>(cancellationToken);
	}

	public static async Task<int> DeleteResultAsync<TEntity>(
		this EntityFilterBase filter,
		NHibernate.ISession session,
		CancellationToken cancellationToken = default
	) {
		var queryParts = filter.Queries();

		if (queryParts.IsUseless()) {
			throw new BadHttpRequestException("No condition-delete is not allowed");
		}

		string conditions = string.Join(" and ", queryParts.Select(x => x.Query));
		string where = conditions.IsUsable() ? $"where {conditions}" : string.Empty;

		string dataHql = $"delete from {{alias}} as {{alias}} {where}".Replace("{alias}", typeof(TEntity).Name);
		IQuery dataQuery = TryThrow(() => session.CreateQuery(dataHql), ex => throw new InvalidOperationException($"Exception while building query `{dataHql}`", ex));

		int position = 0;
		foreach (var queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (var value in queryPart.Values) {
				dataQuery.SetParameter(position++, value);
			}
		}

		return await dataQuery.ExecuteUpdateAsync(cancellationToken);
	}

	internal static PropertyConditionOperators GetPropertyConditionOperators(CompareWithValueOperators valueOperator) => valueOperator switch {
		CompareWithValueOperators.Equal => PropertyConditionOperators.Equal,
		CompareWithValueOperators.GreaterThan => PropertyConditionOperators.GreatorThan,
		CompareWithValueOperators.GreaterThanOrEqual => PropertyConditionOperators.GreatorThanOrEqual,
		CompareWithValueOperators.LessThan => PropertyConditionOperators.LessThan,
		CompareWithValueOperators.LessThanOrEqual => PropertyConditionOperators.LessThanOrEquel,
		CompareWithValueOperators.NotEqual => PropertyConditionOperators.NotEqual,
		_ => throw new UnsupportedEnumException<CompareWithValueOperators>(valueOperator),
	};

	internal static PropertyConditionOperators GetPropertyConditionOperators(CompareWithoutValueOperators valueOperator) => valueOperator switch {
		CompareWithoutValueOperators.Null => PropertyConditionOperators.IsNull,
		CompareWithoutValueOperators.Valuable => PropertyConditionOperators.IsNotNull,
		_ => throw new UnsupportedEnumException<CompareWithoutValueOperators>(valueOperator),
	};

	private static List<IQueryPart> Queries(this EntityFilterBase filter) {
		var queryParts = new List<IQueryPart>();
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

		return queryParts;
	}

	private static string SortQuery<TEntity>(string x) {
		var parts = x.Split(':');
		if (parts.Length is <= 0 or > 2) {
			throw new ParameterException(x, "Sort", "Sort must be in any of `property` or `property:asc|desc` shapes.");
		}

		var flags = BindingFlags.Public |
					BindingFlags.Instance |
					BindingFlags.Static |
					BindingFlags.IgnoreCase |
					BindingFlags.FlattenHierarchy;

		var property = typeof(TEntity).GetProperty(parts[0], flags) ?? throw new ParameterException(parts[0], "Sort", "Property not found");

		if (parts[1].IsUsable()) {
			return Enum.TryParse<SortDirection>(parts[1], true, out var direction) ? $"{property.Name} {direction}" : throw new ParameterException(parts[1], "Sort", "Direction not found");
		} else {
			return property.Name;
		}
	}
}