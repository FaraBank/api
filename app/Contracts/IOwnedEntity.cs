namespace No1.FaraBank.Api.Contracts;

public interface IOwnedEntity
{
	Guid OwnerGlobalID { get; }
}