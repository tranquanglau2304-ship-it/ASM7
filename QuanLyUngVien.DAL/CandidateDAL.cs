using Microsoft.EntityFrameworkCore;
using QuanLyUngVien.DAL.Models;

namespace QuanLyUngVien.DAL;

public class CandidateDAL
{
    public List<Candidate> LayDanhSach()
    {
        using var db = new QuanLyUngVienDbContext();
        return db.Candidates.OrderBy(c => c.CVNo).ToList();
    }

    public List<Skill> LayKyNang()
    {
        using var db = new QuanLyUngVienDbContext();
        return db.Skills.OrderBy(s => s.SkillNo).ToList();
    }

    public List<int> LayKyNangCuaUngVien(int cvNo)
    {
        using var db = new QuanLyUngVienDbContext();
        return db.CandidateSkills.Where(x => x.CVNo == cvNo).Select(x => x.SkillNo).ToList();
    }

    public List<Job> LayCongViec()
    {
        using var db = new QuanLyUngVienDbContext();
        return db.Jobs.Include(j => j.Skill).OrderBy(j => j.JobId).ToList();
    }

    public List<Candidate> TimPhuHop(Job job)
    {
        using var db = new QuanLyUngVienDbContext();
        return db.Candidates
            .Where(c => c.WorkExperienceYear >= job.RequiredExperience
                     && c.ExpectedSalary <= job.RequiredMaxSalary
                     && db.CandidateSkills.Any(x => x.CVNo == c.CVNo && x.SkillNo == job.RequiredSkillId))
            .OrderBy(c => c.CVNo)
            .ToList();
    }

    public void CapNhat(Candidate uv, List<int> kyNang)
    {
        using var db = new QuanLyUngVienDbContext();
        db.Candidates.Update(uv);
        var cu = db.CandidateSkills.Where(x => x.CVNo == uv.CVNo).ToList();
        db.CandidateSkills.RemoveRange(cu.Where(x => !kyNang.Contains(x.SkillNo)));
        db.CandidateSkills.AddRange(kyNang.Except(cu.Select(x => x.SkillNo))
            .Select(s => new CandidateSkill { CVNo = uv.CVNo, SkillNo = s }));
        db.SaveChanges();
    }

    public void Xoa(int cvNo)
    {
        using var db = new QuanLyUngVienDbContext();
        var uv = db.Candidates.Find(cvNo) ?? throw new Exception("Không tìm thấy ứng viên.");
        db.CandidateSkills.RemoveRange(db.CandidateSkills.Where(x => x.CVNo == cvNo));
        db.Candidates.Remove(uv);
        db.SaveChanges();
    }
}
