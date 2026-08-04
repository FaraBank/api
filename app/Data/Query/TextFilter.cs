using FluentNHibernate.Conventions;
using No1.Commons.Exceptions;

namespace No1.FaraBank.Api.Data.Query;

public class TextFilter : IPropertyFilter
{
	public TextFilter() {
	}

	public TextFilter(string text, CompareWithTextOperators @operator = CompareWithTextOperators.Contains) {
		this.Text = text;
		this.OnValuable = @operator;
	}

	public TextFilter(CompareWithoutValueOperators @operator) {
		this.OnNull = @operator;
	}

	public string? Text { get; set; } = null;

	public CompareWithTextOperators OnValuable { get; set; }

	public CompareWithoutValueOperators? OnNull { get; set; }

	public IEnumerable<string> Any { get; } = [];

	public IEnumerable<string> None { get; } = [];

	ParameterizedValuedQuery? IPropertyFilter.BuildQuery(string propertyName) {
		var queryParts = new List<QuerySingleCondition>();
		if (Any.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.In, Any));
		}

		if (None.IsUsable()) {
			queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.NotIn, None));
		}

		if (Text.HasValue()) {
			switch (OnValuable) {
				case CompareWithTextOperators.Contains:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.Like, $"%{Text}%"));
					break;
				case CompareWithTextOperators.ExactlySensetive:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.Equal, Text));
					break;
				case CompareWithTextOperators.Exactly:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.Equal, Text));
					break;
				case CompareWithTextOperators.Starts:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.Like, $"{Text}%"));
					break;
				case CompareWithTextOperators.Ends:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.Like, $"%{Text}"));
					break;
				case CompareWithTextOperators.NotEqual:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.NotEqual, Text));
					break;
				default:
					throw new UnsupportedEnumException<CompareWithTextOperators>(OnValuable);
			}
		} else if (OnNull.HasValue) {
			switch (OnNull.Value) {
				case CompareWithoutValueOperators.Null:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.IsNull));
					break;
				case CompareWithoutValueOperators.Valuable:
					queryParts.Add(new QuerySingleCondition(propertyName, PropertyConditionOperators.IsNotNull));
					break;
				default:
					throw new UnsupportedEnumException<CompareWithoutValueOperators>(OnNull.Value);
			}
		}

		if (queryParts.IsEmpty()) {
			return null;
		}

		var queryString = string.Join(" and ", queryParts.Select(x => x.Query()));
		var values = queryParts.SelectMany(x => x.Values);

		return new(queryString, values);
	}
}