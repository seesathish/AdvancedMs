using Application.Features.Notifications.Queries;
using AuthLibrary.Attributes;
using AuthLibrary.Constants.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    public class NotificationsController : MyBaseController
    {
        [HttpGet("all")]
        [MustHavePermission(AppService.Notification, AppFeature.Notifications, AppAction.Read)]
        public async Task<IActionResult> GetAllAsync()
        {
            var response = await Sender.Send(new GetAllNotificationsQuery());
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
    }
}
