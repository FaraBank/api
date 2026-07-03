namespace No1.FaraBank.Api.Controllers.Core;

public abstract record VersionedAudiencedEndpoint(int Version, EndpointProtectionModels Audience)
{
	internal static readonly VersionedAudiencedEndpoint[] Versions = [Version1Protected.Instance, Version1Public.Instance,];

	public string UrlPrefix => $"v{this.Version}/{this.Audience}";

	public string NamespaceKeyPeriodSurrounded => $".Version{this.Version}.";

	public string Name => $"Version{this.Version}{this.Audience}";

	public sealed record Version1Protected : VersionedAudiencedEndpoint
	{
		public const string Prefix = $"v1/{nameof(EndpointProtectionModels.Protected)}";

		public static readonly Version1Protected Instance = new();

		private Version1Protected() : base(1, EndpointProtectionModels.Protected) {
		}
	}

	public sealed record Version1Public : VersionedAudiencedEndpoint
	{
		public const string Prefix = $"v1/{nameof(EndpointProtectionModels.Public)}";

		public static readonly Version1Public Instance = new();

		private Version1Public() : base(1, EndpointProtectionModels.Public) {
		}
	}
}