using AutoMapper;
using StudentManagement.Application.DTOs;
using StudentManagement.Application.Interfaces;
using StudentManagement.Infrastructure.Repositories;
using StudentManagement.Core.Entities;

namespace StudentManagement.Application.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;
    private readonly IMapper _mapper;

    public StudentService(IStudentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<StudentDto>> GetStudents()
    {
        var students = await _repository.GetAll();
        return _mapper.Map<List<StudentDto>>(students);
    }

    public async Task<StudentDto?> GetStudent(int id)
    {
        var student = await _repository.GetById(id);
        return student is null ? null : _mapper.Map<StudentDto>(student);
    }

    public async Task<StudentDto> AddStudent(CreateStudentDto student)
    {
        var entity = _mapper.Map<Student>(student);
        entity.CreatedDate = DateTime.UtcNow;

        await _repository.Add(entity);
        return _mapper.Map<StudentDto>(entity);
    }

    public async Task<bool> UpdateStudent(UpdateStudentDto student)
    {
        var existing = await _repository.GetById(student.Id);
        if (existing is null)
        {
            return false;
        }

        _mapper.Map(student, existing);
        await _repository.Update(existing);
        return true;
    }

    public async Task<bool> DeleteStudent(int id)
    {
        var existing = await _repository.GetById(id);
        if (existing is null)
        {
            return false;
        }

        await _repository.Delete(existing);
        return true;
    }
}
