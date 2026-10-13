namespace No1.FaraBank.Api.Modules.LocalizedResource;

public record LocalizedResourceProtectedPortable(long ID, Guid GlobalID, string Key, string Culture, string Value)
{
	public static LocalizedResourceProtectedPortable Create(LocalizedResourceEntity e) => new(
		e.ID,
		e.GlobalID,
		e.Key,
		e.Culture.ToString(),
		e.Value
	);
}