using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebAPI.DTOs;
using WebAPI.Interfaces;
using WebAPI.Models;

namespace WebAPI.Services
{
    public class UserService : IUserService
    {
        private readonly FoodieFiDbContext _context;

        public UserService(FoodieFiDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PublicUserDto>> GetAllUsersAsync()
        {
            var users = await _context.Users.ToListAsync();
            if (!users.Any())
            {
               return new List<PublicUserDto>(); 
            }

            var userDtos = users.Select(u => MapToPublicDto(u));
            return userDtos;
        }

        public async Task<UserDto> GetMyProfileAsync(ClaimsPrincipal userClaims)
        {
            var userId = int.Parse(userClaims.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            if (userId == 0)
            {
                throw new UnauthorizedAccessException("User not authenticated.");
            }
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            return MapToPrivateDto(user);
        }

        public async Task<PublicUserDto> GetUserByIdAsync(int userId)
        {
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();
            if (user == null)
            {
                throw new ArgumentException("User not found.");
            }
            return MapToPublicDto(user);

        }

        public async Task UpdateProfileAsync(int userId, UpdateUserDto dto)
        {
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();
            if (user == null)
            {
                throw new ArgumentException("User not found.");
            }

            // Update user properties
            user.Username = dto.Username ?? user.Username;
            user.Name = dto.Name ?? user.Name;
            user.Height = dto.Height ?? user.Height;
            user.Weight = dto.Weight ?? user.Weight;

            if (dto.DateOfBirth.HasValue)
            {
                user.DateOfBirth = DateOnly.FromDateTime(dto.DateOfBirth.Value); // Convert DateTime to DateOnly 
            }
         

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task<string> UploadProfilePictureAsync(int userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File cannot be null or empty.", nameof(file));
            }
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();

            if (user == null)
            {
                throw new ArgumentException("User not found.");
            }

            if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
            {
                DeletePictureFromDisk(user.ProfilePictureUrl);
            }

            var profilePictureUrl = await SaveFileAsync(file);
            user.ProfilePictureUrl = profilePictureUrl;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return profilePictureUrl ?? throw new Exception("Failed to save profile picture.");
        }

        private static void DeletePictureFromDisk(string relativePath)
        {
            var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", relativePath.TrimStart('/'));
            if (File.Exists(oldFilePath))
            {
                File.Delete(oldFilePath);
            }
        }

        private async Task<string?> SaveFileAsync(IFormFile file)
        {
            var fileExtension = Path.GetExtension(file.FileName); // e.g. .jpg, .png
            var newFileName = $"{Guid.NewGuid()}{fileExtension}"; // Generate a unique file name 
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads"); // C:\path\to\your\project\wwwroot\uploads - directory for uploads

            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir); 
            }

            var filePath = Path.Combine(dir, newFileName); // wwwroot/uploads/{newFileName}

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream); // Copy the file to the server 
            }
            return $"/uploads/{newFileName}";  // Return the relative path to the file

        }

        public async Task RemoveProfilePictureAsync(int userId)
        {
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();
            if (user == null)
            {
                throw new ArgumentException("User not found.");
            }

            if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
            {
                DeletePictureFromDisk(user.ProfilePictureUrl); // Delete the picture from disk if it exists
                user.ProfilePictureUrl = null; // Remove the profile picture URL
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

            }
            else
            {
                throw new ArgumentException("User does not have a profile picture to remove.");
            }
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _context.Users
                .Where(u => u.Id == userId)
                .FirstOrDefaultAsync();
            if (user == null)
            {
                throw new ArgumentException("User not found.");
            }

            if (!string.IsNullOrEmpty(user.ProfilePictureUrl))
            {
               DeletePictureFromDisk(user.ProfilePictureUrl); // Delete the profile picture from disk if it exists
            }
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task FollowAsync(int followerId, int followedId)
        {
            if (followerId == followedId)
            {
                throw new ArgumentException("User cannot follow themselves.");
            }

            var follower = await _context.Users
                .Include(u => u.Followeds)
                .FirstOrDefaultAsync(u => u.Id == followerId); // dohvati korisnika koji zeli pratiti drugog korisnika

            var followed = await _context.Users.FirstOrDefaultAsync(u => u.Id == followedId); // dohvati korisnika kojeg zeli pratiti
            if (follower == null || followed == null)
            {
                throw new Exception("Follower or followed user not found.");
            }

            // Provjeri postoji li vec veza pratitelja i pratjenog korisnika
            if (follower.Followeds.Any(u => u.Id == followedId))
            {
                throw new InvalidOperationException("User is already following this user.");
            }

            follower.Followeds.Add(followed); // dodaj korisnika kojeg prati u listu pratitelja
            await _context.SaveChangesAsync();
        }

        public async Task UnfollowAsync(int followerId, int followedId)
        {
            if (followerId == followedId)
            {
                throw new ArgumentException("User cannot unfollow themselves.");
            }
            var follower = await _context.Users
                .Include(u => u.Followeds)
                .FirstOrDefaultAsync(u => u.Id == followerId); // dohvat korisnika koji zeli prestati pratiti drugog korisnika
            var followed = await _context.Users.FirstOrDefaultAsync(u => u.Id == followedId); // dohvat korisnika kojeg ne zeli pratiti
            if (follower == null || followed == null)
            {
                throw new Exception("Follower or followed user not found.");
            }
            // Provjeri postoji li veza pratitelja i pratjenog korisnika
            if (!follower.Followeds.Any(u => u.Id == followedId))
            {
                throw new InvalidOperationException("User is not following this user.");
            }
            follower.Followeds.Remove(followed); 
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<PublicUserDto>> GetFollowersAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Followers) // Include followers
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var followersDtos = user.Followers.Select(f => MapToPublicDto(f));
            return followersDtos;
        }

        public async Task<IEnumerable<PublicUserDto>> GetFollowingAsync(int userId)
        {
            var user = await _context.Users
                .Include(u => u.Followeds) // Include followed users
                .FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null)
            {
                throw new Exception("User not found.");
            }
            var followingDtos = user.Followeds.Select(f => MapToPublicDto(f));
            return followingDtos;
        }


        private PublicUserDto MapToPublicDto(User user) => new PublicUserDto
        {
            Id = user.Id,
            Username = user.Username,
            ProfilePictureUrl = user.ProfilePictureUrl
        };

        private UserDto MapToPrivateDto(User user) => new UserDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            Name = user.Name,
            Height = user.Height,
            Weight = user.Weight,
            DateOfBirth = user.DateOfBirth?.ToDateTime(TimeOnly.MinValue), 
            ProfilePictureUrl = user.ProfilePictureUrl
        };

      
    }
}
