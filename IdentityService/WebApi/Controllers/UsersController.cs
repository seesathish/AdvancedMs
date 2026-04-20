using Application.Features.Users.Commands;
using Application.Features.Users.Queries;
using AuthLibrary.Attributes;
using AuthLibrary.Constants.Authentication;
using Microsoft.AspNetCore.Mvc;
using ResponseWrapperLib.Models.Requests.Identity;

namespace WebApi.Controllers
{
    [Route("api/[controller]")]
    public class UsersController : MyBaseController<UsersController>
    {
        [HttpPost("register")]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Create)]
        public async Task<IActionResult> RegisterUserAsync([FromBody] UserRegistrationRequest userRegistration)
        {
            #region Validate incoming request
            //var validator = new UserRegistrationRequestValidator();
            //var validationResults = validator.Validate(userRegistration);

            //if (!validationResults.IsValid)
            //{
            //    var errorMessages = new List<string>();
            //    foreach (var error in validationResults.Errors)
            //    {
            //        errorMessages.Add(error.ErrorMessage);
            //    }
            //    return BadRequest(ResponseWrapper.Fail(errorMessages));
            //}
            #endregion

            var response = await Sender.Send(new UserRegistrationCommand { UserRegistration = userRegistration });

            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet("{userId}")]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Read)]
        public async Task<IActionResult> GetUserByIdAync(string userId)
        {
            var response = await Sender.Send(new GetUserByIdQuery { UserId = userId });
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }

        [HttpGet("all")]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Read)]
        public async Task<IActionResult> GetAllUsersAsync()
        {
            var response = await Sender.Send(new GetAllUsersQuery());
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }

        [HttpPut]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Update)]
        public async Task<IActionResult> UpdateUserDetails([FromBody] UpdateUserRequest updateUser)
        {
            var response = await Sender.Send(new UpdateUserCommand { UpdateUser = updateUser });
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }

        [HttpPut("change-password")]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Create)]
        public async Task<IActionResult> ChangeUserPassword([FromBody] ChangePasswordRequest changePassword)
        {
            var response = await Sender.Send(new ChangeUserPasswordCommand { ChangePassword = changePassword });
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }

        [HttpPut("change-status")]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Update)]
        public async Task<IActionResult> ChangeUserStatus([FromBody] ChangeUserStatusRequest changeUserStatus)
        {
            var response = await Sender.Send(new ChangeUserStatusCommand { ChangeUserStatus = changeUserStatus });
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }

        [HttpPut("user-roles")]
        [MustHavePermission(AppService.Identity, AppFeature.Users, AppAction.Update)]
        public async Task<IActionResult> UpdateUserRoles([FromBody] UpdateUserRolesRequest updateUserRoles)
        {
            var response = await Sender
                .Send(new UpdateUserRolesCommand { UpdateUserRoles = updateUserRoles });
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return BadRequest(response);
        }

        [HttpGet("roles/{userId}")]
        [MustHavePermission(AppService.Identity, AppFeature.Roles, AppAction.Read)]
        public async Task<IActionResult> GetRoles(string userId)
        {
            var response = await Sender.Send(new GetUserRolesQuery { UserId = userId });
            if (response.IsSuccessful)
            {
                return Ok(response);
            }
            return NotFound(response);
        }
    }
}
