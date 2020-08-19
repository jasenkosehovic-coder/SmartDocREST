using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using SmartDoc.Models;
using JwtRegisteredClaimNames = Microsoft.IdentityModel.JsonWebTokens.JwtRegisteredClaimNames;

namespace SmartDoc.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private IConfiguration _config;
        private readonly SmartDocContext _context;

        public LoginController(IConfiguration config, SmartDocContext context)
        {
            _config = config;
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public IActionResult Login(string username, string password)
        {
            IActionResult response = Unauthorized();
            var user = _context.Korisnici.Where(e => e.KorisnickoIme == username && e.Lozinka == password).SingleOrDefault();
            if (user != null)
            {
                response = Ok(new { token = GenerateJSONWebToken(user) });
            }
            return response;
        }

        // GET: api/Login/GetCurrentUser/2
        [Authorize]
        [HttpGet("GetCurrentUser/{id}")]
        public IActionResult GetCurrentUser(int id)
        {
            var doc = from a in _context.Korisnici
                      join b in _context.Odjeli on a.Odjel equals b.Sifra
                      where a.Id == id && a.Aktivan == true
                      select new
                      {
                          id = a.Id,
                          name = a.ImePrezime,
                          email = a.Mail,
                          mobile = a.Telefon,
                          address = a.Adresa,
                          department = a.Odjel,
                          specialization = a.Specijalizacija,
                          img = a.Slika,
                          date = a.VrijemeKreiranja,
                          gender = a.Pol,
                      };

            return Ok(doc);
        }

        // PUT: api/Login/logout/2
        [Authorize]
        [HttpPut("Logout/{id}")]
        public IActionResult logout(int id)
        {
            var user = _context.Korisnici.Where(e => e.Id == id && e.Aktivan == true).SingleOrDefault();
            if (user != null)
            {
                user.Prijavljen = false;
                _context.SaveChanges();
                return Ok();
            }
            return NotFound();
        }

        [HttpPost]
        public IActionResult login()
        {
            IActionResult response = Unauthorized();
            var header = Request.Headers["Authorization"];
            if (header.ToString().StartsWith("Basic"))
            {
                var credValue = header.ToString().Substring("Basic ".Length).Trim();
                string[] userAndPass = Encoding.UTF8.GetString(Convert.FromBase64String(credValue)).Split(":");
                var user = _context.Korisnici.Where(e => e.KorisnickoIme == userAndPass[0] && e.Lozinka == userAndPass[1] && e.Aktivan == true).SingleOrDefault();
                if (user != null)
                {
                    user.Prijavljen = true;
                    user.ZadnjaPrijava = DateTime.Now;
                    _context.SaveChanges();

                    string rola = "";
                    if (user.Administrator)
                        rola = "Administrator";
                    else if (user.Doktor)
                        rola += " Doktor";
                    else
                        rola += user.Funkcija;

                    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                    var claimsData = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, user.KorisnickoIme),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    };

                    var token = new JwtSecurityToken(
                        issuer: _config["Jwt:Issuer"],
                        audience: _config["Jwt:Audiance"],
                        claims: claimsData,
                        notBefore: DateTime.Now,
                        expires: DateTime.Now.AddMinutes(30),
                        signingCredentials: credentials);

                    response = Ok(new
                    {
                        token = new JwtSecurityTokenHandler().WriteToken(token),
                        expiration = token.ValidTo,
                        currentUser = user.KorisnickoIme,
                        typeOfUser = rola,
                        imePrezime = user.ImePrezime,
                        admin = user.Administrator,
                        doktor = user.Doktor,
                        id = user.Id

                    });
                }
            }

            return response;
        }

        private string GenerateJSONWebToken(Korisnici user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claimsData = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, user.KorisnickoIme),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
                    };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audiance"],
                claims: claimsData,
                notBefore: DateTime.Now,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [Authorize]
        [HttpGet("GetUserValue")]
        public ActionResult<IEnumerable<Korisnici>> Get()
        {
            return _context.Korisnici.ToList();
        }
    }
}