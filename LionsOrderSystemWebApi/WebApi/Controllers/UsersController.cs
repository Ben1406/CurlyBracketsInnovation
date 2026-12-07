using WebApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public UsersController()
    {
        _dbContext = new AppDbContext(new DbContextOptions<AppDbContext>());
    }

    [HttpPost("ValidateUser")]
    public async Task<ActionResult<List<Brugere>>> ValidateUser(Brugere bruger)
    {
        try
        {
            var brugere = _dbContext.Brugere.Where(a => a.initialer == bruger.initialer).ToList();
            if (brugere.Count != 1 || !VerifyPassword(bruger.adgangskode, brugere[0].adgangskode))
            {
                return await Task.FromResult(NotFound(null));
            }

            brugere[0].adgangskode = "";
            return await Task.FromResult(Ok(brugere));
        }
        catch (Exception ex)
        {
            Log.Write($"Fejlede under ValidateUser: {ex}");
            return NotFound("Fejlede under ValidateUser");
        }
    }

    // Brug 'https://emn178.github.io/online-tools/sha256.html' for at generere krypteret adgangskode i databasen
    // > Input Enconding = UTF-8
    // > Output Encoding = Hex (Lower Case)
    // > Indtast brugerens adgangskode (f.eks. 1234 og tilføj altid #LIONS) = 1234#LIONS

    private bool VerifyPassword(string loginAdgangskode, string brugerKrypteretAdgangskode)
    {
        var salt = "#LIONS";
        var loginBytes = Encoding.UTF8.GetBytes(loginAdgangskode + salt);
        var loginKrypteretAdgangskode = Convert.ToHexString(SHA256.HashData(loginBytes));

        var match = loginKrypteretAdgangskode.ToLower() == brugerKrypteretAdgangskode.ToLower();
        return match;
    }
}
