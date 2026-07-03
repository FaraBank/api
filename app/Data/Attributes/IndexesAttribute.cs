namespace No1.FaraBank.Api.Data.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class IndexesAttribute : Attribute
{
	public string Indexes { get; set; } = string.Empty;
}