namespace LMS.Domain.Entities;

public class Certificate
{
    public int Id { get; set; }

    public int CourseId { get; set; }
    public Course? Course { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }

    public string CertificateUrl { get; set; } = "";
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
}

