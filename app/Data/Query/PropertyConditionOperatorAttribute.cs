namespace No1.FaraBank.Api.Data.Query;

[AttributeUsage(AttributeTargets.All, AllowMultiple = false)]
public class PropertyConditionOperatorAttribute : Attribute
{
	public string ConditionTemplate { get; set; } = string.Empty;

	public bool NeedsValue { get; set; }
}