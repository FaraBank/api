using No1.FaraBank.Api.Contracts;
using No1.FaraBank.Api.Global;

namespace No1.FaraBank.Api.Services;

public class LoggedInUserService : ILoggedInUserContract
{
	LoggedInUser? ILoggedInUserContract.GetLoggedInUser()
	{
		throw new NotImplementedException();
	}
}