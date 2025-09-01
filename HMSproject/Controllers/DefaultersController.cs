using HMSProject.Data;
using HMSProject.DTOs;
using HMSProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HMSProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DefaultersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public DefaultersController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> GetDefaulters()
        {
            var defaulters = await _context.Defaulters
                .Include(d => d.Student)
                .Select(d => new DefaulterDto
                {
                    Id = d.Id,
                    Reason = d.Reason,
                    Fine = d.Fine,
                    Date = d.Date.ToString("dd MMM yyyy"),
                    StudentId = d.StudentId,
                    StudentName = d.Student.FullName
                })
                .ToListAsync();

            return Ok(defaulters);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDefaulter(int id)
        {
            var defaulter = await _context.Defaulters
                .Include(d => d.Student)
                .Where(d => d.Id == id)
                .Select(d => new DefaulterDto
                {
                    Id = d.Id,
                    Reason = d.Reason,
                    Fine = d.Fine,
                    Date = d.Date.ToString("dd MMM yyyy"),
                    StudentId = d.StudentId,
                    StudentName = d.Student.FullName
                })
                .FirstOrDefaultAsync();

            if (defaulter == null)
            {
                return NotFound();
            }

            return Ok(defaulter);
        }

        [HttpPost]
        public async Task<IActionResult> AddDefaulter([FromForm] CreateDefaulterDto createDto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var studentExists = await _context.Students.AnyAsync(s => s.Id == createDto.StudentId);
            if (!studentExists) return NotFound("Student not found.");

            var defaulter = new Defaulter
            {
                StudentId = createDto.StudentId,
                Reason = createDto.Reason,
                Fine = createDto.Fine,
                Date = DateTime.UtcNow,
                DueDate = createDto.DueDate.HasValue ? DateTime.SpecifyKind(createDto.DueDate.Value, DateTimeKind.Utc) : null
            };

            if (createDto.ProofFile != null && createDto.ProofFile.Length > 0)
            {
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + createDto.ProofFile.FileName;
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "proofs");
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                Directory.CreateDirectory(uploadsFolder);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await createDto.ProofFile.CopyToAsync(fileStream);
                }
                defaulter.ProofFilePath = "/proofs/" + uniqueFileName;
            }

            _context.Defaulters.Add(defaulter);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDefaulter), new { id = defaulter.Id }, defaulter);
        }

        // --- NEW DELETE ENDPOINT ---
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveDefaulter(int id)
        {
            // Find the defaulter record in the database
            var defaulter = await _context.Defaulters.FindAsync(id);

            if (defaulter == null)
            {
                return NotFound();
            }

            // If a proof file is associated with the record, delete it from the server
            if (!string.IsNullOrEmpty(defaulter.ProofFilePath))
            {
                // The path is stored as "/proofs/filename.jpg". We need to combine it with the wwwroot path.
                var filePath = Path.Combine(_environment.WebRootPath, defaulter.ProofFilePath.TrimStart('/'));

                // We use a try-catch because we want to delete the DB record even if file deletion fails
                try
                {
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                catch (Exception ex)
                {
                    // In a real application, you would log this exception
                }
            }

            // Remove the record from the database
            _context.Defaulters.Remove(defaulter);
            await _context.SaveChangesAsync();

            // Return a 204 No Content response, which is standard for a successful DELETE
            return NoContent();
        }
    }
}