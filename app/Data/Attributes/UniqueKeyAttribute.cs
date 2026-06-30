namespace No1.FaraBank.Api.Data.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class UniqueKeyAttribute(string? indexName = null) : Attribute
{
	public string? IndexName { get; set; } = indexName;
}