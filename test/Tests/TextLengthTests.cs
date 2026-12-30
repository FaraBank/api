using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Modules;
using System.Reflection;

namespace test.Tests;

public class TextLengthTests
{
	[Fact]
	public void WhenEntityHasTextThenItsLengthIsSet() {
		IEnumerable<string> missing = typeof(EntityBase).Assembly.GetTypes()
			.Where(type => type.IsSubclassOf(typeof(EntityBase)))
			.SelectMany(type => type.GetProperties())
			.Where(property => property.PropertyType == typeof(string) || property.PropertyType.IsEnum)
			.Where(property => property.GetCustomAttribute<TextLengthAttribute>() is not { Length: > 0 and <= 4000 })
			.Select(property => $"{property.DeclaringType?.Name}.{property.Name}");

		Assert.Empty(missing);
	}
}