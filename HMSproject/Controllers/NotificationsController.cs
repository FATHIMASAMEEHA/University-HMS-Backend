// Controllers/NotificationsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HMSProject.Data; // Replace with your actual namespace
using HMSProject.Models;
using HMSProject.DTOs;

namespace HMSProject.Controllers // Replace with your actual namespace
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public NotificationsController(AppDbContext context)
        {
            _context = context;
        }

        // POST: api/notifications
        [HttpPost]
        // POST: api/notifications
        [HttpPost]
        public async Task<ActionResult<Notification>> PostNotification(CreateNotificationDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Ensure UTC DateTime for PostgreSQL
            var parsedDate = DateTime.Parse(dto.Date);
            var utcDate = DateTime.SpecifyKind(parsedDate, DateTimeKind.Utc);

            var notification = new Notification
            {
                Topic = dto.Topic,
                Date = utcDate,   // store as UTC
                Time = dto.Time,
                Place = dto.Place
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetNotification), new { id = notification.Id }, notification);
        }

        // Optional: GET: api/notifications/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Notification>> GetNotification(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);

            if (notification == null)
            {
                return NotFound();
            }

            return notification;
        }

        // Optional: GET: api/notifications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotifications()
        {
            return await _context.Notifications.ToListAsync();
        }
    }
}