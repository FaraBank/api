namespace No1.FaraBank.Api.Modules.LocalizedResource;

public record LocalizedResourceProtectedPortable(long ID, Guid GlobalID, string EntityClass, Guid EntityGlobalID, string Key, string Culture, string Value)
{
	public static LocalizedResourceProtectedPortable Create(LocalizedResourceEntity e) => new(
		e.ID,
		e.GlobalID,
		e.EntityClass,
		e.EntityGlobalID,
		e.Key,
		e.Culture.ToString(),
		e.Value
	);
}