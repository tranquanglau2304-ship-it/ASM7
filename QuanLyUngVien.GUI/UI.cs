namespace QuanLyUngVien.GUI;

// Hàm dựng giao diện dùng chung cho các form
static class UI
{
    public static void Loi(Exception ex) => MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool XacNhan(string cauHoi) => MessageBox.Show(cauHoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}
