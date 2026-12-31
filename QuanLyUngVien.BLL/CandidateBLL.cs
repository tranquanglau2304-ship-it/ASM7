using System.Net.Mail;
using System.Text;
using QuanLyUngVien.DAL;
using QuanLyUngVien.DAL.Models;

namespace QuanLyUngVien.BLL;

public class CandidateBLL
{
    private readonly CandidateDAL dal = new CandidateDAL();

    public List<Candidate> LayDanhSach() => dal.LayDanhSach();
    public List<Skill> LayKyNang() => dal.LayKyNang();
    public List<int> LayKyNangCuaUngVien(int cvNo) => dal.LayKyNangCuaUngVien(cvNo);
    public List<Job> LayCongViec() => dal.LayCongViec();
    public List<Candidate> TimPhuHop(Job job) => dal.TimPhuHop(job);
    public void Xoa(int cvNo) => dal.Xoa(cvNo);

    public void CapNhat(int cvNo, string hoTen, string email, string namText, string luongText, List<int> kyNang)
    {
        if (string.IsNullOrWhiteSpace(hoTen)) throw new Exception("Họ tên không được để trống.");
        if (!MailAddress.TryCreate(email.Trim(), out _)) throw new Exception("Email không hợp lệ.");
        var uv = new Candidate
        {
            CVNo = cvNo, FullName = hoTen.Trim(), EmailAddress = email.Trim(),
            WorkExperienceYear = DocSo(namText, "Số năm kinh nghiệm"),
            ExpectedSalary = DocSo(luongText, "Mức lương")
        };
        dal.CapNhat(uv, kyNang);
    }

    private static int? DocSo(string text, string ten)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        if (!int.TryParse(text, out var so) || so < 0) throw new Exception($"{ten} phải là số nguyên không âm.");
        return so;
    }

    public void XuatCsv(string duongDan, List<Candidate> ds)
    {
        static string O(object? v) => "\"" + v?.ToString()?.Replace("\"", "\"\"") + "\"";
        var sb = new StringBuilder("CVNo,Họ và tên,Email,Kinh nghiệm,Mức lương\r\n");
        foreach (var c in ds)
            sb.AppendLine(string.Join(",", O(c.CVNo), O(c.FullName), O(c.EmailAddress), O(c.WorkExperienceYear), O(c.ExpectedSalary)));
        File.WriteAllText(duongDan, sb.ToString(), new UTF8Encoding(true));
    }
}
