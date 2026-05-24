using DoctorService.Data;
using DoctorService.DTOs;
using DoctorService.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DoctorsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DoctorResponse>>> GetDoctors()
        {
            var doctors = await _context.Doctors
                .Include(d => d.Specialty)
                .Select(d => new DoctorResponse
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    SpecialtyId = d.SpecialtyId,
                    SpecialtyName = d.Specialty != null ? d.Specialty.Name : "",
                    Gender = d.Gender,
                    Phone = d.Phone,
                    Room = d.Room,
                    Description = d.Description,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DoctorResponse>> GetDoctorById(int id)
        {
            var doctor = await _context.Doctors
                .Include(d => d.Specialty)
                .Where(d => d.Id == id)
                .Select(d => new DoctorResponse
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    SpecialtyId = d.SpecialtyId,
                    SpecialtyName = d.Specialty != null ? d.Specialty.Name : "",
                    Gender = d.Gender,
                    Phone = d.Phone,
                    Room = d.Room,
                    Description = d.Description,
                    IsActive = d.IsActive
                })
                .FirstOrDefaultAsync();

            if (doctor == null)
            {
                return NotFound("Không tìm thấy bác sĩ.");
            }

            return Ok(doctor);
        }

        [HttpGet("specialty/{specialtyId}")]
        public async Task<ActionResult<IEnumerable<DoctorResponse>>> GetDoctorsBySpecialty(int specialtyId)
        {
            var specialtyExists = await _context.Specialties
                .AnyAsync(s => s.Id == specialtyId);

            if (!specialtyExists)
            {
                return NotFound("Không tìm thấy chuyên khoa.");
            }

            var doctors = await _context.Doctors
                .Include(d => d.Specialty)
                .Where(d => d.SpecialtyId == specialtyId)
                .Select(d => new DoctorResponse
                {
                    Id = d.Id,
                    FullName = d.FullName,
                    SpecialtyId = d.SpecialtyId,
                    SpecialtyName = d.Specialty != null ? d.Specialty.Name : "",
                    Gender = d.Gender,
                    Phone = d.Phone,
                    Room = d.Room,
                    Description = d.Description,
                    IsActive = d.IsActive
                })
                .ToListAsync();

            return Ok(doctors);
        }

        [HttpPost]
        public async Task<ActionResult<DoctorResponse>> CreateDoctor(DoctorRequest request)
        {
            var specialty = await _context.Specialties
                .FirstOrDefaultAsync(s => s.Id == request.SpecialtyId);

            if (specialty == null)
            {
                return BadRequest("Chuyên khoa không tồn tại.");
            }

            var doctor = new Doctor
            {
                FullName = request.FullName,
                SpecialtyId = request.SpecialtyId,
                Gender = request.Gender,
                Phone = request.Phone,
                Room = request.Room,
                Description = request.Description,
                IsActive = request.IsActive
            };

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            var response = new DoctorResponse
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                SpecialtyId = doctor.SpecialtyId,
                SpecialtyName = specialty.Name,
                Gender = doctor.Gender,
                Phone = doctor.Phone,
                Room = doctor.Room,
                Description = doctor.Description,
                IsActive = doctor.IsActive
            };

            return Ok(response);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DoctorResponse>> UpdateDoctor(int id, DoctorRequest request)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound("Không tìm thấy bác sĩ.");
            }

            var specialty = await _context.Specialties
                .FirstOrDefaultAsync(s => s.Id == request.SpecialtyId);

            if (specialty == null)
            {
                return BadRequest("Chuyên khoa không tồn tại.");
            }

            doctor.FullName = request.FullName;
            doctor.SpecialtyId = request.SpecialtyId;
            doctor.Gender = request.Gender;
            doctor.Phone = request.Phone;
            doctor.Room = request.Room;
            doctor.Description = request.Description;
            doctor.IsActive = request.IsActive;

            await _context.SaveChangesAsync();

            var response = new DoctorResponse
            {
                Id = doctor.Id,
                FullName = doctor.FullName,
                SpecialtyId = doctor.SpecialtyId,
                SpecialtyName = specialty.Name,
                Gender = doctor.Gender,
                Phone = doctor.Phone,
                Room = doctor.Room,
                Description = doctor.Description,
                IsActive = doctor.IsActive
            };

            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDoctor(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
            {
                return NotFound("Không tìm thấy bác sĩ.");
            }

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return Ok("Xóa bác sĩ thành công.");
        }
    }
}