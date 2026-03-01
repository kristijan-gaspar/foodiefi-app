using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WebAPI.DTOs;
using WebAPI.Models;
using WebAPI.Services;

namespace WebAPI.Tests
{
    public class AuthServiceTests
    {
        private FoodieFiDbContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<FoodieFiDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString()) // svaki put nova baza
                .Options;

            return new FoodieFiDbContext(options);
        }

        [Fact]
        public async Task LoginUserAsync_ReturnsEmpty_WhenEmailDoesNotExist() // Test for login with non-existing email
        {

            var config = new ConfigurationBuilder().AddInMemoryCollection([]).Build();
            using var context = GetInMemoryDbContext();

            var service = new AuthService(context, config);

            var loginDto = new LoginDto
            {
                Email = "notfound@example.com",
                Password = "somepass"
            };

            var result = await service.LoginUserAsync(loginDto);

            Assert.Equal(string.Empty, result);
        }

        [Fact]
        public async Task RegisterUserAsync_ThrowsException_WhenEmailInvalid() // Test for invalid email during registration
        {

            var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string>()).Build();
            using var context = GetInMemoryDbContext();

            var service = new AuthService(context, config);

            var registerDto = new RegisterDto
            {
                Email = "test@gmail.com", // nije @algebra.hr
                Username = "testuser",
                Name = "Test Ime",
                Password = "nekaLozinka123"
            };

            await Assert.ThrowsAsync<ArgumentException>(() => service.RegisterUserAsync(registerDto));
        }
    }
}
