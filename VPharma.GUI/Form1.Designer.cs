namespace VPharma.GUI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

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
            this.pnlTieuDe = new System.Windows.Forms.Panel();
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.pnlLoc = new System.Windows.Forms.Panel();
            this.lblTimSanPham = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.lblNhom = new System.Windows.Forms.Label();
            this.cboNhom = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.pnlNoiDung = new System.Windows.Forms.Panel();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tpTheoSanPham = new System.Windows.Forms.TabPage();
            this.dgvTheoSanPham = new System.Windows.Forms.DataGridView();
            this.tpTheoLo = new System.Windows.Forms.TabPage();
            this.dgvTheoLo = new System.Windows.Forms.DataGridView();
            this.pnlChuThich = new System.Windows.Forms.FlowLayoutPanel();
            this.lblHetHan = new System.Windows.Forms.Label();
            this.lblHanGap = new System.Windows.Forms.Label();
            this.lblSapHetHan = new System.Windows.Forms.Label();
            this.lblGhiChu = new System.Windows.Forms.Label();
            this.tpCanhBao = new System.Windows.Forms.TabPage();
            this.dgvCanhBao = new System.Windows.Forms.DataGridView();
            this.tpLichSu = new System.Windows.Forms.TabPage();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.pnlTieuDe.SuspendLayout();
            this.pnlLoc.SuspendLayout();
            this.pnlNoiDung.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tpTheoSanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoSanPham)).BeginInit();
            this.tpTheoLo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoLo)).BeginInit();
            this.pnlChuThich.SuspendLayout();
            this.tpCanhBao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBao)).BeginInit();
            this.tpLichSu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTieuDe
            // 
            this.pnlTieuDe.Controls.Add(this.lblTieuDe);
            this.pnlTieuDe.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTieuDe.Location = new System.Drawing.Point(0, 0);
            this.pnlTieuDe.Name = "pnlTieuDe";
            this.pnlTieuDe.Size = new System.Drawing.Size(1200, 64);
            this.pnlTieuDe.TabIndex = 2;
            // 
            // lblTieuDe
            // 
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTieuDe.ForeColor = System.Drawing.Color.FromArgb(22, 58, 104);
            this.lblTieuDe.Location = new System.Drawing.Point(26, 14);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(268, 32);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "Tồn kho và cảnh báo";
            // 
            // pnlLoc
            // 
            this.pnlLoc.Controls.Add(this.lblTimSanPham);
            this.pnlLoc.Controls.Add(this.txtTimKiem);
            this.pnlLoc.Controls.Add(this.lblNhom);
            this.pnlLoc.Controls.Add(this.cboNhom);
            this.pnlLoc.Controls.Add(this.btnTim);
            this.pnlLoc.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLoc.Location = new System.Drawing.Point(0, 64);
            this.pnlLoc.Name = "pnlLoc";
            this.pnlLoc.Size = new System.Drawing.Size(1200, 80);
            this.pnlLoc.TabIndex = 1;
            // 
            // lblTimSanPham
            // 
            this.lblTimSanPham.AutoSize = true;
            this.lblTimSanPham.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblTimSanPham.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTimSanPham.Location = new System.Drawing.Point(30, 8);
            this.lblTimSanPham.Name = "lblTimSanPham";
            this.lblTimSanPham.Size = new System.Drawing.Size(84, 15);
            this.lblTimSanPham.TabIndex = 0;
            this.lblTimSanPham.Text = "Tìm sản phẩm";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtTimKiem.Location = new System.Drawing.Point(30, 30);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(250, 27);
            this.txtTimKiem.TabIndex = 1;
            this.txtTimKiem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimKiem_KeyDown);
            // 
            // lblNhom
            // 
            this.lblNhom.AutoSize = true;
            this.lblNhom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblNhom.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblNhom.Location = new System.Drawing.Point(300, 8);
            this.lblNhom.Name = "lblNhom";
            this.lblNhom.Size = new System.Drawing.Size(40, 15);
            this.lblNhom.TabIndex = 2;
            this.lblNhom.Text = "Nhóm";
            // 
            // cboNhom
            // 
            this.cboNhom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhom.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.cboNhom.FormattingEnabled = true;
            this.cboNhom.Location = new System.Drawing.Point(300, 30);
            this.cboNhom.Name = "cboNhom";
            this.cboNhom.Size = new System.Drawing.Size(180, 27);
            this.cboNhom.TabIndex = 3;
            // 
            // btnTim
            // 
            this.btnTim.BackColor = System.Drawing.Color.FromArgb(26, 80, 163);
            this.btnTim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTim.FlatAppearance.BorderSize = 0;
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(498, 28);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(86, 32);
            this.btnTim.TabIndex = 4;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // pnlNoiDung
            // 
            this.pnlNoiDung.Controls.Add(this.tabMain);
            this.pnlNoiDung.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlNoiDung.Location = new System.Drawing.Point(0, 144);
            this.pnlNoiDung.Name = "pnlNoiDung";
            this.pnlNoiDung.Padding = new System.Windows.Forms.Padding(30, 0, 30, 24);
            this.pnlNoiDung.Size = new System.Drawing.Size(1200, 576);
            this.pnlNoiDung.TabIndex = 0;
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tpTheoSanPham);
            this.tabMain.Controls.Add(this.tpTheoLo);
            this.tabMain.Controls.Add(this.tpCanhBao);
            this.tabMain.Controls.Add(this.tpLichSu);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.tabMain.ItemSize = new System.Drawing.Size(150, 32);
            this.tabMain.Location = new System.Drawing.Point(30, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 1;
            this.tabMain.Size = new System.Drawing.Size(1140, 552);
            this.tabMain.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tabMain.TabIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tpTheoSanPham
            // 
            this.tpTheoSanPham.BackColor = System.Drawing.Color.White;
            this.tpTheoSanPham.Controls.Add(this.dgvTheoSanPham);
            this.tpTheoSanPham.Location = new System.Drawing.Point(4, 36);
            this.tpTheoSanPham.Name = "tpTheoSanPham";
            this.tpTheoSanPham.Size = new System.Drawing.Size(1132, 512);
            this.tpTheoSanPham.TabIndex = 0;
            this.tpTheoSanPham.Text = "Theo sản phẩm";
            // 
            // dgvTheoSanPham
            // 
            this.dgvTheoSanPham.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoSanPham.Location = new System.Drawing.Point(0, 0);
            this.dgvTheoSanPham.Name = "dgvTheoSanPham";
            this.dgvTheoSanPham.Size = new System.Drawing.Size(1132, 512);
            this.dgvTheoSanPham.TabIndex = 0;
            // 
            // tpTheoLo
            // 
            this.tpTheoLo.BackColor = System.Drawing.Color.White;
            this.tpTheoLo.Controls.Add(this.dgvTheoLo);
            this.tpTheoLo.Controls.Add(this.pnlChuThich);
            this.tpTheoLo.Location = new System.Drawing.Point(4, 36);
            this.tpTheoLo.Name = "tpTheoLo";
            this.tpTheoLo.Size = new System.Drawing.Size(1132, 512);
            this.tpTheoLo.TabIndex = 1;
            this.tpTheoLo.Text = "Theo lô";
            // 
            // dgvTheoLo
            // 
            this.dgvTheoLo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTheoLo.Location = new System.Drawing.Point(0, 0);
            this.dgvTheoLo.Name = "dgvTheoLo";
            this.dgvTheoLo.Size = new System.Drawing.Size(1132, 466);
            this.dgvTheoLo.TabIndex = 0;
            // 
            // pnlChuThich
            // 
            this.pnlChuThich.Controls.Add(this.lblHetHan);
            this.pnlChuThich.Controls.Add(this.lblHanGap);
            this.pnlChuThich.Controls.Add(this.lblSapHetHan);
            this.pnlChuThich.Controls.Add(this.lblGhiChu);
            this.pnlChuThich.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlChuThich.Location = new System.Drawing.Point(0, 466);
            this.pnlChuThich.Name = "pnlChuThich";
            this.pnlChuThich.Padding = new System.Windows.Forms.Padding(8, 10, 0, 0);
            this.pnlChuThich.Size = new System.Drawing.Size(1132, 46);
            this.pnlChuThich.TabIndex = 1;
            this.pnlChuThich.WrapContents = false;
            // 
            // lblHetHan
            // 
            this.lblHetHan.AutoSize = true;
            this.lblHetHan.BackColor = System.Drawing.Color.FromArgb(253, 232, 232);
            this.lblHetHan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblHetHan.ForeColor = System.Drawing.Color.FromArgb(200, 30, 30);
            this.lblHetHan.Location = new System.Drawing.Point(8, 10);
            this.lblHetHan.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHetHan.Name = "lblHetHan";
            this.lblHetHan.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblHetHan.Size = new System.Drawing.Size(98, 23);
            this.lblHetHan.TabIndex = 0;
            this.lblHetHan.Text = "0 lô hết hạn";
            // 
            // lblHanGap
            // 
            this.lblHanGap.AutoSize = true;
            this.lblHanGap.BackColor = System.Drawing.Color.FromArgb(255, 222, 190);
            this.lblHanGap.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblHanGap.ForeColor = System.Drawing.Color.FromArgb(175, 70, 0);
            this.lblHanGap.Location = new System.Drawing.Point(114, 10);
            this.lblHanGap.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.lblHanGap.Name = "lblHanGap";
            this.lblHanGap.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblHanGap.Size = new System.Drawing.Size(140, 23);
            this.lblHanGap.TabIndex = 1;
            this.lblHanGap.Text = "0 lô còn ≤ 30 ngày";
            // 
            // lblSapHetHan
            // 
            this.lblSapHetHan.AutoSize = true;
            this.lblSapHetHan.BackColor = System.Drawing.Color.FromArgb(255, 246, 196);
            this.lblSapHetHan.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.lblSapHetHan.ForeColor = System.Drawing.Color.FromArgb(122, 92, 0);
            this.lblSapHetHan.Location = new System.Drawing.Point(262, 10);
            this.lblSapHetHan.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.lblSapHetHan.Name = "lblSapHetHan";
            this.lblSapHetHan.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblSapHetHan.Size = new System.Drawing.Size(150, 23);
            this.lblSapHetHan.TabIndex = 2;
            this.lblSapHetHan.Text = "0 lô còn 31–90 ngày";
            // 
            // lblGhiChu
            // 
            this.lblGhiChu.AutoSize = true;
            this.lblGhiChu.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblGhiChu.Location = new System.Drawing.Point(432, 10);
            this.lblGhiChu.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblGhiChu.Name = "lblGhiChu";
            this.lblGhiChu.Size = new System.Drawing.Size(300, 19);
            this.lblGhiChu.TabIndex = 3;
            this.lblGhiChu.Text = "Lô hết hạn không được tính vào tồn bán được.";
            // 
            // tpCanhBao
            // 
            this.tpCanhBao.BackColor = System.Drawing.Color.White;
            this.tpCanhBao.Controls.Add(this.dgvCanhBao);
            this.tpCanhBao.Location = new System.Drawing.Point(4, 36);
            this.tpCanhBao.Name = "tpCanhBao";
            this.tpCanhBao.Size = new System.Drawing.Size(1132, 512);
            this.tpCanhBao.TabIndex = 2;
            this.tpCanhBao.Text = "Cảnh báo";
            // 
            // dgvCanhBao
            // 
            this.dgvCanhBao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCanhBao.Location = new System.Drawing.Point(0, 0);
            this.dgvCanhBao.Name = "dgvCanhBao";
            this.dgvCanhBao.Size = new System.Drawing.Size(1132, 512);
            this.dgvCanhBao.TabIndex = 0;
            // 
            // tpLichSu
            // 
            this.tpLichSu.BackColor = System.Drawing.Color.White;
            this.tpLichSu.Controls.Add(this.dgvLichSu);
            this.tpLichSu.Location = new System.Drawing.Point(4, 36);
            this.tpLichSu.Name = "tpLichSu";
            this.tpLichSu.Size = new System.Drawing.Size(1132, 512);
            this.tpLichSu.TabIndex = 3;
            this.tpLichSu.Text = "Lịch sử nhập – xuất";
            // 
            // dgvLichSu
            // 
            this.dgvLichSu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLichSu.Location = new System.Drawing.Point(0, 0);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.Size = new System.Drawing.Size(1132, 512);
            this.dgvLichSu.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 248, 252);
            this.ClientSize = new System.Drawing.Size(1200, 720);
            this.Controls.Add(this.pnlNoiDung);
            this.Controls.Add(this.pnlLoc);
            this.Controls.Add(this.pnlTieuDe);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tồn kho và cảnh báo";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlTieuDe.ResumeLayout(false);
            this.pnlTieuDe.PerformLayout();
            this.pnlLoc.ResumeLayout(false);
            this.pnlLoc.PerformLayout();
            this.pnlNoiDung.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tpTheoSanPham.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoSanPham)).EndInit();
            this.tpTheoLo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTheoLo)).EndInit();
            this.pnlChuThich.ResumeLayout(false);
            this.pnlChuThich.PerformLayout();
            this.tpCanhBao.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBao)).EndInit();
            this.tpLichSu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTieuDe;
        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Panel pnlLoc;
        private System.Windows.Forms.Label lblTimSanPham;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Label lblNhom;
        private System.Windows.Forms.ComboBox cboNhom;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Panel pnlNoiDung;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tpTheoSanPham;
        private System.Windows.Forms.DataGridView dgvTheoSanPham;
        private System.Windows.Forms.TabPage tpTheoLo;
        private System.Windows.Forms.DataGridView dgvTheoLo;
        private System.Windows.Forms.FlowLayoutPanel pnlChuThich;
        private System.Windows.Forms.Label lblHetHan;
        private System.Windows.Forms.Label lblHanGap;
        private System.Windows.Forms.Label lblSapHetHan;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.TabPage tpCanhBao;
        private System.Windows.Forms.DataGridView dgvCanhBao;
        private System.Windows.Forms.TabPage tpLichSu;
        private System.Windows.Forms.DataGridView dgvLichSu;
    }
}