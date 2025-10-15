using MediCore.Services;
using MediCore.Data.Model.Dtos;
using MediCore.Data.Model.Requests;
using MediCore.Data.Model.Entities;
using MediCore.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;
using MediCore.Data.Model.DTOs;

namespace MediCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = UserRoles.IT)]  // فقط الـ IT يمكنه استدعاء هذه الأوامر
    public class ItController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly EmailService _emailService;

        public ItController(
            ApplicationDbContext context,
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            EmailService emailService)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _emailService = emailService;
        }

        private async Task EnsureRoleExists(string roleName)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
                await _roleManager.CreateAsync(new IdentityRole(roleName));
        }

        private string GenerateRandomPassword()
        {
            // يمكن تحسين التوليد لاحقًا
            return "Default@123";
        }

        private async Task SendRegistrationEmail(string toEmail, string fullName, string userName, string password)
        {
            var emailBody = $@"
                <p>مرحبًا {fullName},</p>
                <p>تم تسجيل حسابك بنجاح في نظام MediCore.</p>
                <p>اسم المستخدم: <b>{userName}</b></p>
                <p>كلمة المرور: <b>{password}</b></p>
                <p>يرجى تغيير كلمة المرور بعد أول تسجيل دخول.</p>";

            await _emailService.SendEmailAsync(toEmail, "تسجيل حساب MediCore", emailBody);
        }

        [HttpPost("register-manager")]
        public async Task<IActionResult> RegisterManager([FromBody] RegisterManagerDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
            };

            var password = dto.Password ?? GenerateRandomPassword();

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await EnsureRoleExists(UserRoles.Manager);
            await _userManager.AddToRoleAsync(user, UserRoles.Manager);

            var manager = new Manager
            {
                AppUserId = user.Id,
                Name = dto.FullName,
                Address = dto.Address,
                Dob = dto.Dob ?? DateTime.MinValue,
                Salary = dto.Salary ?? 0,
                Phones = dto.Phones
            };

            _context.Managers.Add(manager);
            await _context.SaveChangesAsync();

            // إرسال الإيميل
            await SendRegistrationEmail(dto.Email, dto.FullName, user.UserName, password);

            return Ok(new { UserName = user.UserName, Password = password });
        }

        [HttpPost("register-receptionist")]
        public async Task<IActionResult> RegisterReceptionist([FromBody] RegisterReceptionistDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
            };

            var password = dto.Password ?? GenerateRandomPassword();

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await EnsureRoleExists(UserRoles.Receptionist);
            await _userManager.AddToRoleAsync(user, UserRoles.Receptionist);

            var receptionist = new Receptionist
            {
                AppUserId = user.Id,
                Name = dto.FullName,
                Phones = dto.Phones,
                ManagerId = dto.ManagerId
            };

            _context.Receptionists.Add(receptionist);
            await _context.SaveChangesAsync();

           
            await SendRegistrationEmail(dto.Email, dto.FullName, user.UserName, password);

            return Ok(new { UserName = user.UserName, Password = password });
        }

        [HttpPost("register-doctor")]
        public async Task<IActionResult> RegisterDoctor([FromBody] RegisterDoctorDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new AppUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
            };

            var password = dto.Password ?? GenerateRandomPassword();

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await EnsureRoleExists(UserRoles.Doctor);
            await _userManager.AddToRoleAsync(user, UserRoles.Doctor);

            var doctor = new Doctor
            {
                AppUserId = user.Id,
                Name = dto.FullName,
                Specialization = dto.Specialization,
                Address = dto.Address,
                Gender = dto.Gender,
                Dob = dto.Dob ?? DateTime.MinValue,
                Salary = dto.Salary ?? 0,
                Phones = dto.Phones,
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            // إرسال الإيميل
            await SendRegistrationEmail(dto.Email, dto.FullName, user.UserName, password);

            return Ok(new { UserName = user.UserName, Password = password });
        }




        [HttpGet("accounts")]
        public IActionResult GetAllAccounts()
        {
            var accounts = new
            {
                Doctors = _context.Doctors.ToList(),
                Receptionists = _context.Receptionists.ToList(),
                Patients = _context.Patients.ToList()
            };

            return Ok(accounts);
        }
        [HttpGet("account/filter")]
        public IActionResult GetAccountByRoleAndId(string role, int id, string? name = null)
        {
            if (string.IsNullOrWhiteSpace(role))
                return BadRequest("Role is required.");

            object result = null;

            switch (role.ToLower())
            {
                case "doctor":
                    result = _context.Doctors
                        .FirstOrDefault(d => d.Id == id && (name == null || d.Name.ToLower().Contains(name.ToLower())));
                    break;

                case "receptionist":
                    result = _context.Receptionists
                        .FirstOrDefault(r => r.Id == id && (name == null || r.Name.ToLower().Contains(name.ToLower())));
                    break;

                case "patient":
                    result = _context.Patients
                        .FirstOrDefault(p => p.Id == id && (name == null || p.Name.ToLower().Contains(name.ToLower())));
                    break;

                default:
                    return BadRequest("Invalid role. Use 'doctor', 'receptionist', or 'patient'.");
            }

            if (result == null)
                return NotFound($"No {role} found with the given criteria.");

            return Ok(result);
        }


        [HttpPut("update-patient/{id}")]
        public async Task<IActionResult> UpdatePatient(int id, [FromBody] UpdatePatientDto updated)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound("Patient not found.");

            patient.Name = updated.Name;
            patient.Phone = updated.Phone;
            patient.Location = updated.Location;

            await _context.SaveChangesAsync();
            return Ok("Patient updated.");
        }
        [HttpPut("update-doctor/{id}")]
        public async Task<IActionResult> UpdateDoctor(int id, [FromBody] UpdateDoctorDto updated)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
                return NotFound();

            // تحديث الحقول فقط إذا كانت القيم غير null أو إذا كانت القيم قد تغيرت
            if (!string.IsNullOrEmpty(updated.Name))
                doctor.Name = updated.Name;

            if (!string.IsNullOrEmpty(updated.Address))
                doctor.Address = updated.Address;

            if (!string.IsNullOrEmpty(updated.Gender))
                doctor.Gender = updated.Gender;

            if (updated.Dob.HasValue)
                doctor.Dob = updated.Dob.Value;

            if (updated.Salary.HasValue)
                doctor.Salary = updated.Salary.Value;

            if (!string.IsNullOrEmpty(updated.Phones))
                doctor.Phones = updated.Phones;

            if (!string.IsNullOrEmpty(updated.Specialization))
                doctor.Specialization = updated.Specialization;

            if (updated.ManagerId.HasValue)
                doctor.ManagerId = updated.ManagerId.Value;

            await _context.SaveChangesAsync();

            return Ok(doctor);
        }




        [HttpPut("update-receptionist/{id}")]
        public async Task<IActionResult> UpdateReceptionist(int id, [FromBody] UpdateReceptionistDto updated)
        {
            var receptionist = await _context.Receptionists.FindAsync(id);
            if (receptionist == null)
                return NotFound();

            receptionist.Name = updated.Name;
            receptionist.Phones = updated.Phones;
            receptionist.ManagerId = updated.ManagerId;

            await _context.SaveChangesAsync();

            return Ok(receptionist);
        }

        [HttpDelete("delete-patient/{id}")]
        public async Task<IActionResult> DeletePatient(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound("Patient not found.");

            // 1. إزالة العلاقات من LabRooms
            var labRooms = await _context.LabRooms
                .Where(l => l.PatientId == id)
                .ToListAsync();
            _context.LabRooms.RemoveRange(labRooms);

            // 2. إزالة العلاقات من XrayRooms
            var xrayRooms = await _context.XrayRooms
                .Where(x => x.PatientId == id)
                .ToListAsync();
            _context.XrayRooms.RemoveRange(xrayRooms);

            // 3. حذف المريض
            _context.Patients.Remove(patient);

            await _context.SaveChangesAsync();

            return Ok("Patient and related records deleted successfully.");
        }
        [HttpDelete("delete-doctor/{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null) return NotFound("Doctor not found.");

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return Ok("Doctor deleted.");
        }

        [HttpDelete("delete-receptionist/{id}")]
        public async Task<IActionResult> DeleteReceptionist(int id)
        {
            var receptionist = await _context.Receptionists.FindAsync(id);
            if (receptionist == null) return NotFound("Receptionist not found.");

            _context.Receptionists.Remove(receptionist);
            await _context.SaveChangesAsync();

            return Ok("Receptionist deleted.");
        }
        [HttpPost("send-hospital-report")]
        public async Task<IActionResult> SendHospitalReport([FromBody] ReportRequest request)
        {
            // التحقق من صحة البيانات
            if (request.ManagerId <= 0 || string.IsNullOrWhiteSpace(request.ReportContent))
                return BadRequest("Invalid report data.");

            // إيجاد المدير المطلوب
            var manager = await _context.Managers
                .Include(m => m.AppUser)
                .FirstOrDefaultAsync(m => m.Id == request.ManagerId);

            if (manager == null || manager.AppUser == null)
                return NotFound("Manager not found.");

            // إعداد محتوى البريد
            string subject = "تقرير المستشفى";
            string body = $@"
        <p>مرحبًا {manager.Name},</p>
        <p>تم إرسال تقرير المستشفى بتاريخ: <b>{request.ReportDate:yyyy-MM-dd}</b>.</p>
        <p>محتوى التقرير:</p>
        <blockquote>{request.ReportContent}</blockquote>
        <p>مع تحيات فريق MediCore.</p>";

            // إرسال البريد الإلكتروني
            await _emailService.SendEmailAsync(manager.AppUser.Email, subject, body);

            return Ok("Hospital report sent to manager via email.");
        }
        [AllowAnonymous]

        [HttpPost("register-first-it")]
        public async Task<IActionResult> RegisterFirstIt([FromBody] RegisterItDto dto)
        {
            // ✅ تحقق من وجود حساب بنفس البريد
            var existingUser = await _userManager.FindByEmailAsync(dto.Email);
            if (existingUser != null)
                return BadRequest("A user with this email already exists.");

            var user = new AppUser
            {
                UserName = dto.Email,
                Email = dto.Email,
            };

            var password = dto.Password ?? GenerateRandomPassword();

            var result = await _userManager.CreateAsync(user, password);
            if (!result.Succeeded)
                return BadRequest(result.Errors);

            await EnsureRoleExists(UserRoles.IT);
            await _userManager.AddToRoleAsync(user, UserRoles.IT);

            var it = new It
            {
                AppUserId = user.Id,
                Name = dto.FullName,
                ContactInfo = dto.Email,
                Department = "Admin",
                Salary = 0
            };

            _context.ITStaff.Add(it);
            await _context.SaveChangesAsync();

            return Ok(new { UserName = user.UserName, Password = password });
        }





        


        [HttpPost("send-report-to-manager")]
        public async Task<IActionResult> SendReportToManager([FromBody] SendMessageDto dto)
        {
            var message = new Message
            {
                SenderRole = "IT",
                ReceiverRole = "Manager",
                Subject = dto.Subject,
                Body = dto.Body
            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            
            await _emailService.SendEmailAsync("manager@hospital.com", dto.Subject, dto.Body);

            return Ok("Report has been sent to Manager.");
        }

       
        [HttpPost("add-xray-room")]
        public async Task<IActionResult> AddXrayRoom([FromBody] XrayRoomDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.XrayType) || string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("XrayType and Email are required.");

            var xrayRoom = new XrayRoom
            {
                XrayType = dto.XrayType,
                Email = dto.Email,
            };

            _context.XrayRooms.Add(xrayRoom);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Xray room added successfully.",
                RoomId = xrayRoom.No
            });
        }
        [HttpPost("add-lab-room")]
        public async Task<IActionResult> AddLabRoom([FromBody] LabRoomDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.LabName) || string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("LabName and Email are required.");

            var labRoom = new LabRoom
            {
                LabName = dto.LabName,
                Email = dto.Email,
                Status = "Waiting", // الحالة الافتراضية
                CreatedAt = DateTime.UtcNow
            };

            _context.LabRooms.Add(labRoom);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Lab room added successfully.",
                RoomNo = labRoom.No
            });
        }

    }
}