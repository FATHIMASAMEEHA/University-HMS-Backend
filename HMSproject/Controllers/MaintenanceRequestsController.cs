using HMSProject.Data;
using HMSProject.DTOs;
using HMSProject.Models;
using Microsoft.AspNetCore.Cors; // Make sure this is imported
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace HMSProject.Controllers
{
    // *** FIX APPLIED HERE: Changed "AllowSpecificOrigin" to "_myAllowSpecificOrigins" ***
    [EnableCors("_myAllowSpecificOrigins")] // This must precisely match the name used in Program.cs
    [Route("api/[controller]")]
    [ApiController]
    public class MaintenanceRequestsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenanceRequestsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ POST: api/MaintenanceRequests
        [HttpPost]
        public async Task<ActionResult<MaintenanceRequest>> PostMaintenanceRequest(CreateMaintenanceRequestDto createRequestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate status
            if (!string.IsNullOrEmpty(createRequestDto.Status) && createRequestDto.Status != "Pending" && createRequestDto.Status != "Resolved")
            {
                return BadRequest("Status must be either 'Pending' or 'Resolved'.");
            }

            var maintenanceRequest = new MaintenanceRequest
            {
                Subject = createRequestDto.Subject,
                TicketDate = createRequestDto.TicketDate,
                Type = createRequestDto.Type,
                RoomNumber = createRequestDto.RoomNumber,
                Email = createRequestDto.Email,
                ContactNumber = createRequestDto.ContactNumber,
                Description = createRequestDto.Description,
                Attachments = createRequestDto.Attachments != null ? string.Join(",", createRequestDto.Attachments) : null,
                HelpdeskContact = createRequestDto.HelpdeskContact,
                Status = createRequestDto.Status ?? "Pending" // Use provided status or default to Pending
            };

            _context.MaintenanceRequests.Add(maintenanceRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMaintenanceRequest), new { id = maintenanceRequest.Id }, maintenanceRequest);
        }

        // ✅ GET: api/MaintenanceRequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaintenanceRequest>>> GetMaintenanceRequests()
        {
            return await _context.MaintenanceRequests.ToListAsync();
        }

        // ✅ GET: api/MaintenanceRequests/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<MaintenanceRequest>> GetMaintenanceRequest(int id)
        {
            var maintenanceRequest = await _context.MaintenanceRequests.FindAsync(id);
            if (maintenanceRequest == null)
            {
                return NotFound();
            }
            return maintenanceRequest;
        }

        // PUT: api/MaintenanceRequests/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMaintenanceRequest(int id, [FromBody] UpdateMaintenanceRequestDto updateRequestDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var maintenanceRequest = await _context.MaintenanceRequests.FindAsync(id);
            if (maintenanceRequest == null)
            {
                return NotFound();
            }

            // Validate status
            if (updateRequestDto.Status != "Pending" && updateRequestDto.Status != "Resolved")
            {
                return BadRequest("Status must be either 'Pending' or 'Resolved'.");
            }

            maintenanceRequest.Status = updateRequestDto.Status;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ✅ DELETE: api/MaintenanceRequests/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMaintenanceRequest(int id)
        {
            var maintenanceRequest = await _context.MaintenanceRequests.FindAsync(id);
            if (maintenanceRequest == null)
            {
                return NotFound();
            }

            _context.MaintenanceRequests.Remove(maintenanceRequest);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
    // New DTO for updating status
    public class UpdateMaintenanceRequestDto
    {
        [Required]
        [StringLength(20, ErrorMessage = "Status cannot exceed 20 characters.")]
        public string Status { get; set; }
    }
}