namespace No1.FaraBank.Api.Security;

public enum Permissions
{
	/// <summary>
	/// .
	/// </summary>
	Default,

	/// <summary>
	/// .
	/// </summary>
	ProtectedFilePatternRead,

	/// <summary>
	/// .
	/// </summary>
	ProtectedFilePatternWrite,

	/// <summary>
	/// .
	/// </summary>
	ProtectedFileRead,

	/// <summary>
	/// .
	/// </summary>
	ProtectedFileWrite,

	/// <summary>
	/// .
	/// </summary>
	ProtectedFileUpload,

	/// <summary>
	/// .
	/// </summary>
	ProtectedBankEnterpriseRead,

	/// <summary>
	/// .
	/// </summary>
	ProtectedBankEnterpriseWrite,

	/// <summary>
	/// .
	/// </summary>
	ProtectedBankAccountRead,

	/// <summary>
	/// .
	/// </summary>
	ProtectedBankAccountWrite,

	/// <summary>
	/// .
	/// </summary>
	PublicBankAccountRead,

	/// <summary>
	/// .
	/// </summary>
	PublicBankAccountWrite,

	/// <summary>
	/// .
	/// </summary>
	PublicFileUpload,

	/// <summary>
	/// .
	/// </summary>
	PublicResourceRead,

	/// <summary>
	/// .
	/// </summary>
	ProtectedHealthRead,
}