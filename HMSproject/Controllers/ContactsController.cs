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
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ContactsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/contacts
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ContactDto>>> GetContacts()
        {
            var contacts = await _context.Contacts
                .Select(c => new ContactDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    BloodGroup = c.BloodGroup,
                    ContactNo = c.ContactNo,
                    EmergencyContact = c.EmergencyContact,
                    Email = c.Email,
                    Address = c.Address,
                    District = c.District,
                    PinCode = c.PinCode,
                    EmployeeId = c.EmployeeId,
                    JobRole = c.JobRole
                })
                .ToListAsync();
            return Ok(contacts);
        }

        // GET: api/contacts/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ContactDto>> GetContact(int id)
        {
            var contact = await _context.Contacts
                .Select(c => new ContactDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    BloodGroup = c.BloodGroup,
                    ContactNo = c.ContactNo,
                    EmergencyContact = c.EmergencyContact,
                    Email = c.Email,
                    Address = c.Address,
                    District = c.District,
                    PinCode = c.PinCode,
                    EmployeeId = c.EmployeeId,
                    JobRole = c.JobRole
                })
                .FirstOrDefaultAsync(c => c.Id == id);

            if (contact == null)
            {
                return NotFound();
            }

            return Ok(contact);
        }

        // POST: api/contacts
        [HttpPost]
        public async Task<ActionResult<ContactDto>> PostContact(ContactDto contactDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var contact = new Contact
            {
                Name = contactDto.Name,
                BloodGroup = contactDto.BloodGroup,
                ContactNo = contactDto.ContactNo,
                EmergencyContact = contactDto.EmergencyContact,
                Email = contactDto.Email,
                Address = contactDto.Address,
                District = contactDto.District,
                PinCode = contactDto.PinCode,
                EmployeeId = contactDto.EmployeeId,
                JobRole = contactDto.JobRole
            };

            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            contactDto.Id = contact.Id;
            return CreatedAtAction(nameof(GetContact), new { id = contact.Id }, contactDto);
        }

        // PUT: api/contacts/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutContact(int id, ContactDto contactDto)
        {
            if (id != contactDto.Id)
            {
                return BadRequest("Contact ID mismatch");
            }

            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            contact.Name = contactDto.Name;
            contact.BloodGroup = contactDto.BloodGroup;
            contact.ContactNo = contactDto.ContactNo;
            contact.EmergencyContact = contactDto.EmergencyContact;
            contact.Email = contactDto.Email;
            contact.Address = contactDto.Address;
            contact.District = contactDto.District;
            contact.PinCode = contactDto.PinCode;
            contact.EmployeeId = contactDto.EmployeeId;
            contact.JobRole = contactDto.JobRole;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Contacts.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                throw;
            }

            return NoContent();
        }

        // DELETE: api/contacts/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var contact = await _context.Contacts.FindAsync(id);
            if (contact == null)
            {
                return NotFound();
            }

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

}
