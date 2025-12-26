using Microsoft.AspNetCore.Mvc;
using Chattrix.Domain.Entities;
using Chattrix.Domain.Abstractions;
using System.Security.Cryptography;
using System.Text;

namespace Chattrix.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuthController(IUserRepository userRepository, IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        //try
        //{
            //    // Check if user already exists
            //    var existingUser = await _userRepository.GetUserByEmailAsync(request.Email) ?? 
            //                      await _userRepository.GetUserByUsernameAsync(request.Username);

            //    if (existingUser != null)
            //    {
            //        return BadRequest("User with this email or username already exists");
            //    }

            //    // Create new user
            //    var user = new User
            //    {
            //        Username = request.Username,
            //        Email = request.Email,
            //        PasswordHash = HashPassword(request.Password),
            //        FirstName = request.FirstName,
            //        LastName = request.LastName,
            //        DateOfBirth = request.DateOfBirth,
            //        Gender = request.Gender,
            //        InterestedIn = request.InterestedIn,
            //        PhoneNumber = request.PhoneNumber,
            //        IsEmailVerified = false,
            //        IsPhoneVerified = false,
            //        IsProfileComplete = false,
            //        IsActive = true,
            //        IsPremium = false,
            //        CreatedAt = DateTime.UtcNow,
            //        UpdatedAt = DateTime.UtcNow
            //    };

            //    await _userRepository.AddAsync(user);
            //    await _unitOfWork.SaveChangesAsync();

            //    return Ok(new { message = "User registered successfully", userId = user.UserId });
            //}
            //catch (Exception ex)
            //{
            //    return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            //}
            return null;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        //try
        //{
        //var user = await _userRepository.GetUserByEmailAsync(request.Email) ?? 
        //          await _userRepository.GetUserByUsernameAsync(request.Email);

        //if (user == null || !VerifyPassword(request.Password, user.PasswordHash))
        //{
        //    return Unauthorized("Invalid credentials");
        //}

        //if (!user.IsActive)
        //{
        //    return BadRequest("Account is deactivated");
        //}

        //// Update last active
        //user.LastActive = DateTime.UtcNow;
        //await _unitOfWork.SaveChangesAsync();

        //return Ok(new
        //{
        //    message = "Login successful",
        //    user = new
        //    {
        //        userId = user.UserId,
        //        username = user.Username,
        //        email = user.Email,
        //        firstName = user.FirstName,
        //        lastName = user.LastName,
        //        isProfileComplete = user.IsProfileComplete,
        //        isPremium = user.IsPremium,
        //        location = user.Location != null ? new
        //        {
        //            city = user.Location.City,
        //            state = user.Location.State,
        //            country = user.Location.Country
        //        } : null
        //    }
        //});
        // }
        //catch (Exception ex)
        //{
        //    return StatusCode(500, new { message = "Internal server error", error = ex.Message });
        //}
        return Ok();
    }

    private string HashPassword(string password)
    {
        using (var sha256 = SHA256.Create())
        {
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    private bool VerifyPassword(string password, string hash)
    {
        var hashedPassword = HashPassword(password);
        return hashedPassword == hash;
    }
}

public class RegisterRequest
{
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string InterestedIn { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
