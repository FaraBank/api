using No1.FaraBank.Api.Data;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.TransactionReference;

public record TransactionReferenceCreatePublicInput(Guid? GlobalId, [StringLength(FieldLengths.TransactionReferenceLabel)] string Label, [StringLength(FieldLengths.TransactionReferenceReference)] string Reference);