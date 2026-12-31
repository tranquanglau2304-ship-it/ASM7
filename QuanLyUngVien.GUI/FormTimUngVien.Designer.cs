namespace QuanLyUngVien.GUI
{
    partial class FormTimUngVien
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
            this.lblViTri = new System.Windows.Forms.Label();
            this.cboViTri = new System.Windows.Forms.ComboBox();
            this.grp = new System.Windows.Forms.GroupBox();
            this.lbl0 = new System.Windows.Forms.Label();
            this.txtKinhNghiem = new System.Windows.Forms.TextBox();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtLuong = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtKyNang = new System.Windows.Forms.TextBox();
            this.lblKetQua = new System.Windows.Forms.Label();
            this.dgvCol0 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgvCol4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv = new System.Windows.Forms.DataGridView();
            this.btnExport = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.lblViTri.Name = "lblViTri";
            this.lblViTri.Location = new System.Drawing.Point(20, 23);
            this.lblViTri.Size = new System.Drawing.Size(135, 23);
            this.lblViTri.Text = "Vị trí ứng tuyển";
            this.Controls.Add(this.lblViTri);
            this.cboViTri.Name = "cboViTri";
            this.cboViTri.Location = new System.Drawing.Point(160, 20);
            this.cboViTri.Size = new System.Drawing.Size(400, 28);
            this.cboViTri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboViTri.SelectedIndexChanged += new System.EventHandler(this.cboViTri_SelectedIndexChanged);
            this.Controls.Add(this.cboViTri);
            this.grp.Name = "grp";
            this.grp.Location = new System.Drawing.Point(160, 60);
            this.grp.Size = new System.Drawing.Size(520, 140);
            this.grp.Text = "Thông tin mô tả";
            this.grp.Enabled = false;
            this.Controls.Add(this.grp);
            this.lbl0.Name = "lbl0";
            this.lbl0.Location = new System.Drawing.Point(10, 31);
            this.lbl0.Size = new System.Drawing.Size(215, 23);
            this.lbl0.Text = "Yêu cầu kinh nghiệm ít nhất";
            this.grp.Controls.Add(this.lbl0);
            this.txtKinhNghiem.Name = "txtKinhNghiem";
            this.txtKinhNghiem.Location = new System.Drawing.Point(230, 28);
            this.txtKinhNghiem.Size = new System.Drawing.Size(270, 27);
            this.grp.Controls.Add(this.txtKinhNghiem);
            this.lbl1.Name = "lbl1";
            this.lbl1.Location = new System.Drawing.Point(10, 66);
            this.lbl1.Size = new System.Drawing.Size(215, 23);
            this.lbl1.Text = "Mức lương";
            this.grp.Controls.Add(this.lbl1);
            this.txtLuong.Name = "txtLuong";
            this.txtLuong.Location = new System.Drawing.Point(230, 63);
            this.txtLuong.Size = new System.Drawing.Size(270, 27);
            this.grp.Controls.Add(this.txtLuong);
            this.lbl2.Name = "lbl2";
            this.lbl2.Location = new System.Drawing.Point(10, 101);
            this.lbl2.Size = new System.Drawing.Size(215, 23);
            this.lbl2.Text = "Skill";
            this.grp.Controls.Add(this.lbl2);
            this.txtKyNang.Name = "txtKyNang";
            this.txtKyNang.Location = new System.Drawing.Point(230, 98);
            this.txtKyNang.Size = new System.Drawing.Size(270, 27);
            this.grp.Controls.Add(this.txtKyNang);
            this.lblKetQua.Name = "lblKetQua";
            this.lblKetQua.Location = new System.Drawing.Point(20, 215);
            this.lblKetQua.Size = new System.Drawing.Size(300, 23);
            this.lblKetQua.Text = "Ứng viên phù hợp";
            this.Controls.Add(this.lblKetQua);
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
            this.dgv.Location = new System.Drawing.Point(20, 245);
            this.dgv.Size = new System.Drawing.Size(660, 235);
            this.dgv.ReadOnly = true;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.MultiSelect = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.dgvCol0, this.dgvCol1, this.dgvCol2, this.dgvCol3, this.dgvCol4 });
            this.Controls.Add(this.dgv);
            this.btnExport.Name = "btnExport";
            this.btnExport.Location = new System.Drawing.Point(570, 492);
            this.btnExport.Size = new System.Drawing.Size(110, 35);
            this.btnExport.Text = "Export";
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.Controls.Add(this.btnExport);
            this.ClientSize = new System.Drawing.Size(700, 540);
            this.Name = "FormTimUngVien";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tìm ứng viên phù hợp";
            this.Load += new System.EventHandler(this.FormTimUngVien_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label lblViTri;
        private System.Windows.Forms.ComboBox cboViTri;
        private System.Windows.Forms.GroupBox grp;
        private System.Windows.Forms.Label lbl0;
        private System.Windows.Forms.TextBox txtKinhNghiem;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TextBox txtLuong;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.TextBox txtKyNang;
        private System.Windows.Forms.Label lblKetQua;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol0;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dgvCol4;
        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Button btnExport;
    }
}
