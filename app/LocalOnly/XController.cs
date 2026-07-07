using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Contracts.Security;

namespace No1.FaraBank.Api.LocalOnly;

[Route("Test/x")]
[ApiController]
public class XController(IAuthorizationCache authorizationCache) : ControllerBase
{
	[AllowAnonymous]
	[HttpPost(nameof(ClearAuthorizationCache))]
	public void ClearAuthorizationCache() => authorizationCache.ClearCache();
}