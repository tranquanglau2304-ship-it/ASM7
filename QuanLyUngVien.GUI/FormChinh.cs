using QuanLyUngVien.BLL;
using QuanLyUngVien.DAL.Models;

namespace QuanLyUngVien.GUI;

public partial class FormChinh : Form
{
    private readonly CandidateBLL bll = new CandidateBLL();

    public FormChinh() => InitializeComponent();

    private Candidate? DangChon => dgv.CurrentRow?.Tag as Candidate;

    private void FormChinh_Load(object? sender, EventArgs e)
    {
        try
        {
            foreach (var s in bll.LayKyNang()) clbKyNang.Items.Add(s);
            TaiLai();
        }
        catch (Exception ex) { UI.Loi(ex); }
    }

    private void TaiLai(int cvNo = 0)
    {
        dgv.Rows.Clear();
        foreach (var c in bll.LayDanhSach())
        {
            int i = dgv.Rows.Add(c.CVNo, c.FullName, c.EmailAddress, c.WorkExperienceYear, c.ExpectedSalary);
            dgv.Rows[i].Tag = c;
            if (c.CVNo == cvNo) dgv.CurrentCell = dgv.Rows[i].Cells[0];
        }
        HienThi();
    }

    private void HienThi()
    {
        var c = DangChon;
        txtHoTen.Text = c?.FullName;
        txtEmail.Text = c?.EmailAddress;
        txtKinhNghiem.Text = c?.WorkExperienceYear?.ToString();
        txtLuong.Text = c?.ExpectedSalary?.ToString();
        var co = c == null ? new List<int>() : bll.LayKyNangCuaUngVien(c.CVNo);
        for (int i = 0; i < clbKyNang.Items.Count; i++)
            clbKyNang.SetItemChecked(i, co.Contains(((Skill)clbKyNang.Items[i]).SkillNo));
    }

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        try { if (DangChon != null) HienThi(); }
        catch (Exception ex) { UI.Loi(ex); }
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        if (DangChon is not { } c) return;
        try
        {
            var kyNang = clbKyNang.CheckedItems.Cast<Skill>().Select(s => s.SkillNo).ToList();
            bll.CapNhat(c.CVNo, txtHoTen.Text, txtEmail.Text, txtKinhNghiem.Text, txtLuong.Text, kyNang);
            TaiLai(c.CVNo);
            MessageBox.Show("Cập nhật thành công.");
        }
        catch (Exception ex) { UI.Loi(ex); }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (DangChon is not { } c || !UI.XacNhan($"Xóa ứng viên {c.FullName}?")) return;
        try { bll.Xoa(c.CVNo); TaiLai(); }
        catch (Exception ex) { UI.Loi(ex); }
    }

    private void mnuTim_Click(object? sender, EventArgs e)
    {
        using var f = new FormTimUngVien();
        f.ShowDialog();
    }
}
