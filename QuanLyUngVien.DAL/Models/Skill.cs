namespace QuanLyUngVien.DAL.Models;

public class Skill
{
    public int SkillNo { get; set; }
    public string SkillName { get; set; } = "";
    public override string ToString() => SkillName;
}

public class CandidateSkill
{
    public int CVNo { get; set; }
    public int SkillNo { get; set; }
}
