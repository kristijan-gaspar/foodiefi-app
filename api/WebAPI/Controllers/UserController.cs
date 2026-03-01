using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebAPI.DTOs;
using WebAPI.Interfaces;

namespace WebAPI.Controllers
{
    [Route("api/user")]
    [ApiController]
    [Authorize] // Ensure that the controller requires authentication
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                return Ok(new {users ,Success = true });
            }

            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching users.", Details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMyProfile()
        {
            try
            {
                var userProfile = await _userService.GetMyProfileAsync(User);
                return Ok(userProfile);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { ex.Message, Success = false });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching the profile.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserById(int userId)
        {
            try
            {
                var user = await _userService.GetUserByIdAsync(userId);
                return Ok(new { user, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching the user.", Details = ex.Message, Success = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProfile( [FromBody] UpdateUserDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var userId = GetUserIdFromClaims(User); 
                await _userService.UpdateProfileAsync(userId, dto);
                return Ok(new { Message = "Profile updated successfully.", Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while updating the profile.", Details = ex.Message, Success = false });
            }
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteUser()
        {
            try
            {
                var userId = GetUserIdFromClaims(User);
                await _userService.DeleteUserAsync(userId);
                return Ok(new { Message = "User deleted successfully.", Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while deleting the user.", Details = ex.Message });
            }
        }

        [HttpPost("picture")]
        public async Task<IActionResult> UploadProfilePicture(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { Message = "No file uploaded." });
            }
            try
            {
                var userId = GetUserIdFromClaims(User);
                var url = await _userService.UploadProfilePictureAsync(userId, file);
                return Ok(new { Message = "Profile picture uploaded successfully.", Url = url, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while uploading the profile picture.", Details = ex.Message, Success = false });
            }
        }

        [HttpDelete("picture")]
        public async Task<IActionResult> RemoveProfilePicture()
        {
            try
            {
                var userId = GetUserIdFromClaims(User);
                await _userService.RemoveProfilePictureAsync(userId);
                return Ok(new { Message = "Profile picture removed successfully.", Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while removing the profile picture.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("followers")]
        public async Task<IActionResult> GetFollowers()
        {
            try
            {
                var userId = GetUserIdFromClaims(User); 
                var followers = await _userService.GetFollowersAsync(userId);
                return Ok(new { followers, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching followers.", Details = ex.Message, Success = false });
            }
        }

        [HttpGet("following")]
        public async Task<IActionResult> GetFollowing()
        {
            try
            {
                int userId = GetUserIdFromClaims(User); 
                var following = await _userService.GetFollowingAsync(userId);
                return Ok(new { following, Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while fetching following users.", Details = ex.Message, Success = false });
            }
        }

        [HttpPost("follow/{userId}")]
        public  async Task<IActionResult> FollowUser( int userId)
        {
            try
            {
                int followerId = GetUserIdFromClaims(User); // Extract the follower's ID from the claims
                await _userService.FollowAsync(followerId, userId);
                return Ok(new { Message = "User followed successfully.", Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while following the user.", Details = ex.Message, Success = false });
            }
        }

        [HttpPost("unfollow/{userId}")]
        public async Task<IActionResult> UnfollowUser( int userId)
        {
            try
            {
                int followerId = GetUserIdFromClaims(User); // Extract the follower's ID from the claims
                await _userService.UnfollowAsync(followerId, userId);
                return Ok(new { Message = "User unfollowed successfully.", Success = true });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { ex.Message, Success = false});
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = "An error occurred while unfollowing the user.", Details = ex.Message, Success = false });
            }
        }

        private int GetUserIdFromClaims(ClaimsPrincipal userClaims)
        {
            var userIdClaim = userClaims.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out int userId))
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }
            return userId;
        }
    }
}
