namespace GUI
{
	partial class frmMain
	{
		private System.ComponentModel.IContainer components = null;

		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
				components.Dispose();
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.pnlTop = new System.Windows.Forms.Panel();
			this.lblTitle = new System.Windows.Forms.Label();
			this.btnQuanLyMenu = new System.Windows.Forms.Button();
			this.btnBaoCao = new System.Windows.Forms.Button();
			this.pnlLeft = new System.Windows.Forms.Panel();
			this.lblLegend = new System.Windows.Forms.Label();
			this.flpBanBida = new System.Windows.Forms.FlowLayoutPanel();
			this.pnlRight = new System.Windows.Forms.Panel();
			this.grpThongTinBan = new System.Windows.Forms.GroupBox();
			this.lblBanDangChon = new System.Windows.Forms.Label();
			this.lblTrangThaiBan = new System.Windows.Forms.Label();
			this.lblGioBatDau = new System.Windows.Forms.Label();
			this.lblThoiGianChoi = new System.Windows.Forms.Label();
			this.btnMoBan = new System.Windows.Forms.Button();
			this.cboBanTrong = new System.Windows.Forms.ComboBox();
			this.btnChuyenBan = new System.Windows.Forms.Button();
			this.grpGoiDichVu = new System.Windows.Forms.GroupBox();
			this.cboDichVu = new System.Windows.Forms.ComboBox();
			this.numSoLuong = new System.Windows.Forms.NumericUpDown();
			this.btnThemMon = new System.Windows.Forms.Button();
			this.btnGiamMon = new System.Windows.Forms.Button();
			this.btnXoaMon = new System.Windows.Forms.Button();
			this.dgvChiTietHD = new System.Windows.Forms.DataGridView();
			this.colTenDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colLoaiDV = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colSoLuong = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colDonGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.colThanhTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
			this.pnlBottomRight = new System.Windows.Forms.Panel();
			this.lblTamTinhDichVu = new System.Windows.Forms.Label();
			this.btnThanhToan = new System.Windows.Forms.Button();
			this.timerRealtime = new System.Windows.Forms.Timer(this.components);

			this.pnlTop.SuspendLayout();
			this.pnlLeft.SuspendLayout();
			this.pnlRight.SuspendLayout();
			this.grpThongTinBan.SuspendLayout();
			this.grpGoiDichVu.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHD)).BeginInit();
			this.pnlBottomRight.SuspendLayout();
			this.SuspendLayout();

			// pnlTop
			this.pnlTop.BackColor = System.Drawing.Color.FromArgb(24, 34, 56);
			this.pnlTop.Controls.Add(this.btnBaoCao);
			this.pnlTop.Controls.Add(this.btnQuanLyMenu);
			this.pnlTop.Controls.Add(this.lblTitle);
			this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlTop.Height = 56;

			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(16, 14);
			this.lblTitle.Text = "HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ";

			this.btnQuanLyMenu.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
			this.btnQuanLyMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnQuanLyMenu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnQuanLyMenu.ForeColor = System.Drawing.Color.White;
			this.btnQuanLyMenu.Location = new System.Drawing.Point(820, 11);
			this.btnQuanLyMenu.Size = new System.Drawing.Size(145, 34);
			this.btnQuanLyMenu.Text = "Quản lý Menu & Kho";
			this.btnQuanLyMenu.Click += new System.EventHandler(this.btnQuanLyMenu_Click);

			this.btnBaoCao.BackColor = System.Drawing.Color.FromArgb(255, 193, 7);
			this.btnBaoCao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnBaoCao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.btnBaoCao.ForeColor = System.Drawing.Color.Black;
			this.btnBaoCao.Location = new System.Drawing.Point(975, 11);
			this.btnBaoCao.Size = new System.Drawing.Size(165, 34);
			this.btnBaoCao.Text = "Báo cáo & Thống kê";
			this.btnBaoCao.Click += new System.EventHandler(this.btnBaoCao_Click);

			// pnlLeft
			this.pnlLeft.Controls.Add(this.flpBanBida);
			this.pnlLeft.Controls.Add(this.lblLegend);
			this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlLeft.Padding = new System.Windows.Forms.Padding(12);
			this.pnlLeft.Width = 620;

			this.lblLegend.Dock = System.Windows.Forms.DockStyle.Top;
			this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.lblLegend.Height = 30;
			this.lblLegend.Text = "SƠ ĐỒ BÀN:   [Xanh lá: Trống]   |   [Cam đỏ: Đang chơi]   |   [Xám: Bảo trì]";

			this.flpBanBida.AutoScroll = true;
			this.flpBanBida.BackColor = System.Drawing.Color.WhiteSmoke;
			this.flpBanBida.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.flpBanBida.Dock = System.Windows.Forms.DockStyle.Fill;
			this.flpBanBida.Padding = new System.Windows.Forms.Padding(10);

			// pnlRight
			this.pnlRight.Controls.Add(this.grpGoiDichVu);
			this.pnlRight.Controls.Add(this.pnlBottomRight);
			this.pnlRight.Controls.Add(this.grpThongTinBan);
			this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlRight.Padding = new System.Windows.Forms.Padding(8, 12, 12, 12);

			// grpThongTinBan
			this.grpThongTinBan.Controls.Add(this.btnChuyenBan);
			this.grpThongTinBan.Controls.Add(this.cboBanTrong);
			this.grpThongTinBan.Controls.Add(this.btnMoBan);
			this.grpThongTinBan.Controls.Add(this.lblThoiGianChoi);
			this.grpThongTinBan.Controls.Add(this.lblGioBatDau);
			this.grpThongTinBan.Controls.Add(this.lblTrangThaiBan);
			this.grpThongTinBan.Controls.Add(this.lblBanDangChon);
			this.grpThongTinBan.Dock = System.Windows.Forms.DockStyle.Top;
			this.grpThongTinBan.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.grpThongTinBan.Height = 165;
			this.grpThongTinBan.Text = "THÔNG TIN BÀN & ĐIỀU PHỐI";

			this.lblBanDangChon.AutoSize = true;
			this.lblBanDangChon.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.lblBanDangChon.ForeColor = System.Drawing.Color.Navy;
			this.lblBanDangChon.Location = new System.Drawing.Point(14, 28);
			this.lblBanDangChon.Text = "Bàn đang chọn: Chưa chọn bàn";

			this.lblTrangThaiBan.AutoSize = true;
			this.lblTrangThaiBan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblTrangThaiBan.Location = new System.Drawing.Point(14, 56);
			this.lblTrangThaiBan.Text = "Trạng thái: --- | Giá giờ: 0 đ/giờ";

			this.lblGioBatDau.AutoSize = true;
			this.lblGioBatDau.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.lblGioBatDau.Location = new System.Drawing.Point(14, 80);
			this.lblGioBatDau.Text = "Giờ bắt đầu: ---";

			this.lblThoiGianChoi.AutoSize = true;
			this.lblThoiGianChoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.lblThoiGianChoi.ForeColor = System.Drawing.Color.Crimson;
			this.lblThoiGianChoi.Location = new System.Drawing.Point(250, 80);
			this.lblThoiGianChoi.Text = "Thời gian chơi: 00:00:00";

			this.btnMoBan.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
			this.btnMoBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnMoBan.ForeColor = System.Drawing.Color.White;
			this.btnMoBan.Location = new System.Drawing.Point(14, 114);
			this.btnMoBan.Size = new System.Drawing.Size(120, 34);
			this.btnMoBan.Text = "Mở bàn";
			this.btnMoBan.Click += new System.EventHandler(this.btnMoBan_Click);

			this.cboBanTrong.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboBanTrong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.cboBanTrong.Location = new System.Drawing.Point(155, 117);
			this.cboBanTrong.Size = new System.Drawing.Size(195, 29);

			this.btnChuyenBan.BackColor = System.Drawing.Color.FromArgb(23, 162, 184);
			this.btnChuyenBan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnChuyenBan.ForeColor = System.Drawing.Color.White;
			this.btnChuyenBan.Location = new System.Drawing.Point(360, 114);
			this.btnChuyenBan.Size = new System.Drawing.Size(125, 34);
			this.btnChuyenBan.Text = "Chuyển bàn";
			this.btnChuyenBan.Click += new System.EventHandler(this.btnChuyenBan_Click);

			// grpGoiDichVu
			this.grpGoiDichVu.Controls.Add(this.dgvChiTietHD);
			this.grpGoiDichVu.Controls.Add(this.btnXoaMon);
			this.grpGoiDichVu.Controls.Add(this.btnGiamMon);
			this.grpGoiDichVu.Controls.Add(this.btnThemMon);
			this.grpGoiDichVu.Controls.Add(this.numSoLuong);
			this.grpGoiDichVu.Controls.Add(this.cboDichVu);
			this.grpGoiDichVu.Dock = System.Windows.Forms.DockStyle.Fill;
			this.grpGoiDichVu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
			this.grpGoiDichVu.Text = "GỌI ĐỒ UỐNG / THUÊ PHỤ KIỆN (DISCONNECTED MODEL)";

			this.cboDichVu.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboDichVu.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.cboDichVu.Location = new System.Drawing.Point(12, 28);
			this.cboDichVu.Size = new System.Drawing.Size(225, 29);

			this.numSoLuong.Font = new System.Drawing.Font("Segoe UI", 9.5F);
			this.numSoLuong.Location = new System.Drawing.Point(244, 29);
			this.numSoLuong.Maximum = 100;
			this.numSoLuong.Minimum = 1;
			this.numSoLuong.Size = new System.Drawing.Size(55, 29);
			this.numSoLuong.Value = 1;

			this.btnThemMon.BackColor = System.Drawing.Color.FromArgb(0, 123, 255);
			this.btnThemMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnThemMon.ForeColor = System.Drawing.Color.White;
			this.btnThemMon.Location = new System.Drawing.Point(306, 27);
			this.btnThemMon.Size = new System.Drawing.Size(92, 31);
			this.btnThemMon.Text = "Thêm món";
			this.btnThemMon.Click += new System.EventHandler(this.btnThemMon_Click);

			this.btnGiamMon.BackColor = System.Drawing.Color.DarkOrange;
			this.btnGiamMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnGiamMon.ForeColor = System.Drawing.Color.White;
			this.btnGiamMon.Location = new System.Drawing.Point(404, 27);
			this.btnGiamMon.Size = new System.Drawing.Size(50, 31);
			this.btnGiamMon.Text = "-1";
			this.btnGiamMon.Click += new System.EventHandler(this.btnGiamMon_Click);

			this.btnXoaMon.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
			this.btnXoaMon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnXoaMon.ForeColor = System.Drawing.Color.White;
			this.btnXoaMon.Location = new System.Drawing.Point(460, 27);
			this.btnXoaMon.Size = new System.Drawing.Size(55, 31);
			this.btnXoaMon.Text = "Xóa";
			this.btnXoaMon.Click += new System.EventHandler(this.btnXoaMon_Click);

			this.dgvChiTietHD.AllowUserToAddRows = false;
			this.dgvChiTietHD.AllowUserToDeleteRows = false;
			this.dgvChiTietHD.AutoGenerateColumns = false;
			this.dgvChiTietHD.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
			this.dgvChiTietHD.BackgroundColor = System.Drawing.Color.White;
			this.dgvChiTietHD.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
				this.colTenDV, this.colLoaiDV, this.colSoLuong, this.colDonGia, this.colThanhTien
			});
			this.dgvChiTietHD.Location = new System.Drawing.Point(12, 68);
			this.dgvChiTietHD.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
				| System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
			this.dgvChiTietHD.ReadOnly = true;
			this.dgvChiTietHD.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
			this.dgvChiTietHD.Size = new System.Drawing.Size(503, 300);

			this.colTenDV.DataPropertyName = "TenDV";
			this.colTenDV.HeaderText = "Tên dịch vụ";
			this.colTenDV.FillWeight = 140;

			this.colLoaiDV.DataPropertyName = "LoaiDV";
			this.colLoaiDV.HeaderText = "Loại";
			this.colLoaiDV.FillWeight = 80;

			this.colSoLuong.DataPropertyName = "SoLuong";
			this.colSoLuong.HeaderText = "SL";
			this.colSoLuong.FillWeight = 45;

			this.colDonGia.DataPropertyName = "DonGia";
			this.colDonGia.DefaultCellStyle.Format = "N0";
			this.colDonGia.HeaderText = "Đơn giá";
			this.colDonGia.FillWeight = 80;

			this.colThanhTien.DataPropertyName = "ThanhTien";
			this.colThanhTien.DefaultCellStyle.Format = "N0";
			this.colThanhTien.HeaderText = "Thành tiền";
			this.colThanhTien.FillWeight = 95;

			// pnlBottomRight
			this.pnlBottomRight.Controls.Add(this.btnThanhToan);
			this.pnlBottomRight.Controls.Add(this.lblTamTinhDichVu);
			this.pnlBottomRight.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.pnlBottomRight.Height = 62;

			this.lblTamTinhDichVu.AutoSize = true;
			this.lblTamTinhDichVu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
			this.lblTamTinhDichVu.ForeColor = System.Drawing.Color.DarkGreen;
			this.lblTamTinhDichVu.Location = new System.Drawing.Point(12, 19);
			this.lblTamTinhDichVu.Text = "Tạm tính dịch vụ: 0 VNĐ";

			this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
			this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
			this.btnThanhToan.ForeColor = System.Drawing.Color.White;
			this.btnThanhToan.Location = new System.Drawing.Point(345, 11);
			this.btnThanhToan.Size = new System.Drawing.Size(170, 40);
			this.btnThanhToan.Text = "THANH TOÁN";
			this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);

			// timerRealtime
			this.timerRealtime.Enabled = true;
			this.timerRealtime.Interval = 1000;
			this.timerRealtime.Tick += new System.EventHandler(this.timerRealtime_Tick);

			// frmMain
			this.ClientSize = new System.Drawing.Size(1160, 680);
			this.Controls.Add(this.pnlRight);
			this.Controls.Add(this.pnlLeft);
			this.Controls.Add(this.pnlTop);
			this.Name = "frmMain";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quản lý Câu lạc bộ Bida - Billiards Club Management";
			this.Load += new System.EventHandler(this.frmMain_Load);

			this.pnlTop.ResumeLayout(false);
			this.pnlTop.PerformLayout();
			this.pnlLeft.ResumeLayout(false);
			this.pnlRight.ResumeLayout(false);
			this.grpThongTinBan.ResumeLayout(false);
			this.grpThongTinBan.PerformLayout();
			this.grpGoiDichVu.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.numSoLuong)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.dgvChiTietHD)).EndInit();
			this.pnlBottomRight.ResumeLayout(false);
			this.pnlBottomRight.PerformLayout();
			this.ResumeLayout(false);
		}

		private System.Windows.Forms.Panel pnlTop;
		private System.Windows.Forms.Label lblTitle;
		private System.Windows.Forms.Button btnQuanLyMenu;
		private System.Windows.Forms.Button btnBaoCao;
		private System.Windows.Forms.Panel pnlLeft;
		private System.Windows.Forms.Label lblLegend;
		private System.Windows.Forms.FlowLayoutPanel flpBanBida;
		private System.Windows.Forms.Panel pnlRight;
		private System.Windows.Forms.GroupBox grpThongTinBan;
		private System.Windows.Forms.Label lblBanDangChon;
		private System.Windows.Forms.Label lblTrangThaiBan;
		private System.Windows.Forms.Label lblGioBatDau;
		private System.Windows.Forms.Label lblThoiGianChoi;
		private System.Windows.Forms.Button btnMoBan;
		private System.Windows.Forms.ComboBox cboBanTrong;
		private System.Windows.Forms.Button btnChuyenBan;
		private System.Windows.Forms.GroupBox grpGoiDichVu;
		private System.Windows.Forms.ComboBox cboDichVu;
		private System.Windows.Forms.NumericUpDown numSoLuong;
		private System.Windows.Forms.Button btnThemMon;
		private System.Windows.Forms.Button btnGiamMon;
		private System.Windows.Forms.Button btnXoaMon;
		private System.Windows.Forms.DataGridView dgvChiTietHD;
		private System.Windows.Forms.DataGridViewTextBoxColumn colTenDV;
		private System.Windows.Forms.DataGridViewTextBoxColumn colLoaiDV;
		private System.Windows.Forms.DataGridViewTextBoxColumn colSoLuong;
		private System.Windows.Forms.DataGridViewTextBoxColumn colDonGia;
		private System.Windows.Forms.DataGridViewTextBoxColumn colThanhTien;
		private System.Windows.Forms.Panel pnlBottomRight;
		private System.Windows.Forms.Label lblTamTinhDichVu;
		private System.Windows.Forms.Button btnThanhToan;
		private System.Windows.Forms.Timer timerRealtime;
	}
}