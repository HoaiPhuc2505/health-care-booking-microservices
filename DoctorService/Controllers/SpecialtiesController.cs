using DoctorService.Data;
using DoctorService.DTOs;
using DoctorService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SpecialtiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SpecialtiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SpecialtyResponse>>> GetSpecialties()
        {
            var specialties = await _context.Specialties
                .Select(s => new SpecialtyResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description
                })
                .ToListAsync();

            return Ok(specialties);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SpecialtyResponse>> GetSpecialtyById(int id)
        {
            var specialty = await _context.Specialties
                .Where(s => s.Id == id)
                .Select(s => new SpecialtyResponse
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description
                })
                .FirstOrDefaultAsync();

            if (specialty == null)
            {
                return NotFound("Không tìm thấy chuyên khoa.");
            }

            return Ok(specialty);
        }

        [HttpPost]
        public async Task<ActionResult<SpecialtyResponse>> CreateSpecialty(SpecialtyRequest request)
        {
            var nameExists = await _context.Specialties
                .AnyAsync(s => s.Name == request.Name);

            if (nameExists)
            {
                return BadRequest("Tên chuyên khoa đã tồn tại.");
            }

            var specialty = new Specialty
            {
                Name = request.Name,
                Description = request.Description
            };

            _context.Specialties.Add(specialty);
            await _context.SaveChangesAsync();

            var response = new SpecialtyResponse
            {
                Id = specialty.Id,
                Name = specialty.Name,
                Description = specialty.Description
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SpecialtyResponse>> UpdateSpecialty(int id, SpecialtyRequest request)
        {
            var specialty = await _context.Specialties.FindAsync(id);

            if (specialty == null)
            {
                return NotFound("Không tìm thấy chuyên khoa.");
            }

            var nameExists = await _context.Specialties
                .AnyAsync(s => s.Name == request.Name && s.Id != id);

            if (nameExists)
            {
                return BadRequest("Tên chuyên khoa đã tồn tại.");
            }

            specialty.Name = request.Name;
            specialty.Description = request.Description;

            await _context.SaveChangesAsync();

            var response = new SpecialtyResponse
            {
                Id = specialty.Id,
                Name = specialty.Name,
                Description = specialty.Description
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSpecialty(int id)
        {
            var specialty = await _context.Specialties
                .Include(s => s.Doctors)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (specialty == null)
            {
                return NotFound("Không tìm thấy chuyên khoa.");
            }

            if (specialty.Doctors.Any())
            {
                return BadRequest("Không thể xóa chuyên khoa vì đang có bác sĩ thuộc chuyên khoa này.");
            }

            _context.Specialties.Remove(specialty);
            await _context.SaveChangesAsync();

            return Ok("Xóa chuyên khoa thành công.");
        }
    }
}