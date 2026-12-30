namespace No1.FaraBank.Api.Modules.TransactionReference;

public record TransactionReferencePublicPortable(Guid GlobalId, string Label, string Reference)
{
	public static TransactionReferencePublicPortable Create(TransactionReferenceEntity reference) {
		ArgumentNullException.ThrowIfNull(reference);
		return new TransactionReferencePublicPortable(reference.GlobalID, reference.Label, reference.Reference);
	}
}