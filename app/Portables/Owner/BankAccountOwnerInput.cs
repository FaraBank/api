namespace No1.FaraBank.Api.Portables.Owner;

/// <summary>
/// Used to create new Bank object.
/// </summary>
/// <param name="ID">Unique identifier for the bank account.</param>
/// <param name="Name">Can be null.</param>
/// <param name="IBAN">Bank Account number.</param>
/// <param name="BankGlobalID">Bank that holds the account.</param>
public record BankAccountOwnerInput(Guid? ID, string? Name, string IBAN, Guid BankGlobalID);