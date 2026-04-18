using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;

namespace StudentManagement.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class StudentController : ControllerBase
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.GetStudents());
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var student = await _service.GetStudent(id);
        return student is null ? NotFound($"Student with ID {id} not found.") : Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateStudentDto student)
    {
        var created = await _service.AddStudent(student);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut]
    public async Task<IActionResult> Put(UpdateStudentDto student)
    {
        var updated = await _service.UpdateStudent(student);
        return updated ? Ok("Student Updated") : NotFound($"Student with ID {student.Id} not found.");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteStudent(id);
        return deleted ? Ok("Deleted") : NotFound($"Student with ID {id} not found.");
    }
}
