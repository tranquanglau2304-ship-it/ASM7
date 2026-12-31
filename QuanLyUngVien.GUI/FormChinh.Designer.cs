namespace QuanLyUngVien.GUI
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.grp = new System.Windows.Forms.GroupBox();
            this.lbl0 = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtKinhNghiem = new System.Windows.Forms.TextBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txtLuong = new System.Windows.Forms.TextBox();
            this.lblKyNang = new System.Windows.Forms.Label();
            this.clbKyNang = new System.Windows.Forms.CheckedListBox();
            this.btnCapNhat = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.dgvCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.mnuTim = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuChucNang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.SuspendLayout();
            this.grp.Name = "grp";
            this.grp.Location = new System.Drawing.Point(10, 80);
            this.grp.Size = new System.Drawing.Size(390, 445);
            this.grp.Text = "Thông tin ứng viên";
            this.Controls.Add(this.grp);
            this.lbl0.Name = "lbl0";
            this.lbl0.Location = new System.Drawing.Point(10, 38);
            this.lbl0.Size = new System.Drawing.Size(160, 23);
            this.lbl0.Text = "Họ tên ứng viên";
            this.grp.Controls.Add(this.lbl0);
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Location = new System.Drawing.Point(175, 35);
            this.txtHoTen.Size = new System.Drawing.Size(200, 27);
            this.grp.Controls.Add(this.txtHoTen);
            this.lbl1.Name = "lbl1";
            this.lbl1.Location = new System.Drawing.Point(10, 86);
            this.lbl1.Size = new System.Drawing.Size(160, 23);
            this.lbl1.Text = "Email";
            this.grp.Controls.Add(this.lbl1);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Location = new System.Drawing.Point(175, 83);
            this.txtEmail.Size = new System.Drawing.Size(200, 27);
            this.grp.Controls.Add(this.txtEmail);
            this.lbl2.Name = "lbl2";
            this.lbl2.Location = new System.Drawing.Point(10, 134);
            this.lbl2.Size = new System.Drawing.Size(160, 23);
            this.lbl2.Text = "Số năm kinh nghiệm";
            this.grp.Controls.Add(this.lbl2);
            this.txtKinhNghiem.Name = "txtKinhNghiem";
            this.txtKinhNghiem.Location = new System.Drawing.Point(175, 131);
            this.txtKinhNghiem.Size = new System.Drawing.Size(200, 27);
            this.grp.Controls.Add(this.txtKinhNghiem);
            this.lbl3.Name = "lbl3";
            this.lbl3.Location = new System.Drawing.Point(10, 182);
            this.lbl3.Size = new System.Drawing.Size(160, 23);
            this.lbl3.Text = "Mức lương mong muốn";
            this.grp.Controls.Add(this.lbl3);
            this.txtLuong.Name = "txtLuong";
            this.txtLuong.Location = new System.Drawing.Point(175, 179);
            this.txtLuong.Size = new System.Drawing.Size(200, 27);
            this.grp.Controls.Add(this.txtLuong);
            this.lblKyNang.Name = "lblKyNang";
            this.lblKyNang.Location = new System.Drawing.Point(10, 230);
            this.lblKyNang.Size = new System.Drawing.Size(165, 23);
            this.lblKyNang.Text = "Kỹ năng";
            this.grp.Controls.Add(this.lblKyNang);
            this.clbKyNang.Name = "clbKyNang";
            this.clbKyNang.Location = new System.Drawing.Point(175, 227);
            this.clbKyNang.Size = new System.Drawing.Size(200, 136);
            this.clbKyNang.CheckOnClick = true;
            this.grp.Controls.Add(this.clbKyNang);
            this.btnCapNhat.Name = "btnCapNhat";
            this.btnCapNhat.Location = new System.Drawing.Point(20, 385);
            this.btnCapNhat.Size = new System.Drawing.Size(110, 35);
            this.btnCapNhat.Text = "Cập Nhật";
            this.btnCapNhat.Click += new System.EventHandler(this.btnCapNhat_Click);
            this.grp.Controls.Add(this.btnCapNhat);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Location = new System.Drawing.Point(150, 385);
            this.btnXoa.Size = new System.Drawing.Size(110, 35);
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.grp.Controls.Add(this.btnXoa);
            this.dgvCol0.Name = "dgvCol0";
            this.dgvCol0.HeaderText = "CVNo";
            this.dgvCol1.Name = "dgvCol1";
            this.dgvCol1.HeaderText = "Họ và tên";
            this.dgvCol2.Name = "dgvCol2";
            this.dgvCol2.HeaderText = "Email";
            this.dgvCol3.Name = "dgvCol3";
            this.dgvCol3.HeaderText = "Kinh nghiệm";
            this.dgvCol4.Name = "dgvCol4";
            this.dgvCol4.HeaderText = "Mức lương";
            this.dgv.Name = "dgv";
            this.dgv.Location = new System.Drawing.Point(415, 88);
            this.dgv.Size = new System.Drawing.Size(610, 437);
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.MultiSelect = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dgvCol0, this.dgvCol1, this.dgvCol2, this.dgvCol3, this.dgvCol4 });
            this.dgv.SelectionChanged += new System.EventHandler(this.dgv_SelectionChanged);
            this.Controls.Add(this.dgv);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Location = new System.Drawing.Point(0, 35);
            this.lblTieuDe.Size = new System.Drawing.Size(1040, 40);
            this.lblTieuDe.Text = "Quản lý thông tin hồ sơ ứng viên";
            this.lblTieuDe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTieuDe.ForeColor = System.Drawing.Color.Blue;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.Controls.Add(this.lblTieuDe);
            this.mnuTim.Name = "mnuTim";
            this.mnuTim.Text = "Tìm ứng viên phù hợp";
            this.mnuTim.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F;
            this.mnuTim.Click += new System.EventHandler(this.mnuTim_Click);
            this.mnuChucNang.Name = "mnuChucNang";
            this.mnuChucNang.Text = "Chức năng";
            this.mnuChucNang.DropDownItems.Add(this.mnuTim);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(1040, 28);
            this.menuStrip1.Items.Add(this.mnuChucNang);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.ClientSize = new System.Drawing.Size(1040, 540);
            this.Name = "FormChinh";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ứng tuyển";
            this.Load += new System.EventHandler(this.FormChinh_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.GroupBox grp;
        private System.Windows.Forms.Label lbl0;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtKinhNghiem;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.TextBox txtLuong;
        private System.Windows.Forms.Label lblKyNang;
        private System.Windows.Forms.CheckedListBox clbKyNang;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol4;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.ToolStripMenuItem mnuTim;
        private System.Windows.Forms.ToolStripMenuItem mnuChucNang;
        private System.Windows.Forms.MenuStrip menuStrip1;
    }
}
