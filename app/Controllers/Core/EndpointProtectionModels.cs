namespace No1.FaraBank.Api.Controllers.Core;

public enum EndpointProtectionModels
{
	/// <summary>
	///     Users who are manager of application and has role `Manager`. They can access to all resources.
	/// </summary>
	Protected = 0,

	/// <summary>
	///     .
	/// </summary>
	Public = 2,
}