namespace QuanLyUngVien.DAL.Models;

public class Candidate
{
    public int CVNo { get; set; }
    public string FullName { get; set; } = "";
    public string? EmailAddress { get; set; }
    public int? WorkExperienceYear { get; set; }
    public int? ExpectedSalary { get; set; }
}
