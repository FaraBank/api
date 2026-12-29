using No1.FaraBank.Api.Modules.Transaction;
using No1.FaraBank.Api.Modules.TransactionReference;
using NodaTime;
using NodaTime.Text;
using System.Globalization;

namespace test.Tests.Publics.Transaction;

internal static class TransactionTestUtility
{
	public static TransactionCreatePublicInput Input(
		Guid bankAccountGlobalId,
		Guid? globalId = null,
		decimal amount = -1250.5m,
		string? originalCurrency = "USD",
		params TransactionReferenceCreatePublicInput[] references
	) {
		return new TransactionCreatePublicInput(
			globalId,
			amount,
			bankAccountGlobalId,
			-25.75m,
			originalCurrency,
			Instant.FromUtc(2026, 7, 1, 10, 30),
			Instant.FromUtc(2026, 7, 1, 10, 31),
			TransactionSource.User,
			references
		);
	}

	// The endpoint binds its input with [FromForm], so nested references are sent as indexed keys.
	public static FormUrlEncodedContent Form(TransactionCreatePublicInput input) {
		ArgumentNullException.ThrowIfNull(input);
		Dictionary<string, string> fields = new() {
			[nameof(input.Amount)] = input.Amount.ToString(CultureInfo.InvariantCulture),
			[nameof(input.BackAccountGlobalId)] = input.BackAccountGlobalId.ToString(),
			[nameof(input.Initiated)] = InstantPattern.General.Format(input.Initiated),
			[nameof(input.Source)] = input.Source.ToString(),
		};
		AddIfPresent(fields, nameof(input.GlobalId), input.GlobalId?.ToString());
		AddIfPresent(fields, nameof(input.OriginalAmount), input.OriginalAmount?.ToString(CultureInfo.InvariantCulture));
		AddIfPresent(fields, nameof(input.OriginalCurrency), input.OriginalCurrency);
		AddIfPresent(fields, nameof(input.Completed), input.Completed is { } completed ? InstantPattern.General.Format(completed) : null);

		foreach ((int index, TransactionReferenceCreatePublicInput reference) in (input.References ?? []).Index()) {
			string prefix = $"{nameof(input.References)}[{index}]";
			AddIfPresent(fields, $"{prefix}.{nameof(reference.GlobalId)}", reference.GlobalId?.ToString());
			fields[$"{prefix}.{nameof(reference.Label)}"] = reference.Label;
			fields[$"{prefix}.{nameof(reference.Reference)}"] = reference.Reference;
		}

		return new FormUrlEncodedContent(fields);
	}

	private static void AddIfPresent(Dictionary<string, string> fields, string key, string? value) {
		if (value is not null) {
			fields[key] = value;
		}
	}
}