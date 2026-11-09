using Api.Common.Errors;
using Api.DTOs;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/notifications")]
public class NotificationsController : ControllerBase
{
    private readonly INotificationService notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        this.notificationService = notificationService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NotificationDto>>> GetAll(
        [FromQuery] Guid? userId,
        CancellationToken cancellationToken)
    {
        if (userId.HasValue)
        {
            var byUser = await notificationService.GetByUserIdAsync(userId.Value, cancellationToken);
            return Ok(byUser);
        }

        var all = await notificationService.GetAllAsync(cancellationToken);
        return Ok(all);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<NotificationDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var notification = await notificationService.GetByIdAsync(id, cancellationToken);
        if (notification is null)
        {
            throw ApiException.NotFound();
        }

        return Ok(notification);
    }

    [HttpPost]
    public async Task<ActionResult<NotificationDto>> Create(CreateNotificationRequest request, CancellationToken cancellationToken)
    {
        var created = await notificationService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<NotificationDto>> Update(Guid id, UpdateNotificationRequest request, CancellationToken cancellationToken)
    {
        var updated = await notificationService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await notificationService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}