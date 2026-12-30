using No1.FaraBank.Api.Data.Attributes;
using No1.FaraBank.Api.Data.Query;
using No1.NHibernateNodaTime;
using NodaTime;
using System.ComponentModel;

namespace No1.FaraBank.Api.Modules;

[TypeConverter(typeof(EntityTypeConverter))]
public abstract class EntityBase
{
	public virtual long ID { get; set; }

	[UniqueIndex]
	public virtual Guid GlobalID { get; set; } = Guid.NewGuid();

	[NormalIndex]
	public virtual int Version { get; set; }

	public virtual bool SyncForced { get; set; } = false;

	[StorageMethod]
	public virtual Instant Created { get; init; } = SystemClock.Instance.GetCurrentInstant();

	[StorageMethod]
	public virtual Instant Updated { get; set; } = SystemClock.Instance.GetCurrentInstant();

	[StorageMethod]
	public virtual Instant? Deleted { get; set; }
}