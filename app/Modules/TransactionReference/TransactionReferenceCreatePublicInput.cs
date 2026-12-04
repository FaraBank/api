namespace No1.FaraBank.Api.Modules.TransactionReference;

public record TransactionReferenceCreatePublicInput(Guid? GlobalId, string Label, string Reference);