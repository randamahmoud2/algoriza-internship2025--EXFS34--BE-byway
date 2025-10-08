using AutoMapper;
using IntBroBack.Application.DTOs;
using IntBroBack.Domain.Entities;

namespace IntBroBack.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Instructor mappings
        CreateMap<Instructor, InstructorDto>()
            .ForMember(dest => dest.CourseCount, opt => opt.MapFrom(src => src.Courses.Count(c => c.IsActive)));
        
        CreateMap<CreateInstructorDto, Instructor>();
        CreateMap<UpdateInstructorDto, Instructor>();

        // Course mappings
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.InstructorName, opt => opt.MapFrom(src => src.Instructor.FullName))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
        
        CreateMap<CreateCourseDto, Course>();
        CreateMap<UpdateCourseDto, Course>();

        // Category mappings
        CreateMap<Category, CategoryDto>()
            .ForMember(dest => dest.CourseCount, opt => opt.MapFrom(src => src.Courses.Count(c => c.IsActive)));
        
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        // Enrollment mappings
        CreateMap<Enrollment, EnrollmentDto>();
    }
}

