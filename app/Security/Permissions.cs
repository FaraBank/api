using System.Diagnostics.CodeAnalysis;

namespace No1.FaraBank.Api.Security;

[SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1602:Enumeration items should be documented", Justification = "_")]
public enum Permissions
{
	Default,

	ProtectedFilePatternRead,

	ProtectedFilePatternWrite,

	ProtectedFileRead,

	ProtectedFileWrite,

	ProtectedFileUpload,

	ProtectedBankEnterpriseRead,

	ProtectedBankEnterpriseWrite,

	ProtectedBankAccountRead,

	ProtectedBankAccountWrite,

	PublicBankAccountRead,

	PublicBankAccountWrite,

	PublicFileUpload,

	PublicResourceRead,

	ProtectedHealthRead,

	ProtectedFileVersionRead,

	ProtectedFileVersionWrite,

	PublicBankEnterpriseRead,

	PublicCurrenciesRead,

	PublicTransactionCreate,

	PublicTransactionFilter,

	PublicTransactionUpdate,

	PublicTransactionDelete,
}