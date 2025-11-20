namespace LMS.Application.DTOs;

public record CreateLessonDto(int ModuleId, string Title, string? Content, int Order);
public record UpdateLessonDto(int Id, string Title, string? Content, int Order);
public record LessonDto(int Id, int ModuleId, string Title, string? Content, int Order);
