using Microsoft.AspNetCore.Mvc;

namespace Farabank.Controllers;

[ApiController]
[Route("[controller]")]
public class BankAccountsController(ILogger<BankAccountsController> logger) : ControllerBase
{

    private readonly ILogger<BankAccountsController> _logger = logger;

	/// <summary>
	/// Returns list of logged user bank accounts
	/// </summary>
	/// <returns></returns>
	[HttpGet]
	public IEnumerable<string> Get()
	{
		return
		[
			"Sparkasse",
			"N26",
			"Revolut",
			"Paypal",
			"TradeRepublic"
		];
	}
}
