using No1.FaraBank.Api.Global;

namespace No1.FaraBank.Api.Contracts;

public interface ILoggedInUserContract
{
	LoggedInUser? GetLoggedInUser();
}