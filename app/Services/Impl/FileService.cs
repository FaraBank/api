using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Exceptions;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Portables.Protected;
using No1.FaraBank.Api.Services.Core;

namespace No1.FaraBank.Api.Services.Impl;

public class FileService(FileStortageConfig fileStortageConfig, NHibernate.ISession session, IClockContract clock) : ModelServiceBase<FileEntity>(session, clock), IFileContract
{
	async Task<FileEntity?> IFileContract.PersistAsync<TOwnerEntity>(FileUploadInput input, Guid? ownerUserGlobalId, Guid ownerEntityGlobalId, string name, CancellationToken cancellationToken) {
		if (input.File.HasValue() && input.Delete) {
			throw new ArgumentException("While input.Delete is true, input.File is not null.");
		}

		var current = input.GlobalID.HasValue
			? (await this.GetByGlobalIdAsync(input.GlobalID.Value, cancellationToken)) ?? throw new EntityNotFoundException<FileEntity>(input.GlobalID.Value)
			: new FileEntity() { Created = clock.Now() };

		var pathParts = new List<int>(10);
		var hashCode = Math.Abs(current.GlobalID.GetHashCode());
		while (hashCode > 0) {
			pathParts.Add(hashCode % 10);
			hashCode /= 10;
		}

		var pathId = string.Join("/", pathParts);

		current.Updated = clock.Now();
		current.PhysicalPath = $"{fileStortageConfig.PhysicalLocation}/{typeof(TOwnerEntity).Name.GetHashCode()}/{pathId}/{ownerEntityGlobalId}-{name}{Path.GetExtension("input.File.FileName")}";
		await this.PersistAsync(current, cancellationToken);

		return current;
	}
}