using System.IdentityModel.Tokens.Jwt;
using FluentAssertions;
using HotelAPI.Enum;
using Microsoft.Extensions.Configuration;
using Moq;
using Persistence.Services;

namespace BookingServiceLogicTests
{
    public class TokenServiceTests
    {
        private readonly TokenService _sut;

        public TokenServiceTests()
        {
            var config = new Mock<IConfiguration>();
            config.Setup(c => c["TokenKey"]).Returns(new string('k', 64)); // HMAC-SHA512 needs a 64+ byte key
            config.Setup(c => c["Jwt:Issuer"]).Returns("HotelAPI");
            config.Setup(c => c["Jwt:Audience"]).Returns("HotelApp");
            _sut = new TokenService(config.Object);
        }

        // Rule: The token carries the user's id, name, email and role under the short JWT claim names.
        // Why:  The frontend decodes the token itself: it reads "nameid" for bookings, "unique_name" and
        //       "email" to pre-fill the booking form, and "role" for the admin area. A missing email left
        //       the booking form's email field blank.
        [Fact]
        public void CreateToken_User_IncludesIdNameEmailAndRoleClaims()
        {
            // Arrange
            var user = new Users { UserID = 42, FullName = "sara ahmed", Email = "sara@example.com", Role = UserRole.Customer };

            // Act
            var token = new JwtSecurityTokenHandler().ReadJwtToken(_sut.CreateToken(user));

            // Assert
            var claims = token.Claims.ToDictionary(c => c.Type, c => c.Value);
            claims.Should().Contain("nameid", "42")
                .And.Contain("unique_name", "sara ahmed")
                .And.Contain("email", "sara@example.com")
                .And.Contain("role", UserRole.Customer.ToString());
        }
    }
}
