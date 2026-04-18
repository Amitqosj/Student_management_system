using AutoMapper;
using StudentManagement.Application.DTOs;
using StudentManagement.Core.Entities;

namespace StudentManagement.Application.Mapping;

public class StudentProfile : Profile
{
    public StudentProfile()
    {
        CreateMap<Student, StudentDto>();
        CreateMap<CreateStudentDto, Student>();
        CreateMap<UpdateStudentDto, Student>();
    }
}
