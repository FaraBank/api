namespace No1.FaraBank.Api.Exceptions;

[System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.ReadabilityRules", "SA1128:Put constructor initializers on their own line", Justification = "Will be fixed in .editorconfig")]
public class ConfigurationException<T> : Exception
{
	public ConfigurationException() : base($"Configuration of type {typeof(T).Name} could not be found.") {
	}
}