namespace LMS.Application.DTOs;

public record CreateModuleDto(int CourseId, string Title, string? Description, int Order);
public record UpdateModuleDto(int Id, string Title, string? Description, int Order);
public record ModuleDto(int Id, int CourseId, string Title, string? Description, int Order);
