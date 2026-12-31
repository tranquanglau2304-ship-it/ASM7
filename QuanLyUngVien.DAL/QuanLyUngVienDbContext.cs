using Microsoft.EntityFrameworkCore;
using QuanLyUngVien.DAL.Models;

namespace QuanLyUngVien.DAL;

public class QuanLyUngVienDbContext : DbContext
{
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();
    public DbSet<Job> Jobs => Set<Job>();

    protected override void OnConfiguring(DbContextOptionsBuilder o) =>
        o.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=CV;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Candidate>().ToTable("Candidate").HasKey(c => c.CVNo);
        b.Entity<Skill>().ToTable("Skill").HasKey(s => s.SkillNo);

        var cs = b.Entity<CandidateSkill>();
        cs.ToTable("CandidateSkill").HasKey(x => new { x.CVNo, x.SkillNo });
        cs.HasOne<Candidate>().WithMany().HasForeignKey(x => x.CVNo);
        cs.HasOne<Skill>().WithMany().HasForeignKey(x => x.SkillNo);

        var job = b.Entity<Job>();
        job.ToTable("Job").HasKey(j => j.JobId);
        job.HasOne(j => j.Skill).WithMany().HasForeignKey(j => j.RequiredSkillId);

        // Khóa do người dùng nhập, không tự tăng (khớp candidate-sql.sql)
        b.Entity<Candidate>().Property(c => c.CVNo).ValueGeneratedNever();
        b.Entity<Skill>().Property(s => s.SkillNo).ValueGeneratedNever();
        job.Property(j => j.JobId).ValueGeneratedNever();
    }
}
