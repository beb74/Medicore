using MediCore.Data.Model.Dtos;
using MediCore.Services;
using MediCore.Data.Model.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class ManagerController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly EmailService _emailService;

    public ManagerController(ApplicationDbContext context, EmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    // View Reports
    [HttpPost("send-report-to-it")]
    public async Task<IActionResult> SendReportToIT([FromBody] SendMessageDto dto)
    {
        var message = new Message
        {
            SenderRole = "Manager",
            ReceiverRole = "IT",
            Subject = dto.Subject,
            Body = dto.Body
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        // إرسال إيميل
        await _emailService.SendEmailAsync("it@hospital.com", dto.Subject, dto.Body);

        return Ok("Report has been sent to IT.");
    }

    [HttpGet("inbox-from-it")]
    public async Task<IActionResult> GetMessagesFromIT()
    {
        var messages = await _context.Messages
            .Where(m => m.SenderRole == "IT" && m.ReceiverRole == "Manager")
            .OrderByDescending(m => m.SentAt)
            .ToListAsync();

        return Ok(messages);
    }

}
