namespace VPharma.GUI.HeThong
{
    partial class FrmDangNhap
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlKhungDangNhap;
        private System.Windows.Forms.Panel pnlBieuTuong;
        private System.Windows.Forms.Label lblChuV;
        private System.Windows.Forms.Label lblTenThuongHieu;
        private System.Windows.Forms.Label lblMoTaHeThong;
        private System.Windows.Forms.Label lblTenDangNhap;
        private System.Windows.Forms.TextBox txtTenDangNhap;
        private System.Windows.Forms.Label lblMatKhau;
        private System.Windows.Forms.TextBox txtMatKhau;
        private System.Windows.Forms.CheckBox chkHienMatKhau;
        private System.Windows.Forms.Panel pnlThongBaoLoi;
        private System.Windows.Forms.Label lblThongBaoLoi;
        private System.Windows.Forms.Button btnDangNhap;
        private System.Windows.Forms.Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlKhungDangNhap = new System.Windows.Forms.Panel();
            this.btnThoat = new System.Windows.Forms.Button();
            this.btnDangNhap = new System.Windows.Forms.Button();
            this.pnlThongBaoLoi = new System.Windows.Forms.Panel();
            this.lblThongBaoLoi = new System.Windows.Forms.Label();
            this.chkHienMatKhau = new System.Windows.Forms.CheckBox();
            this.txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new System.Windows.Forms.Label();
            this.txtTenDangNhap = new System.Windows.Forms.TextBox();
            this.lblTenDangNhap = new System.Windows.Forms.Label();
            this.lblMoTaHeThong = new System.Windows.Forms.Label();
            this.lblTenThuongHieu = new System.Windows.Forms.Label();
            this.pnlBieuTuong = new System.Windows.Forms.Panel();
            this.lblChuV = new System.Windows.Forms.Label();
            this.pnlKhungDangNhap.SuspendLayout();
            this.pnlThongBaoLoi.SuspendLayout();
            this.pnlBieuTuong.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKhungDangNhap
            // 
            this.pnlKhungDangNhap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhungDangNhap.Controls.Add(this.btnThoat);
            this.pnlKhungDangNhap.Controls.Add(this.btnDangNhap);
            this.pnlKhungDangNhap.Controls.Add(this.pnlThongBaoLoi);
            this.pnlKhungDangNhap.Controls.Add(this.chkHienMatKhau);
            this.pnlKhungDangNhap.Controls.Add(this.txtMatKhau);
            this.pnlKhungDangNhap.Controls.Add(this.lblMatKhau);
            this.pnlKhungDangNhap.Controls.Add(this.txtTenDangNhap);
            this.pnlKhungDangNhap.Controls.Add(this.lblTenDangNhap);
            this.pnlKhungDangNhap.Controls.Add(this.lblMoTaHeThong);
            this.pnlKhungDangNhap.Controls.Add(this.lblTenThuongHieu);
            this.pnlKhungDangNhap.Controls.Add(this.pnlBieuTuong);
            this.pnlKhungDangNhap.Location = new System.Drawing.Point(24, 20);
            this.pnlKhungDangNhap.Name = "pnlKhungDangNhap";
            this.pnlKhungDangNhap.Size = new System.Drawing.Size(392, 430);
            this.pnlKhungDangNhap.TabIndex = 0;
            // 
            // btnThoat
            // 
            this.btnThoat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnThoat.Location = new System.Drawing.Point(224, 366);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(140, 40);
            this.btnThoat.TabIndex = 10;
            this.btnThoat.Text = "Thoát (Esc)";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);
            // 
            // btnDangNhap
            // 
            this.btnDangNhap.Location = new System.Drawing.Point(28, 366);
            this.btnDangNhap.Name = "btnDangNhap";
            this.btnDangNhap.Size = new System.Drawing.Size(186, 40);
            this.btnDangNhap.TabIndex = 9;
            this.btnDangNhap.Text = "Đăng nhập (Enter)";
            this.btnDangNhap.UseVisualStyleBackColor = true;
            this.btnDangNhap.Click += new System.EventHandler(this.btnDangNhap_Click);
            // 
            // pnlThongBaoLoi
            // 
            this.pnlThongBaoLoi.Controls.Add(this.lblThongBaoLoi);
            this.pnlThongBaoLoi.Location = new System.Drawing.Point(28, 304);
            this.pnlThongBaoLoi.Name = "pnlThongBaoLoi";
            this.pnlThongBaoLoi.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlThongBaoLoi.Size = new System.Drawing.Size(336, 48);
            this.pnlThongBaoLoi.TabIndex = 8;
            this.pnlThongBaoLoi.Visible = false;
            // 
            // lblThongBaoLoi
            // 
            this.lblThongBaoLoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblThongBaoLoi.Location = new System.Drawing.Point(10, 6);
            this.lblThongBaoLoi.Name = "lblThongBaoLoi";
            this.lblThongBaoLoi.Size = new System.Drawing.Size(316, 36);
            this.lblThongBaoLoi.TabIndex = 0;
            this.lblThongBaoLoi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkHienMatKhau
            // 
            this.chkHienMatKhau.AutoSize = true;
            this.chkHienMatKhau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHienMatKhau.Location = new System.Drawing.Point(28, 272);
            this.chkHienMatKhau.Name = "chkHienMatKhau";
            this.chkHienMatKhau.Size = new System.Drawing.Size(221, 41);
            this.chkHienMatKhau.TabIndex = 7;
            this.chkHienMatKhau.Text = "Hiện mật khẩu";
            this.chkHienMatKhau.UseVisualStyleBackColor = true;
            this.chkHienMatKhau.CheckedChanged += new System.EventHandler(this.chkHienMatKhau_CheckedChanged);
            // 
            // txtMatKhau
            // 
            this.txtMatKhau.Location = new System.Drawing.Point(28, 238);
            this.txtMatKhau.MaxLength = 100;
            this.txtMatKhau.Name = "txtMatKhau";
            this.txtMatKhau.Size = new System.Drawing.Size(336, 43);
            this.txtMatKhau.TabIndex = 6;
            this.txtMatKhau.UseSystemPasswordChar = true;
            this.txtMatKhau.TextChanged += new System.EventHandler(this.oNhapLieu_TextChanged);
            // 
            // lblMatKhau
            // 
            this.lblMatKhau.AutoSize = true;
            this.lblMatKhau.Location = new System.Drawing.Point(28, 214);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Size = new System.Drawing.Size(128, 37);
            this.lblMatKhau.TabIndex = 5;
            this.lblMatKhau.Text = "Mật khẩu";
            // 
            // txtTenDangNhap
            // 
            this.txtTenDangNhap.Location = new System.Drawing.Point(28, 176);
            this.txtTenDangNhap.MaxLength = 50;
            this.txtTenDangNhap.Name = "txtTenDangNhap";
            this.txtTenDangNhap.Size = new System.Drawing.Size(336, 43);
            this.txtTenDangNhap.TabIndex = 4;
            this.txtTenDangNhap.TextChanged += new System.EventHandler(this.oNhapLieu_TextChanged);
            // 
            // lblTenDangNhap
            // 
            this.lblTenDangNhap.AutoSize = true;
            this.lblTenDangNhap.Location = new System.Drawing.Point(28, 152);
            this.lblTenDangNhap.Name = "lblTenDangNhap";
            this.lblTenDangNhap.Size = new System.Drawing.Size(192, 37);
            this.lblTenDangNhap.TabIndex = 3;
            this.lblTenDangNhap.Text = "Tên đăng nhập";
            // 
            // lblMoTaHeThong
            // 
            this.lblMoTaHeThong.Location = new System.Drawing.Point(28, 114);
            this.lblMoTaHeThong.Name = "lblMoTaHeThong";
            this.lblMoTaHeThong.Size = new System.Drawing.Size(336, 22);
            this.lblMoTaHeThong.TabIndex = 2;
            this.lblMoTaHeThong.Text = "Hệ thống quản lý nhà thuốc";
            this.lblMoTaHeThong.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTenThuongHieu
            // 
            this.lblTenThuongHieu.Location = new System.Drawing.Point(28, 80);
            this.lblTenThuongHieu.Name = "lblTenThuongHieu";
            this.lblTenThuongHieu.Size = new System.Drawing.Size(336, 34);
            this.lblTenThuongHieu.TabIndex = 1;
            this.lblTenThuongHieu.Text = "V-PHARMA";
            this.lblTenThuongHieu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlBieuTuong
            // 
            this.pnlBieuTuong.Controls.Add(this.lblChuV);
            this.pnlBieuTuong.Location = new System.Drawing.Point(172, 24);
            this.pnlBieuTuong.Name = "pnlBieuTuong";
            this.pnlBieuTuong.Size = new System.Drawing.Size(48, 48);
            this.pnlBieuTuong.TabIndex = 0;
            // 
            // lblChuV
            // 
            this.lblChuV.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblChuV.Location = new System.Drawing.Point(0, 0);
            this.lblChuV.Name = "lblChuV";
            this.lblChuV.Size = new System.Drawing.Size(48, 48);
            this.lblChuV.TabIndex = 0;
            this.lblChuV.Text = "V";
            this.lblChuV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmDangNhap
            // 
            this.AcceptButton = this.btnDangNhap;
            this.AutoScaleDimensions = new System.Drawing.SizeF(15F, 37F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnThoat;
            this.ClientSize = new System.Drawing.Size(445, 506);
            this.Controls.Add(this.pnlKhungDangNhap);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.MinimumSize = new System.Drawing.Size(460, 510);
            this.Name = "FrmDangNhap";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Resize += new System.EventHandler(this.FrmDangNhap_Resize);
            this.Text = "Đăng nhập – V-Pharma";
            this.pnlKhungDangNhap.ResumeLayout(false);
            this.pnlKhungDangNhap.PerformLayout();
            this.pnlThongBaoLoi.ResumeLayout(false);
            this.pnlBieuTuong.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}