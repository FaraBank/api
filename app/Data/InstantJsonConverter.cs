using NodaTime;
using NodaTime.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace No1.FaraBank.Api.Data;

/// <summary>
/// Reads and writes <see cref="Instant"/> as ISO-8601 text. Without it, System.Text.Json writes an empty object.
/// </summary>
public class InstantJsonConverter : JsonConverter<Instant>
{
	public override Instant Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
		if (reader.TokenType != JsonTokenType.String) {
			throw new JsonException($"Expected text for {nameof(Instant)}.");
		}

		ParseResult<Instant> result = InstantPattern.ExtendedIso.Parse(reader.GetString()!);
		return result.Success ? result.Value : throw new JsonException($"Value is not valid for {nameof(Instant)}.", result.Exception);
	}

	public override void Write(Utf8JsonWriter writer, Instant value, JsonSerializerOptions options) {
		ArgumentNullException.ThrowIfNull(writer);
		writer.WriteStringValue(InstantPattern.ExtendedIso.Format(value));
	}
}