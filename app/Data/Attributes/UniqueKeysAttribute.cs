namespace No1.FaraBank.Api.Data.Attributes;

/// <summary>
/// .
/// </summary>
/// <param name="names">comma separated name of indexes.</param>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class UniqueKeysAttribute(string names) : Attribute
{
	public string IndexName { get; set; } = names;
}