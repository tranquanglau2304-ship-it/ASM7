using QuanLyUngVien.BLL;
using QuanLyUngVien.DAL.Models;

namespace QuanLyUngVien.GUI;

public partial class FormTimUngVien : Form
{
    private readonly CandidateBLL bll = new CandidateBLL();
    private List<Candidate> ketQua = new();

    public FormTimUngVien() => InitializeComponent();

    private void FormTimUngVien_Load(object? sender, EventArgs e)
    {
        try
        {
            cboViTri.DisplayMember = "JobTitle";
            cboViTri.DataSource = bll.LayCongViec();
        }
        catch (Exception ex) { UI.Loi(ex); }
    }

    private void cboViTri_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cboViTri.SelectedItem is not Job j) return;
        try
        {
            txtKinhNghiem.Text = j.RequiredExperience.ToString();
            txtLuong.Text = j.RequiredMaxSalary.ToString();
            txtKyNang.Text = j.Skill?.SkillName;
            ketQua = bll.TimPhuHop(j);
            dgv.Rows.Clear();
            foreach (var c in ketQua) dgv.Rows.Add(c.CVNo, c.FullName, c.EmailAddress, c.WorkExperienceYear, c.ExpectedSalary);
        }
        catch (Exception ex) { UI.Loi(ex); }
    }

    private void btnExport_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "ung-vien-phu-hop.csv" };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;
        try { bll.XuatCsv(dlg.FileName, ketQua); MessageBox.Show("Đã xuất file."); }
        catch (Exception ex) { UI.Loi(ex); }
    }
}
