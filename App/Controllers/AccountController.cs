using App.Accounts;
using App.Requests;
using App.Services;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(AccountService accountService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Account>> CreateAccount(AccountCreationRequest request)
    {
        try
        {
            var account = await accountService.CreateAccountAsync(request);
            return CreatedAtAction(nameof(GetAccount), new { id = account.Id }, account);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { error = "An error occurred while creating the account", details = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Account>> GetAccount(int id)
    {
        try
        {
            var account = await accountService.GetAccountAsync(id);
            if (account == null)
                return NotFound(new { error = $"Account with ID {id} not found" });

            return Ok(account);
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { error = "An error occurred while retrieving the account", details = ex.Message });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<Account>>> GetAllAccounts()
    {
        try
        {
            var accounts = await accountService.GetAllAccountsAsync();

            return Ok(accounts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "An error occurred while retrieving accounts", details = ex.Message });
        }
    }

    [HttpGet("holder/{holderName}")]
    public async Task<ActionResult<List<Account>>> GetAccountsByHolder(string holderName)
    {
        try
        {
            var accounts = await accountService.GetAccountsByHolderAsync(holderName);
            return Ok(accounts);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "An error occurred while retrieving accounts", details = ex.Message });
        }
    }

    [HttpGet("{id}/balance")]
    public async Task<ActionResult<decimal>> GetBalance(int id)
    {
        var balance = await accountService.GetAccountBalance(id);

        return Ok(balance);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateAccount(int id, UpdateAccountRequest request)
    {
        try
        {
            await accountService.UpdateAccountAsync(id, request);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { error = "An error occurred while updating the account", details = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAccount(int id)
    {
        try
        {
            await accountService.DeleteAccountAsync(id);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { error = "An error occurred while deleting the account", details = ex.Message });
        }
    }

    [HttpPost("{id}/deposit")]
    public async Task<IActionResult> Deposit(int id, DepositWithdrawRequest request)
    {
        await accountService.DepositAsync(id, request.Amount);

        return Ok(new { message = $"Successfully deposited {request.Amount:C} to account {id}" });
    }

    [HttpPost("{id}/withdraw")]
    public async Task<IActionResult> Withdraw(int id, DepositWithdrawRequest request)
    {
        await accountService.WithdrawAsync(id, request.Amount);

        return Ok(new { message = $"Successfully withdrew {request.Amount:C} from account {id}" });
    }

    [HttpPost("{id}/transfer")]
    public async Task<IActionResult> Transfer(int id, TransferRequest request)
    {
        try
        {
            await accountService.TransferAsync(id, request.ToAccountId, request.Amount);
            return Ok(new
            {
                message =
                    $"Successfully transferred {request.Amount:C} from account {id} to account {request.ToAccountId}"
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500,
                new { error = "An error occurred while processing the transfer", details = ex.Message });
        }
    }

    [HttpGet("AddChildToGroup/{parentId}/{childId}")]
    public async Task<IActionResult> AddChildToCompositeAsync(int parentId, int childId)
    {
        await accountService.AddChildToCompositeAsync(parentId, childId);

        return Ok();
    }

    [HttpGet("RemoveChildFromGroup/{parentId}/{childId}")]
    public async Task<IActionResult> RemoveChildFromGroupAsync(int parentId, int childId)
    {
        await accountService.RemoveChildFromCompositeAsync(parentId, childId);

        return Ok();
    }

    [HttpGet("Leaf")]
    public async Task<ActionResult<List<Account>>> GetLeafAccounts()
    {
        var accounts = await accountService.GetLeafAccountsAsync();

        return Ok(accounts);
    }
}