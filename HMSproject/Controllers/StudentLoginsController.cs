using HMSProject.Data;
using HMSProject.DTOs;
using HMSProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HMSProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentLoginsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentLoginsController(AppDbContext context)
        {
            _context = context;
        }

        // [HttpPost("register")] // You can delete or comment out this method
        // public async Task<IActionResult> Register(StudentLoginRegisterDto dto)
        // {
        //     // This method is no longer needed with the new login logic.
        //     ...
        // }

        [HttpPost("login")]
        public async Task<IActionResult> Login(StudentLoginRequestDto dto)
        {
            var studentLogin = await _context.StudentLogins
                .FirstOrDefaultAsync(s => s.StudentRollNo == dto.StudentRollNo);

            // If the student is not found, this is a "first-time" login, so we save their details.
            if (studentLogin == null)
            {
                var newStudentLogin = new StudentLogin
                {
                    StudentRollNo = dto.StudentRollNo,
                    Password = dto.Password
                };

                _context.StudentLogins.Add(newStudentLogin);
                await _context.SaveChangesAsync();

                // Return a success message for the new account creation and login.
                return Ok(new { message = "Account created and login successful", rollNo = newStudentLogin.StudentRollNo });
            }

            // If the student exists, check if the provided password matches the stored one.
            if (studentLogin.Password != dto.Password)
            {
                return Unauthorized(new { message = "Invalid credentials" });
            }

            // If the student exists and the password is correct, the login is successful.
            return Ok(new { message = "Login successful", rollNo = studentLogin.StudentRollNo });
        }

        [HttpGet("viewAll")]
        public async Task<IActionResult> ViewAllStudentLogins()
        {
            var studentLogins = await _context.StudentLogins.ToListAsync();

            if (!studentLogins.Any())
            {
                return NotFound(new { message = "No student logins found." });
            }

            var studentLoginDtos = studentLogins.Select(s => new StudentLoginResponseDto
            {
                StudentRollNo = s.StudentRollNo
            }).ToList();

            return Ok(studentLoginDtos);
        }

        [HttpPut("updatePassword")]
        public async Task<IActionResult> UpdatePassword(StudentPasswordUpdateDto dto)
        {
            var studentLogin = await _context.StudentLogins
                .FirstOrDefaultAsync(s => s.StudentRollNo == dto.StudentRollNo);

            if (studentLogin == null)
            {
                return NotFound(new { message = "Student not found." });
            }

            studentLogin.Password = dto.NewPassword;
            _context.StudentLogins.Update(studentLogin);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Password updated successfully." });
        }
    }
}

