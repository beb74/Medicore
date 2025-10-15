using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using MediCore.Data.Model;
using MediCore.Data.Model.Dtos;
using MediCore.Helpers;
using MediCore.Services;
using MediCore.Data;
using MediCore.Data.Model.Entities;
using System.Threading.Tasks;

namespace MediCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly JwtTokenService _jwtTokenService;
        private readonly ApplicationDbContext _context;

        public AccountController(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            JwtTokenService jwtTokenService,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _jwtTokenService = jwtTokenService;
            _context = context;
        }

        // -------------------- تسجيل الدخول --------------------
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            AppUser user = null;

            if (!string.IsNullOrEmpty(dto.UserName))
            {
                user = await _userManager.FindByNameAsync(dto.UserName);
            }

            // لو ما وجد المستخدم بـ UserName، جرب بالإيميل
            if (user == null && !string.IsNullOrEmpty(dto.Email))
            {
                user = await _userManager.FindByEmailAsync(dto.Email);
            }

            if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
                return Unauthorized("اسم المستخدم أو كلمة المرور غير صحيحة");

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwtTokenService.GenerateToken(user, roles);

            return Ok(new
            {
                Token = token,
                UserName = user.UserName,
                Roles = roles
            });
        }


        // -------------------- تحقق من وجود الدور --------------------
        private async Task EnsureRoleExists(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }
    }
}
