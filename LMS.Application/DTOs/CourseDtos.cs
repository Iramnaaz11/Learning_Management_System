namespace LMS.Application.DTOs;

public record CreateCourseDto(string Title, string Description, int CreatedBy);
public record UpdateCourseDto(int Id, string Title, string Description);
public record CourseDto(int Id, string Title, string Description, int CreatedBy, DateTime CreatedAt);
