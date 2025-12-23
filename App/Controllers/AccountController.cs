using App.Accounts;
using App.Consts;
using App.Dto;
using App.Exceptions;
using App.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;

namespace App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(IAccountService accountService, IOutputCacheStore cache) : BaseController
{
    private async Task CheckIsAccountForUser(int id)
    {
        var userId = UserId;

        if (userId == null)
            throw new BusinessRuleException("Access Denied", 403);

        if (!await accountService.IsAccountForUserAsync(userId.Value, id))
            throw new BusinessRuleException("Access Denied", 403);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Customer)]
    public async Task<ActionResult<Account>> CreateAccount(AccountCreationRequest request)
    {
        var userId = UserId!;

        request.UserId = userId.Value;

        var account = await accountService.CreateAccountAsync(request);

        await cache.EvictByTagAsync("accounts", default);

        return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
    }

    [HttpGet("{id}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Customer}")]
    public async Task<ActionResult<Account>> GetAccount(int id)
    {
        if (!IsAdmin())
            await CheckIsAccountForUser(id);

        try
        {
            var account = await accountService.GetAccountAsync(id);

            if (account == null)
                return NotFound(new { error = $"Account with ID {id} not found" });

            return Ok(account);
        }
        catch (Exception ex)
        {
            return StatusCode(400, new { error = "An error occurred while retrieving the account", ex.Message });
        }
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    [OutputCache(Duration = 3600, PolicyName = "AuthCache", Tags = ["accounts"])]
    [EnableRateLimiting("LowLimiting")]
    public async Task<ActionResult<List<Account>>> GetAllAccounts()
    {
        Console.WriteLine("Get all accounts");

        var accounts = await accountService.GetAllAccountsAsync();

        return Ok(accounts);
    }

    [HttpGet("{id}/Balance")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Customer}")]
    public async Task<ActionResult<decimal>> GetBalance(int id)
    {
        if (!IsAdmin())
            await CheckIsAccountForUser(id);

        var balance = await accountService.GetAccountBalance(id);

        return Ok(balance);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> UpdateAccount(int id, UpdateAccountRequest request)
    {
        if (!IsAdmin())
            await CheckIsAccountForUser(id);

        await accountService.UpdateAccountAsync(id, request);

        await cache.EvictByTagAsync("accounts", default);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        await accountService.DeleteAccountAsync(id);

        await cache.EvictByTagAsync("accounts", default);

        return NoContent();
    }

    [HttpPost("{id}/Deposit")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> Deposit(int id, DepositWithdrawRequest request)
    {
        await CheckIsAccountForUser(id);

        await accountService.DepositAsync(id, request);

        await cache.EvictByTagAsync("accounts", default);

        return Ok(new { message = $"Successfully deposited {request.Amount:C} to account {id}" });
    }

    [HttpPost("{id}/Withdraw")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> Withdraw(int id, DepositWithdrawRequest request)
    {
        await CheckIsAccountForUser(id);

        await accountService.WithdrawAsync(id, request);

        await cache.EvictByTagAsync("accounts", default);

        return Ok(new { message = $"Successfully withdrew {request.Amount:C} from account {id}" });
    }

    [HttpPost("{id}/Transfer")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> Transfer(int id, TransferRequest request)
    {
        await CheckIsAccountForUser(id);

        await accountService.TransferAsync(id, request.ToAccountId, request);

        await cache.EvictByTagAsync("accounts", default);

        return Ok($"Successfully transferred {request.Amount:C} from account {id} to account {request.ToAccountId}");
    }

    [HttpGet("AddChildToGroup/{parentId}/{childId}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Customer}")]
    public async Task<IActionResult> AddChildToCompositeAsync(int parentId, int childId)
    {
        await accountService.AddChildToCompositeAsync(parentId, childId);

        await cache.EvictByTagAsync("accounts", default);

        return Ok();
    }

    [HttpGet("RemoveChildFromGroup/{parentId}/{childId}")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Customer}")]
    public async Task<IActionResult> RemoveChildFromGroupAsync(int parentId, int childId)
    {
        await accountService.RemoveChildFromCompositeAsync(parentId, childId);

        await cache.EvictByTagAsync("accounts", default);

        return Ok();
    }

    [HttpGet("Leaf")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<Account>>> GetLeafAccounts()
    {
        var accounts = await accountService.GetLeafAccountsAsync();

        return Ok(accounts);
    }

    [HttpGet("{id}/Interest")]
    [Authorize(Roles = $"{Roles.Admin},{Roles.Customer}")]
    public async Task<ActionResult<decimal>> GetInterest(int id)
    {
        if (!IsAdmin())
            await CheckIsAccountForUser(id);

        var balance = await accountService.GetInterest(id);

        return Ok(balance);
    }
}