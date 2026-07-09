namespace No1.FaraBank.Api.Contracts;

public interface IOwnedEntity
{
	public Guid OwnerGlobalID { get; set; }
}