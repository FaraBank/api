using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.TransactionReference;

namespace No1.FaraBank.Api.Modules.Transaction;

public class TransactionPublicService(Nession session, ICurrencyCoreContract currencyProvider, ILoggedInUserContract loggedInUserProvider) : ITransactionPublicContract
{
	async Task<TransactionPublicPortable> ITransactionPublicContract.CreateAsync(TransactionCreatePublicInput input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input);
		Guid ownerGlobalId = loggedInUserProvider.GetLoggedInUser()?.GlobalID ?? throw new LoggedInUserNeededException();
		ParameterException<TransactionCreatePublicInput>.ThrowIf(
			input.OriginalAmount.HasValue != input.OriginalCurrency is not null,
			input,
			x => x.OriginalAmount!,
			$"{nameof(input.OriginalAmount)} and {nameof(input.OriginalCurrency)} must be provided together"
		);
		input = input with { References = input.References ?? [] };

		// Accounts of other users are reported as not found.
		BankAccountEntity bankAccount = await session.Query<BankAccountEntity>().Where(x => x.GlobalID == input.BankAccountGlobalId && x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync(cancellationToken)
			?? throw new StaticEntityNotFoundException<BankAccountEntity>(input.BankAccountGlobalId, ownerGlobalId);

		CurrencyEntity originalCurrency = input.OriginalCurrency is null
			? bankAccount.Currency
			: await currencyProvider.ByKeyAsync(input.OriginalCurrency, cancellationToken) ?? throw new StaticEntityNotFoundException<CurrencyEntity>(x => x.Key, input.OriginalCurrency);

		await EnsureGlobalIdsAreNewAsync(input, cancellationToken);

		TransactionEntity transaction = new() {
			GlobalID = input.GlobalId ?? Guid.NewGuid(),
			OwnerGlobalID = ownerGlobalId,
			BankAccount = bankAccount,
			AmountSigned = input.Amount,
			AmountAbs = Math.Abs(input.Amount),
			OriginalAmount = input.OriginalAmount ?? input.Amount,
			OriginalCurrency = originalCurrency,
			Initiated = input.Initiated,
			Finished = input.Finished,
			Status = input.Finished.HasValue ? TransactionStatus.Finished : TransactionStatus.Progressing,
			Source = input.Source,
		};
		await session.SaveAsync(transaction, cancellationToken);

		foreach (TransactionReferenceCreatePublicInput reference in input.References) {
			TransactionReferenceEntity entity = new() {
				GlobalID = reference.GlobalId ?? Guid.NewGuid(),
				Transaction = transaction,
				Label = reference.Label,
				Reference = reference.Reference,
			};
			transaction.References.Add(entity);
			await session.SaveAsync(entity, cancellationToken);
		}

		return TransactionPublicPortable.Create(transaction);
	}

	private async Task EnsureGlobalIdsAreNewAsync(TransactionCreatePublicInput input, CancellationToken cancellationToken) {
		if (input.GlobalId.HasValue && await session.Query<TransactionEntity>().AnyAsync(x => x.GlobalID == input.GlobalId.Value, cancellationToken)) {
			throw new ParameterException<TransactionCreatePublicInput>(input, x => x.GlobalId!, "a transaction with this GlobalId already exists");
		}

		Guid[] globalIds = [.. (input.References ?? []).Where(x => x.GlobalId.HasValue).Select(x => x.GlobalId!.Value)];
		if (globalIds.Length == 0) {
			return;
		}

		ParameterException<TransactionCreatePublicInput>.ThrowIf(
			globalIds.Distinct().Count() != globalIds.Length,
			input,
			x => x.References!,
			"transaction references must have different GlobalIds"
		);

		// One query for all references, however many there are.
		if (await session.Query<TransactionReferenceEntity>().AnyAsync(x => globalIds.Contains(x.GlobalID), cancellationToken)) {
			throw new ParameterException<TransactionCreatePublicInput>(input, x => x.References!, "a transaction reference with this GlobalId already exists");
		}
	}
}