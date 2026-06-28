namespace No1.FaraBank.Api.Services.Security.Authz;

/// <summary>
/// Represents a service reference found in an authorization expression.
///
/// Example:
///
/// @IBankAccountRepository.Load($bankAccountId)
///
/// ServiceName = "IBankAccountRepository"
/// VariableName = "IBankAccountRepository"
/// ServiceType = typeof(IBankAccountRepository).
/// </summary>
internal sealed class ServiceToken
{
	public string ServiceName { get; }

	public string VariableName { get; }

	public Type ServiceType { get; }

	public ServiceToken(
		string serviceName,
		Type serviceType) {
		this.ServiceName = serviceName;
		this.VariableName = serviceName;
		this.ServiceType = serviceType;
	}
}