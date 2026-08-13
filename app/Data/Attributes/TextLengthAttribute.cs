namespace No1.FaraBank.Api.Data.Attributes;

[AttributeUsage(AttributeTargets.Property)]
public class TextLengthAttribute : Attribute
{
	public int Length { get; set; }
}