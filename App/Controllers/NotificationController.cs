using App.Consts;
using App.Facades;
using App.Notifications;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationController(NotificationFacade facade) : BaseController
{
    [HttpPost("{id}/Add-Notifier")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> AddNotifier(int id, NotifierType notifierType)
    {
        await facade.AddNotifier(UserId!.Value, id, notifierType);

        return Ok();
    }

    [HttpPost("{id}/Remove-Notifier")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<IActionResult> RemoveNotifier(int id, NotifierType notifierType)
    {
        await facade.RemoveNotifier(UserId!.Value, id, notifierType);

        return Ok();
    }
}

/*
[ApiController]
[Route("api/[controller]")]
public class NotificationController(INotificationService notificationService, IAccountService accountService)
    : BaseController
{
    private async Task CheckIsAccountForUser(int id)
    {
        var userId = UserId;

        if (userId == null)
            throw new BusinessRuleException("Access Denied", 403);

        if (!await accountService.IsAccountForUserAsync(userId.Value, id))
            throw new BusinessRuleException("Access Denied", 403);
    }

    [HttpPost("{id}/Add-Notifier")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<ActionResult> AddNotifier(int id, NotifierType notifierType)
    {
        await CheckIsAccountForUser(id);

        await notificationService.Add(id, notifierType);

        return Ok();
    }

    [HttpPost("{id}/Remove-Notifier")]
    [Authorize(Roles = Roles.Customer)]
    public async Task<ActionResult> RemoveNotifier(int id, NotifierType notifierType)
    {
        await CheckIsAccountForUser(id);

        await notificationService.Remove(id, notifierType);

        return Ok();
    }
}*/