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
            var user = _context.User.Where(e => e.UserName == username && e.Password == password).SingleOrDefault();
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
            var doc = from a in _context.User
                      join b in _context.Department on a.DepartmentId equals b.Code into ab
                      from b in ab.DefaultIfEmpty()
                      join c in _context.Company on a.CompanyId equals c.Id
                      join d in _context.Title on a.TitleId equals d.Code into ad
                      from d in ad.DefaultIfEmpty()
                      where a.Id == id && a.Active == true
                      select new
                      {
                          id = a.Id,
                          userName = a.UserName,
                          name = a.Name,
                          email = a.Email,
                          mobile = a.Phone,
                          address = a.Address,
                          departmentBS = b.NameBs,
                          departmentEN = b.NameEn,
                          specialization = a.Specialization,
                          date = a.CreationDate,
                          gender = a.Gender,
                          company = c.Name,
                          titleBS = d.NameBs,
                          titleEN = d.NameEn,
                          img = a.Image,
                          image = c.Image,
                      };

            return Ok(doc.SingleOrDefault());
        }

        // PUT: api/Login/logout/2
        [Authorize]
        [HttpPut("Logout/{id}")]
        public IActionResult logout(int id)
        {
            var user = _context.User.Where(e => e.Id == id && e.Active == true).SingleOrDefault();
            if (user != null)
            {
                user.LoggedIn = false;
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
                var user = _context.User.Where(e => e.UserName == userAndPass[0] && e.Password == userAndPass[1] && e.Active == true).SingleOrDefault();
                if (user != null)
                {
                    user.LoggedIn = true;
                    user.LastLogIn = DateTime.Now;
                    _context.SaveChanges();

                    var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
                    var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                    var claimsData = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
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
                        admin = user.Admin,
                        doctor = user.Doctor,
                        companyId = user.CompanyId,
                        id = user.Id

                    });
                }
            }

            return response;
        }

        private string GenerateJSONWebToken(User user)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claimsData = new[] {
                        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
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
        public ActionResult<IEnumerable<User>> Get()
        {
            return _context.User.ToList();
        }
    }
}