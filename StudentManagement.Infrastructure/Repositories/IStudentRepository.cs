using StudentManagement.Core.Entities;

namespace StudentManagement.Infrastructure.Repositories;

public interface IStudentRepository
{
    Task<List<Student>> GetAll();
    Task<Student?> GetById(int id);
    Task Add(Student student);
    Task Update(Student student);
    Task Delete(Student student);
}
