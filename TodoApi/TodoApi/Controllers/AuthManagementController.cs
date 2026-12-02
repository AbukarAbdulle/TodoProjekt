using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TodoApi.Configuration;
using TodoListe.Share.DTO;
using TodoListe.Share.DTO.Responses;

namespace TodoApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthManagementController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly JwtConfig _jwtConfig;

    public AuthManagementController(UserManager<IdentityUser> userManager, IOptionsMonitor<JwtConfig> optionsMonitor)
    {
        _userManager = userManager;
        _jwtConfig = optionsMonitor.CurrentValue;
    }

    [HttpPost]
    [Route("Register")]
    public async Task<IActionResult> Register([FromBody] UserRegistrationRequestDTO user)
    {
        // Check if the incoming request is valid
        if (ModelState.IsValid)
        {
            // check if the user with the same email exist
            IdentityUser? existingUser = await _userManager.FindByEmailAsync(user.Email);

            if (existingUser != null)
            {
                return BadRequest(new RegistrationResponse()
                {
                    Success = false,
                    Errors = new List<string>(){
                        "E-Mail-Adresse existiert bereits."
                    }
                });
            }

            IdentityUser newUser = new IdentityUser() { Email = user.Email, UserName = user.Username };
            IdentityResult isCreated = await _userManager.CreateAsync(newUser, user.Password);
            if (isCreated.Succeeded)
            {
                string jwtToken = GenerateJwtToken(newUser);

                return Ok(new RegistrationResponse()
                {
                    Success = true,
                    Token = jwtToken
                });
            }

            return BadRequest(new RegistrationResponse()
            {
                Success = false,
                Errors = isCreated.Errors.Select(x => x.Description).ToList<string?>()
            });
        }

        return BadRequest(new RegistrationResponse()
        {
            Success = false,
            Errors = new List<string?>(){
                "Ungültiger Payload"
            }
        });
    }

    [HttpPost]
    [Route("Login")]
    public async Task<IActionResult> Login([FromBody] UserLoginRequest user)
    {
        if (ModelState.IsValid)
        {
            IdentityUser? existingUser = await _userManager.FindByEmailAsync(user.Email);

            if (existingUser == null)
            {
                return BadRequest(new RegistrationResponse()
                {
                    Success = false,
                    Errors = new List<string>(){
                        "Ungültige Authentifizierungsanfrage"
                    }
                });
            }

            bool isCorrect = await _userManager.CheckPasswordAsync(existingUser, user.Password);
            if (isCorrect)
            {
                string jwtToken = GenerateJwtToken(existingUser);

                return Ok(new RegistrationResponse()
                {
                    Success = true,
                    Token = jwtToken
                });
            }
            else
            {
                // We dont want to give to much information on why the request has failed for security reasons
                return BadRequest(new RegistrationResponse()
                {
                    Success = false,
                    Errors = new List<string>(){
                        "Ungültige Authentifizierungsanfrage"
                    }
                });
            }
        }

        return BadRequest(new RegistrationResponse()
        {
            Success = false,
            Errors = new List<string>(){
                "Ungültiger Payload"
            }
        });
    }



    private string GenerateJwtToken(IdentityUser user)
    {
        JwtSecurityTokenHandler jwtTokenHandler = new JwtSecurityTokenHandler();

        byte[] key = Encoding.ASCII.GetBytes(_jwtConfig.Secret);

        SecurityTokenDescriptor tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim("Id", user.Id),
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            }),
            Expires = DateTime.UtcNow.AddHours(6),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha512Signature)
        };

        SecurityToken token = jwtTokenHandler.CreateToken(tokenDescriptor);

        string jwtToken = jwtTokenHandler.WriteToken(token);

        return jwtToken;


    }
}