using HMSProject.Data;
using HMSProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HMSProject.Models;  // Replace with your actual namespace

namespace HMSProject.Controllers;  // Replace with your actual namespace

[ApiController]
[Route("api/[controller]")]
public class HostelsController : ControllerBase
{
    private readonly AppDbContext _context;

    public HostelsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Hostels - Fetch all hostels (you'll need this to load data in frontend)
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Hostel>>> GetHostels()
    {
        return await _context.Hostels.ToListAsync();
    }

    // POST: api/Hostels - Add a new hostel
    [HttpPost]
    public async Task<ActionResult<Hostel>> PostHostel(Hostel hostel)
    {
        if (string.IsNullOrWhiteSpace(hostel.Name))
        {
            return BadRequest("Hostel name is required.");
        }

        if (hostel.Occupancy < 0 || hostel.Occupancy > 100)
        {
            return BadRequest("Occupancy must be between 0 and 100.");
        }

        _context.Hostels.Add(hostel);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHostel), new { id = hostel.Id }, hostel);
    }

    // GET: api/Hostels/5 - Fetch a single hostel by ID (optional, for completeness)
    [HttpGet("{id}")]
    public async Task<ActionResult<Hostel>> GetHostel(int id)
    {
        var hostel = await _context.Hostels.FindAsync(id);

        if (hostel == null)
        {
            return NotFound();
        }

        return hostel;
    }

    // DELETE: api/Hostels/5 - Remove a hostel (since frontend has remove functionality)
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHostel(int id)
    {
        var hostel = await _context.Hostels.FindAsync(id);
        if (hostel == null)
        {
            return NotFound();
        }

        _context.Hostels.Remove(hostel);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}