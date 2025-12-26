using Chattrix.Domain.Abstractions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Chattrix.Domain.Entities;
using TLAB.Domain.Models.RequestModel;
using TLAB.Domain.Models.ResponseModel;

namespace Chattrix.Controllers
{
    [Authorize]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Produces("application/json")]
    [Route("api/[controller]/[action]")]
    public class UserController : BaseController
    {
        public readonly IUserRepository _userService;
        private readonly JWTAuthManager _jWTAuthManager;

        public UserController(IUserRepository userInterface, JWTAuthManager jWTAuthManager)
        {
            _userService = userInterface;
            _jWTAuthManager = jWTAuthManager; // Assign the injected JWTAuthManager
        }

        [HttpPost]
        public IActionResult ResetPassword([FromBody] PasswordChangeRequest reqModel)
        {
            if (reqModel == null)
                return BadRequest(new ResponseModel<string>("Invalid request payload."));

            var userGuidId = _jWTAuthManager.auth.GuidId;
            if (string.IsNullOrWhiteSpace(userGuidId))
            {
                return BadRequest(new ResponseModel<string>("Unauthorized access."));
            }

            var isUpdated = _userService.ResetUserPassword(userGuidId, reqModel.OldPassword, reqModel.NewPassword);
            if (isUpdated)
            {
                var user = _userService.GetUserByGuidId(userGuidId);
                return Ok(new ResponseModel<object>(new
                {
                    user.UserId,
                    user.Email,
                    Message = "Password updated successfully"
                }));
            }

            return BadRequest(new ResponseModel<string>("Failed to update password"));
        }

        //[HttpGet]
        //public IActionResult GetUserRoleList()
        //{
        //    var userRoleList = _userService.GetUserRoleList();
        //    if (userRoleList == null)
        //    {
        //        return NotFound(new ResponseModel<string>("User not found."));
        //    }
        //    return Ok(new ResponseModel<List<UserRole>>(userRoleList));
        //}

        [HttpGet]
        public IActionResult GetUserInfo()
        {
            var userGuidId = _jWTAuthManager.auth.GuidId;
            if (string.IsNullOrWhiteSpace(userGuidId))
            {
                return BadRequest(new ResponseModel<string>("Unauthorized access."));
            }

            var userInfo = _userService.GetUserInfoByGuidId(userGuidId);
            if (userInfo == null)
            {
                return NotFound(new ResponseModel<string>("User not found."));
            }

            return Ok(new ResponseModel<UserInfoResponseModel>(userInfo));
        }

        [HttpPost]
        public IActionResult UpdateUserInfo([FromBody] UpdateUserRequest reqModel)
        {
            if (reqModel == null)
                return BadRequest(new ResponseModel<string>("Invalid request payload."));

            var userGuidId = _jWTAuthManager.auth.GuidId;
            if (string.IsNullOrWhiteSpace(userGuidId))
            {
                return BadRequest(new ResponseModel<string>("Unauthorized access."));
            }

            var success = _userService.UpdateUserInfo(userGuidId, reqModel);

            if (!success)
            {
                return BadRequest(new ResponseModel<string>("Failed to update user information."));
            }

            return Ok(new ResponseModel<string>("User information updated successfully."));
        }

    }
}
