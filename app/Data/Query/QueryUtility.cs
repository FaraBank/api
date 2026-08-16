using NHibernate;
using NHibernate.Multi;
using No1.Commons.Exceptions;
using No1.FaraBank.Api.Data.Shared;
using No1.FaraBank.Api.Exceptions;
using System.Reflection;
using ISession = NHibernate.ISession;

namespace No1.FaraBank.Api.Data.Query;

public static class QueryUtility
{
	public static async Task<PagedOutput<TPortable>> PagedResultAsync<TEntity, TPortable>(
		this EntityFilterBase filter,
		ISession session,
		PagedInput sortPagination,
		Func<TEntity, TPortable> func,
		CancellationToken cancellationToken = default
	) {
		List<IQueryPart> queryParts = filter.Queries();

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
		foreach (IQueryPart queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (object value in queryPart.Values) {
				dataQuery.SetParameter(position, value);
				countQuery.SetParameter(position, value);
				position++;
			}
		}

		IQueryBatch? batch = session.CreateQueryBatch();

		IFutureEnumerable<TEntity>? entities = batch.AddAsFuture<TEntity>(dataQuery);
		IFutureValue<long>? count = batch.AddAsFutureValue<long>(countQuery);
		await batch.ExecuteAsync(cancellationToken);
		List<TPortable> result = entities.Select(func).ToList();

		return new PagedOutput<TPortable>(result, (int)count.Value, sortPagination);
	}

	public static async Task<TEntity?> UniqueResultAsync<TEntity>(
		this EntityFilterBase filter,
		ISession session,
		CancellationToken cancellationToken = default
	) {
		List<IQueryPart> queryParts = filter.Queries();

		string conditions = string.Join(" and ", queryParts.Select(x => x.Query));
		string where = conditions.IsUsable() ? $"where {conditions}" : string.Empty;

		string dataHql = $"from {{alias}} as {{alias}} {where}".Replace("{alias}", typeof(TEntity).Name);
		IQuery dataQuery = TryThrow(() => session.CreateQuery(dataHql), ex => throw new InvalidOperationException($"Exception while building query `{dataHql}`", ex));

		int position = 0;
		foreach (IQueryPart queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (object value in queryPart.Values) {
				dataQuery.SetParameter(position++, value);
			}
		}

		return await dataQuery.UniqueResultAsync<TEntity>(cancellationToken);
	}

	public static async Task<int> DeleteResultAsync<TEntity>(
		this EntityFilterBase filter,
		ISession session,
		CancellationToken cancellationToken = default
	) {
		List<IQueryPart> queryParts = filter.Queries();

		if (queryParts.IsUseless()) {
			throw new BadHttpRequestException("No condition-delete is not allowed");
		}

		string conditions = string.Join(" and ", queryParts.Select(x => x.Query));
		string where = conditions.IsUsable() ? $"where {conditions}" : string.Empty;

		string dataHql = $"delete from {{alias}} as {{alias}} {where}".Replace("{alias}", typeof(TEntity).Name);
		IQuery dataQuery = TryThrow(() => session.CreateQuery(dataHql), ex => throw new InvalidOperationException($"Exception while building query `{dataHql}`", ex));

		int position = 0;
		foreach (IQueryPart queryPart in queryParts.Where(x => x.Values.IsUsable())) {
			foreach (object value in queryPart.Values) {
				dataQuery.SetParameter(position++, value);
			}
		}

		return await dataQuery.ExecuteUpdateAsync(cancellationToken);
	}

	internal static PropertyConditionOperators GetPropertyConditionOperators(CompareWithValueOperators valueOperator) {
		return valueOperator switch {
			CompareWithValueOperators.Equal => PropertyConditionOperators.Equal,
			CompareWithValueOperators.GreaterThan => PropertyConditionOperators.GreatorThan,
			CompareWithValueOperators.GreaterThanOrEqual => PropertyConditionOperators.GreatorThanOrEqual,
			CompareWithValueOperators.LessThan => PropertyConditionOperators.LessThan,
			CompareWithValueOperators.LessThanOrEqual => PropertyConditionOperators.LessThanOrEquel,
			CompareWithValueOperators.NotEqual => PropertyConditionOperators.NotEqual,
			_ => throw new UnsupportedEnumException<CompareWithValueOperators>(valueOperator),
		};
	}

	internal static PropertyConditionOperators GetPropertyConditionOperators(CompareWithoutValueOperators valueOperator) {
		return valueOperator switch {
			CompareWithoutValueOperators.Null => PropertyConditionOperators.IsNull,
			CompareWithoutValueOperators.Valuable => PropertyConditionOperators.IsNotNull,
			_ => throw new UnsupportedEnumException<CompareWithoutValueOperators>(valueOperator),
		};
	}

	private static List<IQueryPart> Queries(this EntityFilterBase filter) {
		List<IQueryPart> queryParts = new();
		foreach (PropertyInfo property in filter.GetType().GetProperties()) {
			object? value = property.GetValue(filter);
			if (value is not IPropertyFilter propertyFilter) {
				continue;
			}

			IQueryPart? qp = propertyFilter.BuildQuery(property.Name);
			if (qp.HasValue()) {
				queryParts.Add(qp);
			}
		}

		return queryParts;
	}

	private static string SortQuery<TEntity>(string x) {
		string[] parts = x.Split(':');
		if (parts.Length is <= 0 or > 2) {
			throw new ParameterException(x, "Sort", "Sort must be in any of `property` or `property:asc|desc` shapes.");
		}

		BindingFlags flags =
							BindingFlags.Public |
							BindingFlags.Instance |
							BindingFlags.Static |
							BindingFlags.IgnoreCase |
							BindingFlags.FlattenHierarchy;

		PropertyInfo property = typeof(TEntity).GetProperty(parts[0], flags) ?? throw new ParameterException(parts[0], "Sort", "Property not found");

		if (parts[1].IsUsable()) {
			return Enum.TryParse<SortDirection>(parts[1], true, out SortDirection direction) ? $"{property.Name} {direction}" : throw new ParameterException(parts[1], "Sort", "Direction not found");
		}

		return property.Name;
	}
}