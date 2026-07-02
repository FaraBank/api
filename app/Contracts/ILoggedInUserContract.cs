using No1.FaraBank.Api.Autofac;
using No1.FaraBank.Api.Shared;

namespace No1.FaraBank.Api.Contracts;

public interface ILoggedInUserContract : IContract
{
	LoggedInUser? GetLoggedInUser();
}