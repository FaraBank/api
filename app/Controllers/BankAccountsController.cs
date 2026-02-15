using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using No1.FaraBank.Api.Config;
using No1.FaraBank.Api.Models;
using No1.FaraBank.Api.Repos;

namespace No1.FaraBank.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class BankAccountsController(BankAccountRepo bankAccountRepo) : ControllerBase {
    [HttpGet]
    [Authorize(Roles ="owner")]
    public IEnumerable<string> Get() {
        return bankAccountRepo
            .Paged(new Pagination<BankAccountEntity>(0, 10, []))
            .Select(x => x.ID.ToString());
    }

    [Authorize(Roles ="owner")]
    [HttpPost]
    public void Post() {
        bankAccountRepo.Persist(new BankAccountEntity {
            Created = NodaTime.SystemClock.Instance.GetCurrentInstant(),
        });
    }
}