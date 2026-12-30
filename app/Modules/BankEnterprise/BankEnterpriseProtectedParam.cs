using No1.FaraBank.Api.Data;
using System.ComponentModel.DataAnnotations;

namespace No1.FaraBank.Api.Modules.BankEnterprise;

public record BankEnterpriseProtectedParam(Guid? GlobalID, [StringLength(FieldLengths.BankEnterpriseName)] string Name, [StringLength(FieldLengths.BankEnterpriseBIC)] string BIC);