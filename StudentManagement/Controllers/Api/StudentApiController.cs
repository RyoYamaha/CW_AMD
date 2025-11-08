using Microsoft.AspNetCore.Mvc;
using StudentManagement.Interfaces;
using StudentManagement.DTOs;
using StudentManagement.Models2;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authorization;

namespace StudentManagement.Controllers.Api
{
    [Authorize] //đặt trên class để mọi hành động đều yêu câù token hợp lệ
    //không có token nó sẽ báo lỗi 
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;

        public StudentController(IStudentRepository repository) //đây gọi là hàm khởi tạo vì nó cùng tên với class
        {
            _repository = repository;
        }
        [HttpGet("getall")]
        public async Task<ActionResult<IEnumerable<StudentDto>>> GetAll()
        {
            var students = await _repository.GetAllAsync();
            var result = students.Select(s => new StudentDto
            {
                Id = s.Id,
                FullName = s.FullName,
                Email = s.Email,
                DateOfBirth = s.DateOfBirth
            });

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> Find(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null) return NotFound();

            return Ok(new StudentDto
            {
                Id = student.Id,
                FullName = student.FullName,
                Email = student.Email,
                DateOfBirth = student.DateOfBirth
            });
        }

        [HttpPost]
        public async Task<ActionResult<StudentDto>> Create(StudentDto dto)
        {
            var student = new Student
            {
                FullName = dto.FullName,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth
            };

            var created = await _repository.AddAsync(student);
            dto.Id = created.Id;

            return CreatedAtAction(nameof(Find), new { id = created.Id }, dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, StudentDto dto)
        {
            if (id != dto.Id) return BadRequest();

            var student = new Student
            {
                Id = dto.Id,
                FullName = dto.FullName,
                Email = dto.Email,
                DateOfBirth = dto.DateOfBirth
            };

            var updated = await _repository.UpdateAsync(student);
            if (updated == null) return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _repository.DeleteAsync(id);
            if (!deleted) return NotFound();

            return NoContent();
            
        }
   }
}
