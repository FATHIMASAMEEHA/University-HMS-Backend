using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using HMSProject.Data;
using HMSProject.DTOs;
using HMSProject.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HMSProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public StudentsController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent([FromForm] CreateStudentDto studentDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var student = new Student
            {
                FullName = studentDto.FullName,
                ContactNumber = studentDto.ContactNumber,
                EmergencyContactNumber = studentDto.EmergencyContactNumber,
                Email = studentDto.Email,
                AddressLine1 = studentDto.AddressLine1,
                District = studentDto.District,
                Province = studentDto.Province,

                // NEW
                Hostel = studentDto.Hostel,
                RoomNumber = studentDto.RoomNumber,

                InstitutionalIdNumber = studentDto.InstitutionalIdNumber,
                FacultyName = studentDto.FacultyName,
                CourseName = studentDto.CourseName
            };

            if (studentDto.InstitutionalIdFile is { Length: > 0 })
            {
                var uniqueFileName = $"{Guid.NewGuid()}_{studentDto.InstitutionalIdFile.FileName}";
                var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsFolder);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using var fileStream = new FileStream(filePath, FileMode.Create);
                await studentDto.InstitutionalIdFile.CopyToAsync(fileStream);

                student.InstitutionalIdFilePath = $"/uploads/{uniqueFileName}";
            }

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(AddStudent), new { id = student.Id }, student);
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var students = await _context.Students.ToListAsync();
            return Ok(students);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                return NotFound($"Student with ID {id} not found.");

            if (!string.IsNullOrWhiteSpace(student.InstitutionalIdFilePath))
            {
                var filePath = Path.Combine(_environment.WebRootPath, student.InstitutionalIdFilePath.TrimStart('/'));
                try
                {
                    if (System.IO.File.Exists(filePath))
                        System.IO.File.Delete(filePath);
                }
                catch (Exception)
                {
                    // TODO: log if desired
                }
            }

            var relatedDefaulters = await _context.Defaulters
                                                  .Where(d => d.StudentId == id)
                                                  .ToListAsync();

            if (relatedDefaulters.Any())
            {
                foreach (var defaulter in relatedDefaulters)
                {
                    if (!string.IsNullOrEmpty(defaulter.ProofFilePath))
                    {
                        var proofFilePath = Path.Combine(_environment.WebRootPath, defaulter.ProofFilePath.TrimStart('/'));
                        try
                        {
                            if (System.IO.File.Exists(proofFilePath))
                                System.IO.File.Delete(proofFilePath);
                        }
                        catch (Exception)
                        {
                            // TODO: log if desired
                        }
                    }
                }
                _context.Defaulters.RemoveRange(relatedDefaulters);
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}