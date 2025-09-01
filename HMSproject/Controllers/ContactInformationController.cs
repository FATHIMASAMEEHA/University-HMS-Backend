using HMSProject.Data;
using HMSProject.DTOs;
using HMSProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HMSProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactInformationController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ContactInformationController(AppDbContext context)
        {
            _context = context;
        }
        // ✅ Get All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactInformationDto>>> GetAll()
        {
            var contacts = await _context.ContactInformations
                .Select(c => new ContactInformationDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    JobRole = c.JobRole,
                    Email = c.Email,
                    ContactNo = c.ContactNo
                }).ToListAsync();
            return Ok(contacts);
        }
        // ✅ Get by Id
        [HttpGet("{id}")]
        public async Task<ActionResult<ContactInformationDto>> GetById(int id)
        {
            var contact = await _context.ContactInformations.FindAsync(id);
            if (contact == null) return NotFound();
            return Ok(new ContactInformationDto
            {
                Id = contact.Id,
                Name = contact.Name,
                JobRole = contact.JobRole,
                Email = contact.Email,
                ContactNo = contact.ContactNo
            });
        }
        // ✅ Create (POST)
        [HttpPost]
        public async Task<ActionResult<ContactInformationDto>> Create(ContactInformationDto dto)
        {
            var contact = new ContactInformation
            {
                Name = dto.Name,
                JobRole = dto.JobRole,
                Email = dto.Email,
                ContactNo = dto.ContactNo
            };
            _context.ContactInformations.Add(contact);
            await _context.SaveChangesAsync();
            dto.Id = contact.Id; // return Id in response
            return CreatedAtAction(nameof(GetById), new { id = contact.Id }, dto);
        }
        // ✅ Update (PUT)
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ContactInformationDto dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");
            var contact = await _context.ContactInformations.FindAsync(id);
            if (contact == null) return NotFound();
            contact.Name = dto.Name;
            contact.JobRole = dto.JobRole;
            contact.Email = dto.Email;
            contact.ContactNo = dto.ContactNo;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        // ✅ Delete
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var contact = await _context.ContactInformations.FindAsync(id);
            if (contact == null) return NotFound();
            _context.ContactInformations.Remove(contact);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}