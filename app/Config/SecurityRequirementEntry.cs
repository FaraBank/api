using Microsoft.AspNetCore.Authorization;
using No1.FaraBank.Api.Exceptions;
using System.Text.Json;

namespace No1.FaraBank.Api.Config;

public record SecurityRequirementEntry(string Name, string Class, string Data)
{
	private readonly Lazy<IAuthorizationRequirement> instance = new(() =>
		WrongTypeException<IAuthorizationRequirement>.As(() => {
			var type = WrongTypeException<Type>.As(() => Type.GetType(Class));
			return JsonSerializer.Deserialize(Data, type);
		})
	);

	public IAuthorizationRequirement Instance => this.instance.Value;
}