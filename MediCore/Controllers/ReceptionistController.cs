using MediCore.Data.Model.Dtos;
using MediCore.Data.Model.Entities;
using MediCore.Data.Model.Requests;
using MediCore.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using MediCore.Services;

[ApiController]
[Route("api/[controller]")]
public class ReceptionistController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly EmailService _emailService;

    public ReceptionistController(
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

    private string GenerateRandomPassword(int length = 12)
    {
        const string valid = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890!@#$%^&*()_+";
        StringBuilder res = new StringBuilder();
        using (var rng = RandomNumberGenerator.Create())
        {
            byte[] uintBuffer = new byte[sizeof(uint)];
            while (res.Length < length)
            {
                rng.GetBytes(uintBuffer);
                uint num = BitConverter.ToUInt32(uintBuffer, 0);
                res.Append(valid[(int)(num % (uint)valid.Length)]);
            }
        }
        return res.ToString();
    }

    private async Task EnsureRoleExists(string roleName)
    {
        if (!await _roleManager.RoleExistsAsync(roleName))
        {
            await _roleManager.CreateAsync(new IdentityRole(roleName));
        }
    }

    [HttpPost("register-patient")]
    public async Task<IActionResult> RegisterPatient([FromBody] RegisterPatientDto dto)
    {
        var user = new AppUser
        {
            UserName = dto.Email,
            Email = dto.Email
        };

        var password = string.IsNullOrWhiteSpace(dto.Password) ? GenerateRandomPassword() : dto.Password;

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return BadRequest(result.Errors);

        await EnsureRoleExists(UserRoles.Patient);
        await _userManager.AddToRoleAsync(user, UserRoles.Patient);

        var patient = new Patient
        {
            AppUserId = user.Id,
            Name = dto.FullName,
            Email=dto.Email,
            Phone = dto.Phone,
            Gender = dto.Gender,
            Location = dto.Location,
            Specialization = dto.Specialization
        };

        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();

        // إرسال البريد الإلكتروني بعد تسجيل المريض
        await _emailService.SendEmailAsync(
            toEmail: user.Email,
            subject: "Welcome to MediCore",
            body: $"Hello {dto.FullName},\n\nYou have been registered successfully.\n\nUsername: {user.UserName}\nPassword: {password}"
        );

        return Ok(new
        {
            UserName = user.UserName,
            Password = password,
            Message = "Patient registered successfully"
        });
    }

    [HttpPost("confirm-appointment")]
    public async Task<IActionResult> ConfirmAppointment([FromBody] AppointmentDto dto)
    {
        var appointment = await _context.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId);

        if (appointment == null)
            return BadRequest("Appointment request not found.");

        var receptionist = await _context.Receptionists.FindAsync(dto.ReceptionistId);
        if (receptionist == null)
            return BadRequest("Receptionist not found.");

        // تحديث بيانات الموعد وتأكيده
        appointment.Date = dto.Date;
        appointment.Time = dto.Time;
        appointment.ReceptionistId = dto.ReceptionistId;
        appointment.IsBooked = true;

        await _context.SaveChangesAsync();

        // إرسال إ
        var subject = "تأكيد حجز موعد - MediCore";
        var body = $@"
        مرحبًا {appointment.Patient.Name},<br/>
        تم تأكيد موعدك مع الطبيب {appointment.Doctor.Name} بتاريخ {appointment.Date:yyyy-MM-dd} الساعة {appointment.Time}.<br/>
        التخصص: {appointment.Specialization}<br/>
        شكراً لاستخدامك MediCore.";

        await _emailService.SendEmailAsync(appointment.Patient.Email, subject, body);

        return Ok("Appointment confirmed and email sent to patient.");
    }

    [HttpGet("pending-appointments")]
    public async Task<IActionResult> GetAllPendingAppointments()
    {
        var pendingAppointments = await _context.Appointments
            .Where(a => a.Status == "Pending")
            .Select(a => new
            {
                a.Id,
                a.PatientId,
                PatientName = _context.Patients
                    .Where(p => p.Id == a.PatientId)
                    .Select(p => p.Name)
                    .FirstOrDefault(),

                a.DoctorId,
                DoctorName = _context.Doctors
                    .Where(d => d.Id == a.DoctorId)
                    .Select(d => d.Name)
                    .FirstOrDefault(),

                a.SpecializationRequested,
                a.Specialization,
                a.Date,
                a.Time,
                a.IsBooked,
                a.Status
            })
            .ToListAsync();

        if (!pendingAppointments.Any())
        {
            return NotFound("There are no pending appointments.");
        }

        return Ok(pendingAppointments);
    }



    [HttpDelete("delete-appointment/{id}")]
    public async Task<IActionResult> DeleteAppointmentByReceptionist(int id)
    {
        var appointment = await _context.Appointments.FindAsync(id);

        if (appointment == null)
        {
            return NotFound("Appointment not found.");
        }

        // تأكد أن الموعد في الحالة التي يُسمح بحذفها (مثلاً: pending فقط)
        if (appointment.Status != "Pending")
        {
            return BadRequest("Only pending appointments can be deleted by receptionist.");
        }

        _context.Appointments.Remove(appointment);
        await _context.SaveChangesAsync();

        return Ok("Appointment deleted successfully.");
    }


    [HttpGet("available-rooms")]
    public async Task<IActionResult> GetAvailableRooms()
    {
        var availableRooms = await _context.Rooms
            .Where(r => r.IsAvailable)
            .Select(r => r.Id)
            .ToListAsync();

        return Ok(availableRooms);
    }
    [HttpGet("patients")]
    public async Task<IActionResult> GetAllPatients()
    {
        var patients = await _context.Patients
            .Include(p => p.AppUser)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Phone,
                p.Location,
                Email = p.AppUser.Email
            })
            .ToListAsync();

        if (!patients.Any())
            return NotFound("No patients found.");

        return Ok(patients);
    }

    [HttpPost("add-room")]
    public async Task<IActionResult> AddRoom([FromBody] RoomDtos dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RoomNumber) || dto.Cost <= 0)
            return BadRequest("RoomNumber and valid Cost are required.");

        var room = new Room
        {
            RoomNumber = dto.RoomNumber,
            Cost = dto.Cost,
            IsAvailable = dto.IsAvailable,
            ReceptionistId = dto.ReceptionistId,
            PatientId = dto.PatientId
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            Message = "Room added successfully.",
            RoomId = room.Id
        });
    }
}
