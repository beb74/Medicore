using Microsoft.AspNetCore.Mvc;
using MediCore.Data;
using MediCore.Data.Model;
using Microsoft.EntityFrameworkCore;
using MediCore.Data.Model.Entities;
using MediCore.Data.Model.Dtos;
using MediCore.Data.Model.Requests;
using MediCore.Services; // افترضت مسار خدمة الإيميل
using System.Threading.Tasks;
using MediCore.Services;
using MediCore.Data.Model.DTOs;
using Microsoft.AspNetCore.Components.Forms;

namespace MediCore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public DoctorController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet("PatientDetails/{patientId}")]
        public IActionResult GetPatientDetails(int patientId)
        {
            var patient = _context.Patients
                .Include(p => p.Room)
                .Include(p => p.LabRooms)
                .Include(p => p.XrayRooms)
                .FirstOrDefault(p => p.Id == patientId);

            if (patient == null)
                return NotFound("Patient not found");

            var patientDto = new PatientDetailsDto
            {
                Id = patient.Id,
                Ssn = patient.Ssn,
                Name = patient.Name,
                Phone = patient.Phone,
                Gender = patient.Gender,
                Location = patient.Location,
                Specialization = patient.Specialization,
                Email = patient.Email,

                Room = patient.Room != null ? new RoomDto
                            {
                                Id = patient.Room.Id,
                                RoomNumber = patient.Room.RoomNumber,
                            } : null,

                            LabRooms = patient.LabRooms != null && patient.LabRooms.Any()
                                ? patient.LabRooms.Select(l => new MediCore.Data.Model.Dtos.LabRoomDto
                                {
                                    No = l.No,
                                    LabName = l.LabName,
                                    Email = l.Email 
                                }).ToList()
                                : null,

                            XrayRooms = patient.XrayRooms != null && patient.XrayRooms.Any()
                                ? patient.XrayRooms.Select(x => new MediCore.Data.Model.Dtos.XrayRoomDto
                                {
                                    No = x.No,
                                    XrayType = x.XrayType,
                                    Email = x.Email 
                                }).ToList()
                                : null
                        };

            return Ok(patientDto);
        }

        [HttpPost("PrescribeTreatment")]
        public async Task<IActionResult> PrescribeTreatment([FromForm] PrescriptionDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var patient = await _context.Patients.FindAsync(dto.PatientId);
            var doctor = await _context.Doctors.FindAsync(dto.DoctorId);

            if (patient == null || doctor == null)
                return BadRequest("Doctor or Patient not found");

            var prescription = new Prescription
            {
                MedicationName = dto.MedicationName,
                Dosage = dto.Dosage,
                Instructions = dto.Instructions,
                PatientId = dto.PatientId,
                DoctorId = dto.DoctorId
            };

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            
            if (!string.IsNullOrEmpty(dto.PatientEmail))
            {
                var subject = "Prescription from your doctor";
                var body = $"Dear {patient.Name},\nYou have a new prescription:\n" +
                           $"Medication: {dto.MedicationName}\nDosage: {dto.Dosage}\nInstructions: {dto.Instructions}";

                await _emailService.SendEmailAsync(dto.PatientEmail, subject, body);
            }

            return Ok("Prescription successfully created and email sent to the specified address.");
        }

    }







    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public TestController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("requestTest")]
        public async Task<IActionResult> AddTest([FromBody] LabTestRequestDto dto)
        {
            var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
            var patient = await _context.Patients.FindAsync(dto.PatientId);
            var labRoom = await _context.LabRooms.FindAsync(dto.LabRoomId);

            if (doctor == null || patient == null || labRoom == null)
                return BadRequest("Doctor, Patient, or LabRoom not found");

            var test = new LabTestRequest
            {
                TestName = dto.TestName,
                RequestedAt = DateTime.Now,
                Status = dto.Status,
                Result = dto.Result,
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                LabRoomId = dto.LabRoomId
            };

            _context.LabTestRequests.Add(test);
            await _context.SaveChangesAsync();

            // إرسال إيميل لإدارة المعمل
            if (!string.IsNullOrEmpty(labRoom.Email))
            {
                var subject = "New Lab Test Request";
                var body = $"Lab Test: {dto.TestName}\nRequested by Doctor ID: {dto.DoctorId}\nPatient ID: {dto.PatientId}\nDate: {DateTime.Now}";
                await _emailService.SendEmailAsync(labRoom.Email, subject, body);
            }

            return Ok("Lab test request added successfully and email sent to LabRoom.");
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetTestById(int id)
        {
            var test = await _context.LabTestRequests.FindAsync(id);
            if (test == null) return NotFound();

            var dto = new LabTestRequestDto
            {
                Id = test.Id,
                TestName = test.TestName,
                RequestedAt = test.RequestedAt,
                Status = test.Status,
                Result = test.Result,
                DoctorId = test.DoctorId,
                PatientId = test.PatientId,
                LabRoomId = test.LabRoomId
            };

            return Ok(dto);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateLabTestRequest(int id, [FromForm] LabTestRequestDto dto)
        {
            var labTest = await _context.LabTestRequests.FindAsync(id);
            if (labTest == null)
                return NotFound("Lab Test request not found");

            // تحديث الحقول بناءً على الـ DTO المرسل
            labTest.TestName = dto.TestName;
            labTest.Status = dto.Status;
            labTest.Result = dto.Result;
            labTest.DoctorId = dto.DoctorId;
            labTest.PatientId = dto.PatientId;

            // التأكد من صحة الـ LabRoomId
            if (dto.LabRoomId > 0)
            {
                var labRoom = await _context.LabRooms.FindAsync(dto.LabRoomId);
                if (labRoom == null)
                    return BadRequest("Lab room not found");

                labTest.LabRoomId = dto.LabRoomId;
            }
            else
            {
                labTest.LabRoomId = 0;  // أو أي قيمة افتراضية أخرى
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(labTest);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating the lab test request: " + ex.Message);
            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTest(int id)
        {
            var test = await _context.LabTestRequests.FindAsync(id);
            if (test == null)
                return NotFound("Test not found");

            _context.LabTestRequests.Remove(test);
            await _context.SaveChangesAsync();

            return Ok("Test deleted successfully");
        }
    }
    [ApiController]
    [Route("api/[controller]")]
    public class XrayRequestController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public XrayRequestController(ApplicationDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpPost("RequestXray")]
        public async Task<IActionResult> RequestXray([FromBody] XrayRequestDto dto)
        {
            var doctor = await _context.Doctors.FindAsync(dto.DoctorId);
            var patient = await _context.Patients.FindAsync(dto.PatientId);
            var xrayRoom = await _context.XrayRooms.FindAsync(dto.XrayRoomId);

            if (doctor == null || patient == null)
                return BadRequest("Doctor or Patient not found");

            if (xrayRoom == null)
                return BadRequest("X-ray room not found");

            var xray = new XrayRequest
            {
                Name = dto.Name,
                DoctorId = dto.DoctorId,
                PatientId = dto.PatientId,
                Status = dto.Status,
                Result = dto.Result,
                XrayRoomId = dto.XrayRoomId,
                ManagerId = dto.ManagerId
            };

            _context.XrayRequests.Add(xray);
            await _context.SaveChangesAsync();

            // إرسال إيميل لإدارة الأشعة
            if (!string.IsNullOrEmpty(xrayRoom.Email))
            {
                var subject = "New X-ray Request";
                var body = $"X-ray: {dto.Name}\nRequested by Doctor ID: {dto.DoctorId}\nPatient ID: {dto.PatientId}\nDate: {DateTime.Now}";
                await _emailService.SendEmailAsync(xrayRoom.Email, subject, body);
            }

            return Ok("X-ray request added successfully and email sent to XrayRoom.");
        }

        // ... باقي الأكشنز بدون تغيير
    


        [HttpGet("{id}")]
        public async Task<ActionResult<XrayRequestDto>> GetXrayRequest(int id)
        {
            var request = await _context.XrayRequests
                .Where(x => x.Id == id)
                .Select(x => new XrayRequestDto
                {
                    Name = x.Name,
                    Status = x.Status,
                    Result = x.Result,
                    DoctorId = x.DoctorId,
                    XrayRoomId = x.XrayRoomId,
                    PatientId = x.PatientId,
                    ManagerId = x.ManagerId
                })
                .FirstOrDefaultAsync();

            if (request == null)
                return NotFound();

            return Ok(request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateXrayRequest(int id, [FromBody] XrayRequestDto dto)
        {
            var xray = await _context.XrayRequests.FindAsync(id);
            if (xray == null) return NotFound();

            xray.Name = dto.Name;
            xray.Status = dto.Status;
            xray.Result = dto.Result;
            xray.DoctorId = dto.DoctorId;
            xray.ManagerId = dto.ManagerId;

            if (dto.XrayRoomId > 0)
            {
                var xrayRoom = await _context.XrayRooms.FindAsync(dto.XrayRoomId);
                if (xrayRoom == null)
                    return BadRequest("X-ray room not found");

                xray.XrayRoomId = dto.XrayRoomId;
            }
            else
            {
                xray.XrayRoomId = 0;
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(xray);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while updating the request: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteXrayRequest(int id)
        {
            var request = await _context.XrayRequests.FindAsync(id);
            if (request == null)
                return NotFound("X-ray request not found");

            _context.XrayRequests.Remove(request);
            await _context.SaveChangesAsync();

            return Ok("X-ray request deleted successfully.");
        }
    }


}
