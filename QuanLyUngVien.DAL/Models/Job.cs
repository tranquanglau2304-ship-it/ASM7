namespace QuanLyUngVien.DAL.Models;

public class Job
{
    public int JobId { get; set; }
    public string JobTitle { get; set; } = "";
    public string? JobDescription { get; set; }
    public int RequiredSkillId { get; set; }
    public int RequiredExperience { get; set; }
    public int RequiredMaxSalary { get; set; }
    public Skill? Skill { get; set; }
}
