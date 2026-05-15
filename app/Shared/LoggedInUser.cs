namespace No1.FaraBank.Api.Shared;

public record LoggedInUser(Guid ID, string Name, string Email, string? Phone);