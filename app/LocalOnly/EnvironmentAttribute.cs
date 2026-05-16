namespace No1.FaraBank.Api.LocalOnly;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class EnvironmentAttribute(string[] includedEnvironments, string[] excludedEnvironments) : Attribute()
{
	public string[] IncludedEnvironments { get; } = includedEnvironments;

	public string[] ExcludedEnvironments { get; } = excludedEnvironments;
}