using StudentManagement.Application.DTOs;

namespace StudentManagement.Application.Interfaces;

public interface IStudentService
{
    Task<List<StudentDto>> GetStudents();
    Task<StudentDto?> GetStudent(int id);
    Task<StudentDto> AddStudent(CreateStudentDto student);
    Task<bool> UpdateStudent(UpdateStudentDto student);
    Task<bool> DeleteStudent(int id);
}
