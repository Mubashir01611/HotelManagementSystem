using System.Security.Cryptography;
using System.Text;
using Application.DTOs.Booking;
using Application.DTOs.User;
using Application.Exceptions;
using Application.Interfaces;
using AutoMapper;
using FluentAssertions;
using HotelAPI.IRepository.User;
using Moq;
using Persistence.Services;

namespace BookingServiceLogicTests
{
    // Covers the sign-in rules: accounts are identified by email, not by name.
    // Not covered here: the email lookup itself (trim, lower-case, soft-delete filter) lives in
    // UserRepository and runs as an EF query, so it needs an integration test against a real database.
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _users = new();
        private readonly Mock<ITokenService> _tokens = new();
        private readonly UserService _sut;

        public UserServiceTests()
        {
            _tokens.Setup(t => t.CreateToken(It.IsAny<Users>())).Returns<Users>(u => $"token-for-{u.UserID}");
            _sut = new UserService(_users.Object, Mock.Of<IMapper>(), _tokens.Object);
        }

        private static Users MakeUser(int id, string email, string password, string name = "guest")
        {
            using var hmac = new HMACSHA512();
            return new Users
            {
                UserID = id,
                FullName = name,
                Email = email,
                PasswordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password)),
                PasswordSalt = hmac.Key,
            };
        }

        // ═══════════════════════════════════════════════════════════════
        // Login
        // ═══════════════════════════════════════════════════════════════

        // Rule: A user signs in with their email and password and gets a token for that account.
        // Why:  This replaced name-based sign-in; the token must belong to the account that was looked up.
        [Fact]
        public async Task Login_CorrectEmailAndPassword_ReturnsTokenForAccount()
        {
            // Arrange
            _users.Setup(r => r.GetActiveByEmailAsync("sara@example.com"))
                .ReturnsAsync([MakeUser(7, "sara@example.com", "secret123", "sara ahmed")]);

            // Act
            var result = await _sut.Login(new LoginDto { Email = "sara@example.com", UserPassword = "secret123" });

            // Assert
            result.Token.Should().Be("token-for-7");
            result.Email.Should().Be("sara@example.com");
            result.FullName.Should().Be("sara ahmed");
        }

        // Rule: A wrong password is rejected with the same message as an unknown email.
        // Why:  Different messages would tell an attacker which emails have accounts.
        [Fact]
        public async Task Login_WrongPassword_ThrowsInvalidEmailOrPassword()
        {
            // Arrange
            _users.Setup(r => r.GetActiveByEmailAsync("sara@example.com"))
                .ReturnsAsync([MakeUser(7, "sara@example.com", "secret123")]);

            // Act
            var act = () => _sut.Login(new LoginDto { Email = "sara@example.com", UserPassword = "wrong-one" });

            // Assert
            await act.Should().ThrowAsync<BadRequestException>().WithMessage("Invalid email or password.");
            _tokens.Verify(t => t.CreateToken(It.IsAny<Users>()), Times.Never);
        }

        // Rule: An email with no active account is rejected with the generic message.
        [Fact]
        public async Task Login_UnknownEmail_ThrowsInvalidEmailOrPassword()
        {
            // Arrange
            _users.Setup(r => r.GetActiveByEmailAsync(It.IsAny<string>())).ReturnsAsync([]);

            // Act
            var act = () => _sut.Login(new LoginDto { Email = "nobody@example.com", UserPassword = "secret123" });

            // Assert
            await act.Should().ThrowAsync<BadRequestException>().WithMessage("Invalid email or password.");
        }

        // Rule: When older data holds several accounts with one email, the account whose password matches signs in.
        // Why:  Emails were not unique before sign-in moved to email; taking the first row would lock
        //       the other owners out, or sign someone in to the wrong account.
        // Note: The matching account is deliberately second in the list.
        [Fact]
        public async Task Login_SharedEmail_SignsInAccountWhosePasswordMatches()
        {
            // Arrange
            _users.Setup(r => r.GetActiveByEmailAsync("shared@example.com")).ReturnsAsync(
            [
                MakeUser(1, "shared@example.com", "first-password"),
                MakeUser(2, "shared@example.com", "second-password"),
            ]);

            // Act
            var result = await _sut.Login(new LoginDto { Email = "shared@example.com", UserPassword = "second-password" });

            // Assert
            result.Token.Should().Be("token-for-2");
        }

        // ═══════════════════════════════════════════════════════════════
        // AddUser (sign-up)
        // ═══════════════════════════════════════════════════════════════

        // Rule: Sign-up is refused when an active account already uses the email.
        // Why:  The email is the sign-in identifier, so new duplicates would make accounts ambiguous.
        [Fact]
        public async Task AddUser_EmailAlreadyUsed_ThrowsConflictAndSavesNothing()
        {
            // Arrange
            _users.Setup(r => r.EmailExists("sara@example.com")).ReturnsAsync(true);

            // Act
            var act = () => _sut.AddUser(new CreateUserDto { FullName = "Sara", Email = "sara@example.com", Password = "secret123" });

            // Assert
            await act.Should().ThrowAsync<ConflictException>();
            _users.Verify(r => r.AddAsync(It.IsAny<Users>()), Times.Never);
        }

        // Rule: A new email creates the account with the email trimmed and lower-cased, and the user can then sign in.
        // Why:  Sign-in compares lower-cased emails; a mixed-case stored email would only match by accident.
        [Fact]
        public async Task AddUser_NewEmail_SavesNormalizedEmailAndUsablePassword()
        {
            // Arrange
            Users? saved = null;
            _users.Setup(r => r.EmailExists(It.IsAny<string>())).ReturnsAsync(false);
            _users.Setup(r => r.AddAsync(It.IsAny<Users>())).Callback<Users>(u => saved = u);

            // Act
            await _sut.AddUser(new CreateUserDto { FullName = "Sara Ahmed", Email = "  Sara@Example.com ", Password = "secret123" });

            // Assert
            saved.Should().NotBeNull();
            saved!.Email.Should().Be("sara@example.com");
            using var hmac = new HMACSHA512(saved.PasswordSalt);
            saved.PasswordHash.Should().Equal(hmac.ComputeHash(Encoding.UTF8.GetBytes("secret123")));
        }

        // Rule: Two people may share a name; only the email has to be unique.
        // Why:  Before this change sign-up refused a second "Ali Khan".
        [Fact]
        public async Task AddUser_NameUsedByAnotherAccount_StillCreatesAccount()
        {
            // Arrange
            _users.Setup(r => r.EmailExists("ali.two@example.com")).ReturnsAsync(false);

            // Act
            await _sut.AddUser(new CreateUserDto { FullName = "Ali Khan", Email = "ali.two@example.com", Password = "secret123" });

            // Assert
            _users.Verify(r => r.AddAsync(It.Is<Users>(u => u.FullName == "ali khan")), Times.Once);
        }

        // ═══════════════════════════════════════════════════════════════
        // CreateGuest (staff adds a guest while booking)
        // ═══════════════════════════════════════════════════════════════

        // Rule: Staff cannot add a guest whose email already belongs to an account.
        [Fact]
        public async Task CreateGuest_EmailAlreadyUsed_ThrowsConflict()
        {
            // Arrange
            _users.Setup(r => r.EmailExists("guest@example.com")).ReturnsAsync(true);

            // Act
            var act = () => _sut.CreateGuest(new NewGuestDto { FullName = "Guest", Email = "Guest@Example.com" });

            // Assert
            await act.Should().ThrowAsync<ConflictException>();
            _users.Verify(r => r.AddAsync(It.IsAny<Users>()), Times.Never);
        }

        // ═══════════════════════════════════════════════════════════════
        // RestoreUser
        // ═══════════════════════════════════════════════════════════════

        // Rule: A deleted account cannot be restored while an active account uses its email.
        // Why:  Restoring it would create two active accounts with one sign-in email.
        [Fact]
        public async Task RestoreUser_EmailTakenByActiveAccount_ThrowsConflictAndStaysDeleted()
        {
            // Arrange
            var deleted = MakeUser(5, "sara@example.com", "secret123");
            deleted.IsDeleted = true;
            _users.Setup(r => r.GetByIdIncludingDeletedAsync(5)).ReturnsAsync(deleted);
            _users.Setup(r => r.EmailExists("sara@example.com")).ReturnsAsync(true);

            // Act
            var act = () => _sut.RestoreUser(5);

            // Assert
            await act.Should().ThrowAsync<ConflictException>();
            deleted.IsDeleted.Should().BeTrue();
            _users.Verify(r => r.UpdateAsync(It.IsAny<Users>()), Times.Never);
        }

        // Rule: A deleted account whose email is free is restored.
        [Fact]
        public async Task RestoreUser_EmailFree_RestoresAccount()
        {
            // Arrange
            var deleted = MakeUser(5, "sara@example.com", "secret123");
            deleted.IsDeleted = true;
            deleted.DeletedAt = DateTime.UtcNow;
            _users.Setup(r => r.GetByIdIncludingDeletedAsync(5)).ReturnsAsync(deleted);
            _users.Setup(r => r.EmailExists("sara@example.com")).ReturnsAsync(false);

            // Act
            await _sut.RestoreUser(5);

            // Assert
            _users.Verify(r => r.UpdateAsync(It.Is<Users>(u => u.UserID == 5 && !u.IsDeleted && u.DeletedAt == null)), Times.Once);
        }
    }
}
