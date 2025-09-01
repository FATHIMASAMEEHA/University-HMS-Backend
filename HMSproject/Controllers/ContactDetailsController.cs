using HMSProject.Data;
using HMSProject.DTOs;
using HMSProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HMSProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContactDetailsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactDetailsController(AppDbContext context)
        {
            _context = context;
        }

        // ✅ Get All
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactDetailDto>>> GetAll()
        {
            var contacts = await _context.ContactDetails
                .Select(c => new ContactDetailDto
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
        public async Task<ActionResult<ContactDetailDto>> GetById(int id)
        {
            var contact = await _context.ContactDetails.FindAsync(id);
            if (contact == null) return NotFound();

            return Ok(new ContactDetailDto
            {
                Id = contact.Id,
                Name = contact.Name,
                JobRole = contact.JobRole,
                Email = contact.Email,
                ContactNo = contact.ContactNo
            });
        }

        // ✅ Create
        [HttpPost]
        public async Task<ActionResult<ContactDetailDto>> Create(CreateContactDetailDto dto)
        {
            var contact = new ContactDetail
            {
                Name = dto.Name,
                JobRole = dto.JobRole,
                Email = dto.Email,
                ContactNo = dto.ContactNo
            };

            _context.ContactDetails.Add(contact);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = contact.Id }, new ContactDetailDto
            {
                Id = contact.Id,
                Name = contact.Name,
                JobRole = contact.JobRole,
                Email = contact.Email,
                ContactNo = contact.ContactNo
            });
        }

        // ✅ Update
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateContactDetailDto dto)
        {
            var contact = await _context.ContactDetails.FindAsync(id);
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
            var contact = await _context.ContactDetails.FindAsync(id);
            if (contact == null) return NotFound();

            _context.ContactDetails.Remove(contact);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
