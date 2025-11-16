using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Repos;

namespace No1.FaraBank.Api.Controllers;

/// <summary>
/// 
/// </summary>
/// <param name="logger"></param>
/// <param name="bankAccountRepo"></param>
[ApiController]
[Route("[controller]")]
public class BankAccountsController(ILogger<BankAccountsController> logger, BankAccountRepo bankAccountRepo)
    : ControllerBase
{
    private readonly ILogger<BankAccountsController> _logger = logger;

    /// <summary>
    /// Returns list of logged user bank accounts
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public IEnumerable<string> Get()
    {
        return bankAccountRepo
            .Paged(new Pagination<BankAccountEntity>(0, 10, []))
            .Select(x => x.ID.ToString());
    }

    /// <summary>
    /// 
    /// </summary>
    [HttpPost]
    public void Post()
    {
        bankAccountRepo.Persist(new BankAccountEntity
        {
            Created = NodaTime.SystemClock.Instance.GetCurrentInstant(),
        });
    }
}