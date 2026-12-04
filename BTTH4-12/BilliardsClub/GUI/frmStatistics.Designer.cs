using System;
using System.Windows.Forms.DataVisualization.Charting;

namespace GUI
{
    partial class frmStatistics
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
            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.btnThongKe = new System.Windows.Forms.Button();
            this.pnlKPI = new System.Windows.Forms.Panel();
            this.lblKpiDoanhThu = new System.Windows.Forms.Label();
            this.lblKpiTienGio = new System.Windows.Forms.Label();
            this.lblKpiTienDichVu = new System.Windows.Forms.Label();
            this.lblKpiLuotKhach = new System.Windows.Forms.Label();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDoanhThu = new System.Windows.Forms.TabPage();
            this.dgvDoanhThuNgay = new System.Windows.Forms.DataGridView();
            this.chartDoanhThu = new Chart();
            this.tabHieuSuat = new System.Windows.Forms.TabPage();
            this.dgvHieuSuatBan = new System.Windows.Forms.DataGridView();
            this.dgvKhungGio = new System.Windows.Forms.DataGridView();
            this.tabDichVuKho = new System.Windows.Forms.TabPage();
            this.dgvTopDichVu = new System.Windows.Forms.DataGridView();
            this.dgvCanhBaoKho = new System.Windows.Forms.DataGridView();
            this.btnXuatCsv = new System.Windows.Forms.Button();

            this.pnlFilter.SuspendLayout();
            this.pnlKPI.SuspendLayout();
            this.tabControl.SuspendLayout();
            this.tabDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNgay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).BeginInit();
            this.tabHieuSuat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhungGio)).BeginInit();
            this.tabDichVuKho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDichVu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoKho)).BeginInit();
            this.SuspendLayout();

            // pnlFilter
            this.pnlFilter.BackColor = System.Drawing.Color.FromArgb(24, 34, 56);
            this.pnlFilter.Controls.Add(this.btnThongKe);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilter.Height = 54;

            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTuNgay.ForeColor = System.Drawing.Color.White;
            this.lblTuNgay.Location = new System.Drawing.Point(16, 16);
            this.lblTuNgay.Text = "Từ ngày:";

            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(88, 13);
            this.dtpTuNgay.Size = new System.Drawing.Size(130, 27);

            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDenNgay.ForeColor = System.Drawing.Color.White;
            this.lblDenNgay.Location = new System.Drawing.Point(240, 16);
            this.lblDenNgay.Text = "Đến ngày:";

            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(320, 13);
            this.dtpDenNgay.Size = new System.Drawing.Size(130, 27);

            this.btnThongKe.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnThongKe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThongKe.ForeColor = System.Drawing.Color.White;
            this.btnThongKe.Location = new System.Drawing.Point(475, 11);
            this.btnThongKe.Size = new System.Drawing.Size(130, 32);
            this.btnThongKe.Text = "Xem thống kê";
            this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);

            // pnlKPI
            this.pnlKPI.Controls.Add(this.lblKpiLuotKhach);
            this.pnlKPI.Controls.Add(this.lblKpiTienDichVu);
            this.pnlKPI.Controls.Add(this.lblKpiTienGio);
            this.pnlKPI.Controls.Add(this.lblKpiDoanhThu);
            this.pnlKPI.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKPI.Height = 85;
            this.pnlKPI.Padding = new System.Windows.Forms.Padding(12);

            SetupKpiLabel(this.lblKpiDoanhThu, System.Drawing.Color.FromArgb(0, 123, 255), 16, "TỔNG DOANH THU\n0 VNĐ");
            SetupKpiLabel(this.lblKpiTienGio, System.Drawing.Color.FromArgb(40, 167, 69), 285, "TIỀN GIỜ CHƠI\n0 VNĐ");
            SetupKpiLabel(this.lblKpiTienDichVu, System.Drawing.Color.FromArgb(23, 162, 184), 554, "TIỀN DỊCH VỤ\n0 VNĐ");
            SetupKpiLabel(this.lblKpiLuotKhach, System.Drawing.Color.FromArgb(255, 140, 0), 823, "SỐ LƯỢT KHÁCH\n0 hóa đơn");

            // tabControl
            this.tabControl.Controls.Add(this.tabDoanhThu);
            this.tabControl.Controls.Add(this.tabHieuSuat);
            this.tabControl.Controls.Add(this.tabDichVuKho);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);

            // tabDoanhThu
            this.tabDoanhThu.Controls.Add(this.chartDoanhThu);
            this.tabDoanhThu.Controls.Add(this.dgvDoanhThuNgay);
            this.tabDoanhThu.Text = "1. Cơ cấu Doanh thu";

            this.dgvDoanhThuNgay.AllowUserToAddRows = false;
            this.dgvDoanhThuNgay.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoanhThuNgay.Location = new System.Drawing.Point(12, 12);
            this.dgvDoanhThuNgay.ReadOnly = true;
            this.dgvDoanhThuNgay.Size = new System.Drawing.Size(540, 440);

            ChartArea area = new ChartArea("MainArea");
            this.chartDoanhThu.ChartAreas.Add(area);
            this.chartDoanhThu.Legends.Add(new Legend("MainLegend"));
            this.chartDoanhThu.Location = new System.Drawing.Point(565, 12);
            this.chartDoanhThu.Size = new System.Drawing.Size(510, 440);

            // tabHieuSuat
            this.tabHieuSuat.Controls.Add(this.dgvKhungGio);
            this.tabHieuSuat.Controls.Add(this.dgvHieuSuatBan);
            this.tabHieuSuat.Text = "2. Hiệu suất Bàn & Khung giờ vàng";

            this.dgvHieuSuatBan.AllowUserToAddRows = false;
            this.dgvHieuSuatBan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHieuSuatBan.Location = new System.Drawing.Point(12, 12);
            this.dgvHieuSuatBan.ReadOnly = true;
            this.dgvHieuSuatBan.Size = new System.Drawing.Size(630, 440);

            this.dgvKhungGio.AllowUserToAddRows = false;
            this.dgvKhungGio.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhungGio.Location = new System.Drawing.Point(655, 12);
            this.dgvKhungGio.ReadOnly = true;
            this.dgvKhungGio.Size = new System.Drawing.Size(420, 440);

            // tabDichVuKho
            this.tabDichVuKho.Controls.Add(this.btnXuatCsv);
            this.tabDichVuKho.Controls.Add(this.dgvCanhBaoKho);
            this.tabDichVuKho.Controls.Add(this.dgvTopDichVu);
            this.tabDichVuKho.Text = "3. Top Dịch vụ & Cảnh báo Tồn kho";

            this.dgvTopDichVu.AllowUserToAddRows = false;
            this.dgvTopDichVu.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopDichVu.Location = new System.Drawing.Point(12, 12);
            this.dgvTopDichVu.ReadOnly = true;
            this.dgvTopDichVu.Size = new System.Drawing.Size(520, 440);

            this.dgvCanhBaoKho.AllowUserToAddRows = false;
            this.dgvCanhBaoKho.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCanhBaoKho.Location = new System.Drawing.Point(545, 52);
            this.dgvCanhBaoKho.ReadOnly = true;
            this.dgvCanhBaoKho.Size = new System.Drawing.Size(530, 400);
            this.dgvCanhBaoKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCanhBaoKho_CellFormatting);

            this.btnXuatCsv.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnXuatCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnXuatCsv.ForeColor = System.Drawing.Color.White;
            this.btnXuatCsv.Location = new System.Drawing.Point(845, 12);
            this.btnXuatCsv.Size = new System.Drawing.Size(230, 32);
            this.btnXuatCsv.Text = "Xuất báo cáo nhập hàng (CSV)";
            this.btnXuatCsv.Click += new System.EventHandler(this.btnXuatCsv_Click);

            // frmStatistics
            this.ClientSize = new System.Drawing.Size(1100, 640);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.pnlKPI);
            this.Controls.Add(this.pnlFilter);
            this.Name = "frmStatistics";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Báo cáo & Thống kê Kinh doanh Câu lạc bộ Bida";
            this.Load += new System.EventHandler(this.frmStatistics_Load);

            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.pnlKPI.ResumeLayout(false);
            this.tabControl.ResumeLayout(false);
            this.tabDoanhThu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoanhThuNgay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartDoanhThu)).EndInit();
            this.tabHieuSuat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHieuSuatBan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhungGio)).EndInit();
            this.tabDichVuKho.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopDichVu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoKho)).EndInit();
            this.ResumeLayout(false);
        }

        private void SetupKpiLabel(System.Windows.Forms.Label lbl, System.Drawing.Color bg, int x, string text)
        {
            lbl.BackColor = bg;
            lbl.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.White;
            lbl.Location = new System.Drawing.Point(x, 12);
            lbl.Size = new System.Drawing.Size(255, 62);
            lbl.Text = text;
            lbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        }

        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Button btnThongKe;
        private System.Windows.Forms.Panel pnlKPI;
        private System.Windows.Forms.Label lblKpiDoanhThu;
        private System.Windows.Forms.Label lblKpiTienGio;
        private System.Windows.Forms.Label lblKpiTienDichVu;
        private System.Windows.Forms.Label lblKpiLuotKhach;
        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDoanhThu;
        private System.Windows.Forms.DataGridView dgvDoanhThuNgay;
        private Chart chartDoanhThu;
        private System.Windows.Forms.TabPage tabHieuSuat;
        private System.Windows.Forms.DataGridView dgvHieuSuatBan;
        private System.Windows.Forms.DataGridView dgvKhungGio;
        private System.Windows.Forms.TabPage tabDichVuKho;
        private System.Windows.Forms.DataGridView dgvTopDichVu;
        private System.Windows.Forms.DataGridView dgvCanhBaoKho;
        private System.Windows.Forms.Button btnXuatCsv;
    }
}