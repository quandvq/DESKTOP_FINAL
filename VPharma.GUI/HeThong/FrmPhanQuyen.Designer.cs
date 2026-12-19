namespace VPharma.GUI.HeThong
{
    partial class FrmPhanQuyen
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.Panel pnlVaiTro;
        private System.Windows.Forms.ListBox lstVaiTro;
        private System.Windows.Forms.Label lblVaiTro;
        private System.Windows.Forms.Panel pnlQuyen;
        private System.Windows.Forms.DataGridView dgvPhanQuyen;
        private System.Windows.Forms.FlowLayoutPanel flpNutTacVu;
        private System.Windows.Forms.Label lblChucNang;
        private System.Windows.Forms.Button btnChonTatCa;
        private System.Windows.Forms.Button btnBoChonTatCa;
        private System.Windows.Forms.Button btnLuuPhanQuyen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNhomChucNang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenChucNang;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDuocPhep;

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
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.pnlVaiTro = new System.Windows.Forms.Panel();
            this.lstVaiTro = new System.Windows.Forms.ListBox();
            this.lblVaiTro = new System.Windows.Forms.Label();
            this.pnlQuyen = new System.Windows.Forms.Panel();
            this.dgvPhanQuyen = new System.Windows.Forms.DataGridView();
            this.colNhomChucNang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenChucNang = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDuocPhep = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.flpNutTacVu = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLuuPhanQuyen = new System.Windows.Forms.Button();
            this.btnBoChonTatCa = new System.Windows.Forms.Button();
            this.btnChonTatCa = new System.Windows.Forms.Button();
            this.lblChucNang = new System.Windows.Forms.Label();
            this.pnlVaiTro.SuspendLayout();
            this.pnlQuyen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhanQuyen)).BeginInit();
            this.flpNutTacVu.SuspendLayout();
            this.SuspendLayout();
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new System.Drawing.Point(20, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(145, 19);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Phân quyền chức năng";
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.Location = new System.Drawing.Point(20, 46);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(316, 19);
            this.lblGhiChu.TabIndex = 1;
            this.lblGhiChu.Text = "Thay đổi có hiệu lực từ lần đăng nhập tiếp theo.";
            this.pnlVaiTro.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlVaiTro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlVaiTro.Controls.Add(this.lstVaiTro);
            this.pnlVaiTro.Controls.Add(this.lblVaiTro);
            this.pnlVaiTro.Location = new System.Drawing.Point(20, 78);
            this.pnlVaiTro.Name = "pnlVaiTro";
            this.pnlVaiTro.Padding = new System.Windows.Forms.Padding(12);
            this.pnlVaiTro.Size = new System.Drawing.Size(240, 502);
            this.pnlVaiTro.TabIndex = 2;
            this.lstVaiTro.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstVaiTro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstVaiTro.FormattingEnabled = true;
            this.lstVaiTro.IntegralHeight = false;
            this.lstVaiTro.ItemHeight = 19;
            this.lstVaiTro.Location = new System.Drawing.Point(12, 42);
            this.lstVaiTro.Name = "lstVaiTro";
            this.lstVaiTro.Size = new System.Drawing.Size(214, 446);
            this.lstVaiTro.TabIndex = 1;
            this.lblVaiTro.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblVaiTro.Location = new System.Drawing.Point(12, 12);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Size = new System.Drawing.Size(214, 30);
            this.lblVaiTro.TabIndex = 0;
            this.lblVaiTro.Text = "Vai trò";
            this.pnlQuyen.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlQuyen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlQuyen.Controls.Add(this.dgvPhanQuyen);
            this.pnlQuyen.Controls.Add(this.flpNutTacVu);
            this.pnlQuyen.Controls.Add(this.lblChucNang);
            this.pnlQuyen.Location = new System.Drawing.Point(276, 78);
            this.pnlQuyen.Name = "pnlQuyen";
            this.pnlQuyen.Padding = new System.Windows.Forms.Padding(12);
            this.pnlQuyen.Size = new System.Drawing.Size(664, 502);
            this.pnlQuyen.TabIndex = 3;
            this.dgvPhanQuyen.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPhanQuyen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNhomChucNang,
            this.colTenChucNang,
            this.colDuocPhep});
            this.dgvPhanQuyen.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPhanQuyen.Location = new System.Drawing.Point(12, 42);
            this.dgvPhanQuyen.Name = "dgvPhanQuyen";
            this.dgvPhanQuyen.Size = new System.Drawing.Size(638, 394);
            this.dgvPhanQuyen.TabIndex = 1;
            this.colNhomChucNang.DataPropertyName = "NhomChucNang";
            this.colNhomChucNang.FillWeight = 28F;
            this.colNhomChucNang.HeaderText = "Nhóm";
            this.colNhomChucNang.Name = "colNhomChucNang";
            this.colNhomChucNang.ReadOnly = true;
            this.colTenChucNang.DataPropertyName = "TenChucNang";
            this.colTenChucNang.FillWeight = 52F;
            this.colTenChucNang.HeaderText = "Chức năng";
            this.colTenChucNang.Name = "colTenChucNang";
            this.colTenChucNang.ReadOnly = true;
            this.colDuocPhep.DataPropertyName = "DuocPhep";
            this.colDuocPhep.FillWeight = 20F;
            this.colDuocPhep.HeaderText = "Được phép";
            this.colDuocPhep.Name = "colDuocPhep";
            this.flpNutTacVu.AutoSize = true;
            this.flpNutTacVu.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.flpNutTacVu.Controls.Add(this.btnLuuPhanQuyen);
            this.flpNutTacVu.Controls.Add(this.btnBoChonTatCa);
            this.flpNutTacVu.Controls.Add(this.btnChonTatCa);
            this.flpNutTacVu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flpNutTacVu.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpNutTacVu.Location = new System.Drawing.Point(12, 436);
            this.flpNutTacVu.Name = "flpNutTacVu";
            this.flpNutTacVu.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.flpNutTacVu.Size = new System.Drawing.Size(638, 52);
            this.flpNutTacVu.TabIndex = 2;
            this.flpNutTacVu.WrapContents = false;
            this.btnLuuPhanQuyen.AutoSize = true;
            this.btnLuuPhanQuyen.Location = new System.Drawing.Point(463, 12);
            this.btnLuuPhanQuyen.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnLuuPhanQuyen.MinimumSize = new System.Drawing.Size(140, 40);
            this.btnLuuPhanQuyen.Name = "btnLuuPhanQuyen";
            this.btnLuuPhanQuyen.Size = new System.Drawing.Size(175, 40);
            this.btnLuuPhanQuyen.TabIndex = 2;
            this.btnLuuPhanQuyen.Text = "Lưu phân quyền";
            this.btnLuuPhanQuyen.UseVisualStyleBackColor = true;
            this.btnBoChonTatCa.AutoSize = true;
            this.btnBoChonTatCa.Location = new System.Drawing.Point(295, 12);
            this.btnBoChonTatCa.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnBoChonTatCa.MinimumSize = new System.Drawing.Size(140, 40);
            this.btnBoChonTatCa.Name = "btnBoChonTatCa";
            this.btnBoChonTatCa.Size = new System.Drawing.Size(160, 40);
            this.btnBoChonTatCa.TabIndex = 1;
            this.btnBoChonTatCa.Text = "Bỏ chọn tất cả";
            this.btnBoChonTatCa.UseVisualStyleBackColor = true;
            this.btnChonTatCa.AutoSize = true;
            this.btnChonTatCa.Location = new System.Drawing.Point(147, 12);
            this.btnChonTatCa.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.btnChonTatCa.MinimumSize = new System.Drawing.Size(120, 40);
            this.btnChonTatCa.Name = "btnChonTatCa";
            this.btnChonTatCa.Size = new System.Drawing.Size(140, 40);
            this.btnChonTatCa.TabIndex = 0;
            this.btnChonTatCa.Text = "Chọn tất cả";
            this.btnChonTatCa.UseVisualStyleBackColor = true;
            this.lblChucNang.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChucNang.Location = new System.Drawing.Point(12, 12);
            this.lblChucNang.Name = "lblChucNang";
            this.lblChucNang.Size = new System.Drawing.Size(638, 30);
            this.lblChucNang.TabIndex = 0;
            this.lblChucNang.Text = "Danh sách chức năng";
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.pnlQuyen);
            this.Controls.Add(this.pnlVaiTro);
            this.Controls.Add(this.lblGhiChu);
            this.Controls.Add(this.lblTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(860, 520);
            this.Name = "FrmPhanQuyen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phân quyền chức năng";
            this.pnlVaiTro.ResumeLayout(false);
            this.pnlQuyen.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPhanQuyen)).EndInit();
            this.flpNutTacVu.ResumeLayout(false);
            this.flpNutTacVu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
