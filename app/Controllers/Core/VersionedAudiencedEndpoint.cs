namespace No1.FaraBank.Api.Controllers.Core;

public abstract record VersionedAudiencedEndpoint(int Version, EndpointVersionAudience Audience)
{
	internal static readonly VersionedAudiencedEndpoint[] Versions = [Version1Manager.Instance, Version1Owner.Instance, Version1Public.Instance,];

	public string UrlPrefix => $"v{this.Version}/{this.Audience}";

	public string NamespaceKeyPeriodSurrounded => $".Version{this.Version}.";

	public string Name => $"Version{this.Version}{this.Audience}";

	public sealed record Version1Manager : VersionedAudiencedEndpoint
	{
		public const string Prefix = $"v1/{nameof(EndpointVersionAudience.Manager)}";

		public static readonly Version1Manager Instance = new();

		private Version1Manager() : base(1, EndpointVersionAudience.Manager) {
		}
	}

	public sealed record Version1Owner : VersionedAudiencedEndpoint
	{
		public const string Prefix = $"v1/{nameof(EndpointVersionAudience.Owner)}";

		public static readonly Version1Owner Instance = new();

		private Version1Owner() : base(1, EndpointVersionAudience.Owner) {
		}
	}

	public sealed record Version1Public : VersionedAudiencedEndpoint
	{
		public const string Prefix = $"v1/{nameof(EndpointVersionAudience.Public)}";

		public static readonly Version1Public Instance = new();

		private Version1Public() : base(1, EndpointVersionAudience.Public) {
		}
	}
}