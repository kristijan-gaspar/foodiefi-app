using System.Security.Claims;
using WebAPI.DTOs;

namespace WebAPI.Interfaces
{
    public interface IUserService
    {
        public Task<IEnumerable<PublicUserDto>> GetAllUsersAsync(); // Dohvati sve korisnike
        public Task<PublicUserDto> GetUserByIdAsync(int userId); // Dohvati korisnika po ID-u
        public Task<UserDto> GetMyProfileAsync(ClaimsPrincipal user); // Dohvati moj profil
        public Task  UpdateProfileAsync(int userId, UpdateUserDto dto); // Ažuriraj profil korisnika
        public Task DeleteUserAsync(int userId); // Obriši korisnika
        public Task<string> UploadProfilePictureAsync(int userId, IFormFile file); // Postavi sliku profila
        public Task RemoveProfilePictureAsync(int userId); // Ukloni sliku profila
        Task<IEnumerable<PublicUserDto>> GetFollowersAsync(int userId);     // Tko mene prati
        Task<IEnumerable<PublicUserDto>> GetFollowingAsync(int userId);     // Koga ja pratim
        Task FollowAsync(int followerId, int followedId);                   // Prati korisnika
        Task UnfollowAsync(int followerId, int followedId);                 // Odpraćivanje korisnika
    }


}

