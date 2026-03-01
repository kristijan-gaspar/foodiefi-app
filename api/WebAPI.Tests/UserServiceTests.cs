using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Tests
{
    public class UserServiceTests
    {
        private FoodieFiDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<FoodieFiDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // svaki put nova baza
                .Options;

            return new FoodieFiDbContext(options);
        }


        [Fact]
        public async Task UpdateProfileAsync_UpdatesFieldsCorrectly() // Test for updating user profile
        {

            using var context = GetInMemoryDbContext(); // using statement for context to ensure disposal

            var user = new User
            {
                Id = 1,
                Email = "ana@example.com",
                Username = "ana",
                Name = "Ana",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123"
            };

            context.Users.Add(user);
            context.SaveChanges();

            var dto = new UpdateUserDto
            {
                Username = "newUsername",
                Name = "Nova Ana",
                Height = 170,
                Weight = 65,
                DateOfBirth = new DateTime(2000, 1, 1)
            };

            var service = new UserService(context);
            await service.UpdateProfileAsync(1, dto);

            var updated = context.Users.First();
            Assert.Equal("newUsername", updated.Username);
            Assert.Equal("Nova Ana", updated.Name);
            Assert.Equal(170, updated.Height);
            Assert.Equal(65, updated.Weight);
            Assert.Equal(new DateOnly(2000, 1, 1), updated.DateOfBirth);
        }


        [Fact]
        public async Task UploadProfilePictureAsync_Throws_WhenFileIsEmpty() // Test for uploading profile picture with an empty file
        {

            using var context = GetInMemoryDbContext(); 
            context.Users.Add(new User
            {
                Id = 1,
                Email = "ana@example.com",
                Username = "ana",
                Name = "Ana",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123"
            });
            context.SaveChanges();

            var fakeFile = new FormFile(Stream.Null, 0, 0, "Data", "empty.jpg"); // file.Length == 0

            var service = new UserService(context);

            var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
                service.UploadProfilePictureAsync(1, fakeFile));

            Assert.Equal("File cannot be null or empty. (Parameter 'file')", ex.Message);
        }


        [Fact]
        public async Task FollowAsync_AddsFollowedUser() // Test for following a user
        {
            using var context = GetInMemoryDbContext();

            var user1 = new User
            {
                Id = 1,
                Email = "ana@example.com",
                Username = "ana",
                Name = "Ana",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123",
                Followeds = new List<User>()
            };

            var user2 = new User
            {
                Id = 2,
                Email = "marko@example.com",
                Username = "marko",
                Name = "Marko",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123"
            };

            context.Users.AddRange(user1, user2);
            context.SaveChanges();

            var service = new UserService(context);
            await service.FollowAsync(user1.Id, user2.Id);

            var updated = context.Users.Include(u => u.Followeds).First(u => u.Id == user1.Id); // Get Ana's updated user
            Assert.Single(updated.Followeds); // Check that Ana follows one user
            Assert.Equal(2, updated.Followeds.First().Id); // Check that Ana follows Marko
        }

        [Fact]
        public async Task GetFollowingAsync_ReturnsFollowedUsers() // Test for getting followed users
        {

            using var context = GetInMemoryDbContext(); // using statement for context to ensure disposal

            var ana = new User
            {
                Id = 1,
                Email = "ana@example.com",
                Username = "ana",
                Name = "Ana",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123",
                Followeds = new List<User>()
            };

            var marko = new User
            {
                Id = 2,
                Email = "marko@example.com",
                Username = "marko",
                Name = "Marko",
                PasswordHash = "hashedPassword123",
                PasswordSalt = "salt123"
            };

            ana.Followeds.Add(marko); // Ana follows Marko

            context.Users.AddRange(ana, marko); // Add both users to the context
            context.SaveChanges(); // Save changes to the in-memory database

            var service = new UserService(context);
            var result = await service.GetFollowingAsync(ana.Id); // Get users that Ana follows

            Assert.Single(result); // Ana follows one user (marko)  
            Assert.Equal("marko", result.First().Username); // Check that the followed user is Marko
        }
    }


}
