using MediCore.Data.Model.Dtos;
using MediCore.Data.Model.DTOs;
using MediCore.Data.Model.Entities;
using MediCore.Data.Model.Requests;
using MediCore.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly EmailService _emailService;

    public PatientController(ApplicationDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpPost("request-appointment")]
    public async Task<IActionResult> RequestAppointment([FromBody] AppointmentRequestDto dto)
    {
        try
        {
            var patient = await _context.Patients.FindAsync(dto.PatientId);
            if (patient == null)
                return BadRequest("Patient not found.");

            var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
            if (doctor == null)
                return BadRequest("Doctor not found.");

            var receptionist = await _context.Receptionists.FindAsync(dto.ReceptionistId);
            if (receptionist == null)
                return BadRequest("Receptionist not found.");

            var appointmentRequest = new Appointment
            {
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId,
                ReceptionistId = dto.ReceptionistId,
                Specialization = doctor.Specialization,
                SpecializationRequested = dto.SpecializationRequested,
                IsBooked = false,
                Date = dto.Date, 
                Time = dto.Time,
                Status = "Pending"
            };

            _context.Appointments.Add(appointmentRequest);
            await _context.SaveChangesAsync();

            return Ok("Appointment request submitted successfully.");
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Internal Server Error: {ex.Message}");
        }
    }


    // عرض وصفات المريض
    [HttpGet("Prescriptions/{patientId}")]
    public async Task<IActionResult> GetPrescriptions(int patientId)
    {
        var prescriptions = await _context.Prescriptions
            .Where(p => p.PatientId == patientId)
            .Select(p => new
            {
                p.MedicationName,
                p.Dosage,
                p.Instructions,
                p.DoctorId,
                DoctorName = _context.Doctors
                    .Where(d => d.Id == p.DoctorId)
                    .Select(d => d.Name)
                    .FirstOrDefault()
            })
            .ToListAsync();

        if (!prescriptions.Any())
            return NotFound("No prescriptions found for this patient.");

        return Ok(prescriptions);
    }

    // ✅ إرجاع كل الدكاترة بدون فلترة
    [HttpGet("doctors")]
    public async Task<IActionResult> GetAllDoctors()
    {
        var doctors = await _context.Doctors
            .Select(d => new
            {
                d.Id,
                d.Name,
                d.Specialization
            })
            .ToListAsync();

        if (!doctors.Any())
            return NotFound("No doctors found.");

        return Ok(doctors);
    }

    // ✅ إرجاع كل الريسبشنست بدون فلترة
    [HttpGet("receptionists")]
    public async Task<IActionResult> GetAllReceptionists()
    {
        var receptionists = await _context.Receptionists
            .Select(r => new
            {
                r.Id,
                r.Name,
                
            })
            .ToListAsync();

        if (!receptionists.Any())
            return NotFound("No receptionists found.");

        return Ok(receptionists);
    }

    // ✅ فلترة بيانات الريسبشن حسب الاسم أو الـ ID (اختياري)

}
