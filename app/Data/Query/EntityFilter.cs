#nullable enable

using No1.FaraBank.Api.Models.Core;
using System.Linq.Expressions;

namespace No1.FaraBank.Api.Data.Query;

public class EntityFilter<TEntity> : IFilterPart
	where TEntity : EntityBase
{
	public EntityFilter() {
	}

	public EntityFilter(params TEntity?[] vals) {
		if (vals.IsUsable()) {
			if (vals.Length == 1) {
				this.Value = vals[0];
			} else {
				foreach (var item in vals.Where(x => x.HasValue())) {
					this.Any.Add(item!);
				}
			}
		}
	}

	public EntityFilter(IEnumerable<TEntity?> vals) {
		if (vals.IsUsable()) {
			if (vals.Count() == 1) {
				this.Value = vals.First();
			} else {
				foreach (var item in vals.Where(x => x.HasValue())) {
					this.Any.Add(item!);
				}
			}
		}
	}

	public TEntity? Value { get; set; }

	public IList<TEntity> Any { get; } = [];

	public IList<TEntity> None { get; } = [];

	public PropertyConditionOperators Operator { get; set; }

	public PropertyValueConditionModes Mode { get; set; }

	public EntityFilter<TEntity> Not(params TEntity[] items) {
		if (items.IsUsable()) {
			foreach (var item in items.Where(x => x.HasValue())) {
				this.None.Add(item!);
			}
		}

		return this;
	}

	bool IFilterPart.IsUsable() {
		if (this.Value != null) {
			return true;
		}

		switch (Mode) {
			case PropertyValueConditionModes.ProvidedValueOrNull:
			case PropertyValueConditionModes.ProvidedValueOrHavingValue:
			case PropertyValueConditionModes.ProvidedConditionsOrFull:
			case PropertyValueConditionModes.ProvidedConditionsOrNull:
				return true;
			case PropertyValueConditionModes.ProvidedValueOrIgnore:
			default:
				break;
		}

		if (this.Any.IsUsable()) {
			return true;
		}

		if (this.None.IsUsable()) {
			return true;
		}

		return false;
	}

	public void GenerateCondition<EntityType>(Expression<Func<EntityType, object>> property, MixedCondition mixed, string alias, string propertyPrefix, string propertySuffix)
		where EntityType : EntityBase {
		this.Condition<EntityType, TEntity>(property.GetPropertyName(), mixed, alias, propertyPrefix, propertySuffix);
	}
}