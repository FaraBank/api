namespace No1.FaraBank.Api.Controllers.Core;

public enum EndpointVersionAudience
{
	/// <summary>
	/// Users who are manager of application and has role `Manager`. They can access to all resources.
	/// </summary>
	Manager = 0,

	/// <summary>
	/// Users who are customer of the application and has not specific role. They can only access to the resources they own.
	/// </summary>
	Owner = 1,

	/// <summary>
	/// .
	/// </summary>
	Public = 2,
}