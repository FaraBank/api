using NHibernate.Linq;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Modules.BankAccount;
using No1.FaraBank.Api.Modules.Currency;
using No1.FaraBank.Api.Modules.TransactionReference;
using No1.FaraBank.Api.Services.Core;
using NodaTime;

namespace No1.FaraBank.Api.Modules.Transaction;

public class TransactionCoreService(Nession session, IClockContract clock, ICurrencyCoreContract currencyProvider) : ModelServiceBase<TransactionEntity>(session), ITransactionCoreContract
{
	async Task<TransactionEntity> ITransactionCoreContract.CreateAsync(Guid ownerGlobalId, TransactionCreatePublicInput input, CancellationToken cancellationToken) {
		ArgumentNullException.ThrowIfNull(input);
		ParameterException<TransactionCreatePublicInput>.ThrowIf(
			input.OriginalAmount.HasValue != input.OriginalCurrency is not null,
			input,
			x => x.OriginalAmount!,
			$"{nameof(input.OriginalAmount)} and {nameof(input.OriginalCurrency)} must be provided together"
		);

		// Accounts of other users are reported as not found.
		BankAccountEntity bankAccount = await session.Query<BankAccountEntity>().Where(x => x.GlobalID == input.BackAccountGlobalId && x.OwnerGlobalID == ownerGlobalId).SingleOrDefaultAsync(cancellationToken)
			?? throw new StaticEntityNotFoundException<BankAccountEntity>(input.BackAccountGlobalId, ownerGlobalId);

		CurrencyEntity originalCurrency = input.OriginalCurrency is null
			? bankAccount.Currency
			: await currencyProvider.ByKeyAsync(input.OriginalCurrency, cancellationToken) ?? throw new StaticEntityNotFoundException<CurrencyEntity>(x => x.Key, input.OriginalCurrency);

		TransactionReferenceCreatePublicInput[] references = [.. input.References ?? []];
		await EnsureGlobalIdsAreNewAsync(input, references, cancellationToken);

		Instant now = clock.Now("TransactionCreate");
		TransactionEntity transaction = new() {
			GlobalID = input.GlobalId ?? Guid.NewGuid(),
			OwnerGlobalID = ownerGlobalId,
			BankAccount = bankAccount,
			AmountSigned = input.Amount,
			AmountAbs = Math.Abs(input.Amount),
			OriginalAmount = input.OriginalAmount ?? input.Amount,
			OriginalCurrency = originalCurrency,
			Initialized = input.Initiated,
			Finished = input.Completed,
			Status = input.Completed.HasValue ? TransactionStatus.Finished : TransactionStatus.Progressing,
			Source = input.Source,
			Created = now,
			Updated = now,
		};
		await session.SaveAsync(transaction, cancellationToken);

		foreach (TransactionReferenceCreatePublicInput reference in references) {
			TransactionReferenceEntity entity = new() {
				GlobalID = reference.GlobalId ?? Guid.NewGuid(),
				Transaction = transaction,
				Label = reference.Label,
				Reference = reference.Reference,
				Created = now,
				Updated = now,
			};
			transaction.References.Add(entity);
			await session.SaveAsync(entity, cancellationToken);
		}

		return transaction;
	}

	private async Task EnsureGlobalIdsAreNewAsync(TransactionCreatePublicInput input, TransactionReferenceCreatePublicInput[] references, CancellationToken cancellationToken) {
		if (input.GlobalId.HasValue && await session.Query<TransactionEntity>().AnyAsync(x => x.GlobalID == input.GlobalId.Value, cancellationToken)) {
			throw new ParameterException<TransactionCreatePublicInput>(input, x => x.GlobalId!, "a transaction with this GlobalId already exists");
		}

		HashSet<Guid> referenceGlobalIds = [];
		foreach (Guid globalId in references.Where(x => x.GlobalId.HasValue).Select(x => x.GlobalId!.Value)) {
			if (!referenceGlobalIds.Add(globalId) || await session.Query<TransactionReferenceEntity>().AnyAsync(x => x.GlobalID == globalId, cancellationToken)) {
				throw new ParameterException(globalId, nameof(input.References), "a transaction reference with this GlobalId already exists");
			}
		}
	}
}