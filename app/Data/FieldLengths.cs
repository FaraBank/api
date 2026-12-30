namespace No1.FaraBank.Api.Data;

// Maximum lengths of text columns. NHibernate maps more than 4000 characters to an unlimited `text` column. Inputs use the same values, so that a long text is refused before it reaches the database.
public static class FieldLengths
{
	public const int AuthorizationRolePermissionRole = 64;

	public const int AuthorizationRolePermissionPermission = 64;

	public const int BankAccountHelperName = 256;

	public const int BankAccountHolderName = 256;

	public const int BankAccountNumber = 32;

	public const int BankAccountIBAN = 26;

	public const int BankAccountCustomerID = 32;

	public const int BankAccountComment = 1024;

	public const int BankEnterpriseName = 256;

	public const int BankEnterpriseBIC = 11;

	public const int ClientName = 64;

	public const int ClientVersionVersionCode = 64;

	public const int ClientVersionVersionKey = 80;

	public const int ClientVersionDownloadLink = 1024;

	public const int ClientVersionChanges = 4000;

	public const int CurrencyKey = 3;

	public const int CurrencyFlag = 16;

	public const int CurrencySymbol = 16;

	public const int FileVersionPermanentUrl = 1024;

	public const int FileCustomUrl = 1024;

	public const int FileBucket = 64;

	public const int FileFileName = 256;

	public const int FileTitle = 256;

	public const int FileDescription = 4000;

	public const int FilePatternKey = 256;

	public const int FilePatternEntityType = 128;

	public const int FilePatternPropertyName = 128;

	public const int FilePatternExtensions = 256;

	public const int FilePatternAuthorizationExpression = 1024;

	public const int FilePatternDownloadMode = 64;

	public const int FileVersionExtension = 16;

	public const int FileVersionMimeType = 256;

	public const int FileVersionSHA512 = 128;

	public const int FileVersionPropertyKey = 256;

	public const int FileVersionPropertyValue = 4000;

	public const int LocalizedResourceEntityClass = 128;

	public const int LocalizedResourceKey = 128;

	public const int LocalizedResourceValue = 1024;

	public const int PlatformName = 64;

	public const int TransactionStatus = 64;

	public const int TransactionSource = 64;

	public const int TransactionComment = 1024;

	public const int TransactionReferenceLabel = 256;

	public const int TransactionReferenceReference = 256;
}