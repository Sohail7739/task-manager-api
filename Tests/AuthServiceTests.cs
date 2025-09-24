using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManagerAPI.Data;
using TaskManagerAPI.Models.DTOs;
using TaskManagerAPI.Services;
using Xunit;

namespace TaskManagerAPI.Tests
{
    public class AuthServiceTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            var configuration = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    {"JwtSettings:SecretKey", "YourSuperSecretKeyThatIsAtLeast32CharactersLong!"},
                    {"JwtSettings:Issuer", "TaskManagerAPI"},
                    {"JwtSettings:Audience", "TaskManagerAPI"},
                    {"JwtSettings:ExpiryHours", "24"}
                })
                .Build();

            _authService = new AuthService(_context, configuration);
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_ValidUser_ReturnsAuthResponse()
        {
            // Arrange
            var registrationDto = new UserRegistrationDto
            {
                Email = "test@example.com",
                Password = "password123",
                FirstName = "John",
                LastName = "Doe"
            };

            // Act
            var result = await _authService.RegisterAsync(registrationDto);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Token);
            Assert.Equal(registrationDto.Email, result.User.Email);
            Assert.Equal(registrationDto.FirstName, result.User.FirstName);
            Assert.Equal(registrationDto.LastName, result.User.LastName);
        }

        [Fact]
        public async System.Threading.Tasks.Task RegisterAsync_DuplicateEmail_ReturnsNull()
        {
            // Arrange
            var registrationDto = new UserRegistrationDto
            {
                Email = "test@example.com",
                Password = "password123",
                FirstName = "John",
                LastName = "Doe"
            };

            await _authService.RegisterAsync(registrationDto);

            // Act
            var result = await _authService.RegisterAsync(registrationDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
        {
            // Arrange
            var registrationDto = new UserRegistrationDto
            {
                Email = "test@example.com",
                Password = "password123",
                FirstName = "John",
                LastName = "Doe"
            };

            await _authService.RegisterAsync(registrationDto);

            var loginDto = new UserLoginDto
            {
                Email = "test@example.com",
                Password = "password123"
            };

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.NotNull(result.Token);
            Assert.Equal(loginDto.Email, result.User.Email);
        }

        [Fact]
        public async System.Threading.Tasks.Task LoginAsync_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            var loginDto = new UserLoginDto
            {
                Email = "test@example.com",
                Password = "wrongpassword"
            };

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.Null(result);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
