using No1.FaraBank.Api.Data.Attributes;
using No1.NHibernateNodaTime;
using NodaTime;

namespace No1.FaraBank.Api.Models.Core;

public abstract class EntityBase
{
	public virtual long ID { get; set; }

	[UniqueIndexAttribute]
	public virtual Guid GlobalID { get; set; } = Guid.NewGuid();

	[NormalIndexAttribute]
	public virtual int Version { get; set; }

	public virtual bool SyncForced { get; set; } = false;

	[StorageMethod(StorageMethods.Compact)]
	public virtual Instant Created { get; set; } = SystemClock.Instance.GetCurrentInstant();

	[StorageMethod(StorageMethods.Compact)]
	public virtual Instant Updated { get; set; } = SystemClock.Instance.GetCurrentInstant();

	[NormalIndexAttribute]
	[StorageMethod(StorageMethods.Compact)]
	public virtual Instant? Deleted { get; set; }
}