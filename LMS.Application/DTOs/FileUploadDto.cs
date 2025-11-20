namespace LMS.Application.DTOs;

public class FileUploadDto
{
    public string FileName { get; set; } = "";
    public byte[] Data { get; set; } = Array.Empty<byte>();
}
