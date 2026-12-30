using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts;
using Swashbuckle.AspNetCore.Annotations;

namespace No1.FaraBank.Api.Controllers.X;

[Route("x/x")]
[ApiController]
[Tags("X")]
public class XController(IAuthorizationCache authorizationCache) : ControllerBase
{
	[AllowAnonymous]
	[HttpPost(nameof(ClearAuthorizationCache))]
	[SwaggerOperation(OperationId = "ClearAuthorizationCache")]
	public void ClearAuthorizationCache() {
		authorizationCache.ClearCache();
	}
}