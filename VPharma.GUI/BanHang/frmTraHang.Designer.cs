namespace VPharma.GUI.BanHang
{
    partial class frmTraHang
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblThongTinHoaDon = new System.Windows.Forms.Label();
            this.btnTraCuu = new System.Windows.Forms.Button();
            this.txtSoHoaDon = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvSanPham = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.txtLyDo = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblGiaTriTien = new System.Windows.Forms.Label();
            this.lblGiaTriDiem = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnLamLai = new System.Windows.Forms.Button();
            this.btnLuuPhieu = new System.Windows.Forms.Button();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaMua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDaTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSLTra = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTinhTrang = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.colTienHoan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SteelBlue;
            this.label1.Location = new System.Drawing.Point(14, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(176, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Khách trả hàng";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblThongTinHoaDon);
            this.groupBox1.Controls.Add(this.btnTraCuu);
            this.groupBox1.Controls.Add(this.txtSoHoaDon);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(20, 48);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(1292, 183);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            // 
            // lblThongTinHoaDon
            // 
            this.lblThongTinHoaDon.AutoSize = true;
            this.lblThongTinHoaDon.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongTinHoaDon.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblThongTinHoaDon.Location = new System.Drawing.Point(434, 108);
            this.lblThongTinHoaDon.Name = "lblThongTinHoaDon";
            this.lblThongTinHoaDon.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblThongTinHoaDon.Size = new System.Drawing.Size(124, 17);
            this.lblThongTinHoaDon.TabIndex = 18;
            this.lblThongTinHoaDon.Text = "Thông tin hóa đơn";
            this.lblThongTinHoaDon.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // btnTraCuu
            // 
            this.btnTraCuu.BackColor = System.Drawing.Color.SteelBlue;
            this.btnTraCuu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTraCuu.ForeColor = System.Drawing.Color.Transparent;
            this.btnTraCuu.Location = new System.Drawing.Point(284, 98);
            this.btnTraCuu.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnTraCuu.Name = "btnTraCuu";
            this.btnTraCuu.Size = new System.Drawing.Size(128, 46);
            this.btnTraCuu.TabIndex = 17;
            this.btnTraCuu.Text = "Tra Cứu";
            this.btnTraCuu.UseVisualStyleBackColor = false;
            // 
            // txtSoHoaDon
            // 
            this.txtSoHoaDon.Location = new System.Drawing.Point(12, 105);
            this.txtSoHoaDon.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.txtSoHoaDon.Multiline = true;
            this.txtSoHoaDon.Name = "txtSoHoaDon";
            this.txtSoHoaDon.Size = new System.Drawing.Size(249, 37);
            this.txtSoHoaDon.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label3.Size = new System.Drawing.Size(104, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Số hóa đơn gốc";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.SteelBlue;
            this.label2.Location = new System.Drawing.Point(7, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Hóa đơn gốc";
            // 
            // dgvSanPham
            // 
            this.dgvSanPham.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSanPham.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSanPham,
            this.colDaMua,
            this.colDaTra,
            this.colSLTra,
            this.colTinhTrang,
            this.colTienHoan});
            this.dgvSanPham.Location = new System.Drawing.Point(20, 239);
            this.dgvSanPham.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvSanPham.Name = "dgvSanPham";
            this.dgvSanPham.RowHeadersWidth = 51;
            this.dgvSanPham.RowTemplate.Height = 24;
            this.dgvSanPham.Size = new System.Drawing.Size(1292, 167);
            this.dgvSanPham.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label4.Location = new System.Drawing.Point(20, 420);
            this.label4.Name = "label4";
            this.label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label4.Size = new System.Drawing.Size(63, 17);
            this.label4.TabIndex = 19;
            this.label4.Text = "Lý do trả";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // txtLyDo
            // 
            this.txtLyDo.Location = new System.Drawing.Point(12, 443);
            this.txtLyDo.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.txtLyDo.Multiline = true;
            this.txtLyDo.Name = "txtLyDo";
            this.txtLyDo.Size = new System.Drawing.Size(490, 126);
            this.txtLyDo.TabIndex = 19;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblGiaTriTien);
            this.groupBox2.Controls.Add(this.lblGiaTriDiem);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(527, 420);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox2.Size = new System.Drawing.Size(767, 218);
            this.groupBox2.TabIndex = 20;
            this.groupBox2.TabStop = false;
            // 
            // lblGiaTriTien
            // 
            this.lblGiaTriTien.AutoSize = true;
            this.lblGiaTriTien.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriTien.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblGiaTriTien.Location = new System.Drawing.Point(630, 130);
            this.lblGiaTriTien.Name = "lblGiaTriTien";
            this.lblGiaTriTien.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblGiaTriTien.Size = new System.Drawing.Size(59, 38);
            this.lblGiaTriTien.TabIndex = 22;
            this.lblGiaTriTien.Text = "0 đ";
            this.lblGiaTriTien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGiaTriDiem
            // 
            this.lblGiaTriDiem.AutoSize = true;
            this.lblGiaTriDiem.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGiaTriDiem.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblGiaTriDiem.Location = new System.Drawing.Point(633, 36);
            this.lblGiaTriDiem.Name = "lblGiaTriDiem";
            this.lblGiaTriDiem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblGiaTriDiem.Size = new System.Drawing.Size(55, 20);
            this.lblGiaTriDiem.TabIndex = 21;
            this.lblGiaTriDiem.Text = "0 điểm";
            this.lblGiaTriDiem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.SteelBlue;
            this.label6.Location = new System.Drawing.Point(7, 141);
            this.label6.Name = "label6";
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label6.Size = new System.Drawing.Size(142, 25);
            this.label6.TabIndex = 20;
            this.label6.Text = "Tổng tiền hoàn";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(23, 36);
            this.label5.Name = "label5";
            this.label5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label5.Size = new System.Drawing.Size(98, 20);
            this.label5.TabIndex = 19;
            this.label5.Text = "Điểm thu hồi";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // btnLamLai
            // 
            this.btnLamLai.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLamLai.ForeColor = System.Drawing.Color.SteelBlue;
            this.btnLamLai.Location = new System.Drawing.Point(1000, 665);
            this.btnLamLai.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnLamLai.Name = "btnLamLai";
            this.btnLamLai.Size = new System.Drawing.Size(145, 52);
            this.btnLamLai.TabIndex = 23;
            this.btnLamLai.Text = "Làm lại";
            this.btnLamLai.UseVisualStyleBackColor = true;
            // 
            // btnLuuPhieu
            // 
            this.btnLuuPhieu.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLuuPhieu.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLuuPhieu.ForeColor = System.Drawing.Color.Transparent;
            this.btnLuuPhieu.Location = new System.Drawing.Point(1151, 665);
            this.btnLuuPhieu.Margin = new System.Windows.Forms.Padding(3, 6, 3, 6);
            this.btnLuuPhieu.Name = "btnLuuPhieu";
            this.btnLuuPhieu.Size = new System.Drawing.Size(143, 52);
            this.btnLuuPhieu.TabIndex = 24;
            this.btnLuuPhieu.Text = "Lưu phiếu trả";
            this.btnLuuPhieu.UseVisualStyleBackColor = false;
            // 
            // colSanPham
            // 
            this.colSanPham.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.colSanPham.HeaderText = "Sản phẩm";
            this.colSanPham.MinimumWidth = 380;
            this.colSanPham.Name = "colSanPham";
            // 
            // colDaMua
            // 
            this.colDaMua.HeaderText = "Đã mua";
            this.colDaMua.MinimumWidth = 6;
            this.colDaMua.Name = "colDaMua";
            this.colDaMua.Width = 125;
            // 
            // colDaTra
            // 
            this.colDaTra.HeaderText = "Đã trả";
            this.colDaTra.MinimumWidth = 6;
            this.colDaTra.Name = "colDaTra";
            this.colDaTra.Width = 125;
            // 
            // colSLTra
            // 
            this.colSLTra.HeaderText = "SL trả lần này";
            this.colSLTra.MinimumWidth = 6;
            this.colSLTra.Name = "colSLTra";
            this.colSLTra.Width = 125;
            // 
            // colTinhTrang
            // 
            this.colTinhTrang.HeaderText = "Tình trạng hàng";
            this.colTinhTrang.MinimumWidth = 6;
            this.colTinhTrang.Name = "colTinhTrang";
            this.colTinhTrang.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colTinhTrang.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colTinhTrang.Width = 125;
            // 
            // colTienHoan
            // 
            this.colTienHoan.HeaderText = "Tiền hoàn";
            this.colTienHoan.MinimumWidth = 6;
            this.colTienHoan.Name = "colTienHoan";
            this.colTienHoan.Width = 125;
            // 
            // frmTraHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1352, 1011);
            this.Controls.Add(this.btnLuuPhieu);
            this.Controls.Add(this.btnLamLai);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.txtLyDo);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgvSanPham);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmTraHang";
            this.Text = "Khách trả hàng";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSanPham)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSoHoaDon;
        private System.Windows.Forms.Label lblThongTinHoaDon;
        private System.Windows.Forms.Button btnTraCuu;
        private System.Windows.Forms.DataGridView dgvSanPham;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLyDo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblGiaTriDiem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblGiaTriTien;
        private System.Windows.Forms.Button btnLamLai;
        private System.Windows.Forms.Button btnLuuPhieu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaMua;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDaTra;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSLTra;
        private System.Windows.Forms.DataGridViewComboBoxColumn colTinhTrang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTienHoan;
    }
}