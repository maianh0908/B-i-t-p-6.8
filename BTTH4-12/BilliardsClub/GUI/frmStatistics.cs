using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;

namespace GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _tkBus = new ThongKeBUS();
        private DataTable _dtCanhBaoKho;

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void frmStatistics_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-7);
            dtpDenNgay.Value = DateTime.Today;
            NapDuLieuBaoCao();
        }

        private void btnThongKe_Click(object sender, EventArgs e)
        {
            NapDuLieuBaoCao();
        }

        private void NapDuLieuBaoCao()
        {
            try
            {
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date;

                DataTable dtKpi = _tkBus.LayTongQuanKPI(tuNgay, denNgay);
                if (dtKpi.Rows.Count > 0)
                {
                    DataRow r = dtKpi.Rows[0];
                    lblKpiDoanhThu.Text = $"TỔNG DOANH THU\n{Convert.ToDecimal(r["TongDoanhThu"]):N0} VNĐ";
                    lblKpiTienGio.Text = $"TIỀN GIỜ CHƠI\n{Convert.ToDecimal(r["TongTienGio"]):N0} VNĐ";
                    lblKpiTienDichVu.Text = $"TIỀN DỊCH VỤ\n{Convert.ToDecimal(r["TongTienDichVu"]):N0} VNĐ";
                    lblKpiLuotKhach.Text = $"SỐ LƯỢT KHÁCH\n{Convert.ToInt32(r["SoLuotKhach"])} hóa đơn";
                }

                DataTable dtDoanhThu = _tkBus.LayDoanhThuTheoNgay(tuNgay, denNgay);
                dgvDoanhThuNgay.DataSource = dtDoanhThu;
                VeBieuDoDoanhThu(dtDoanhThu);

                dgvHieuSuatBan.DataSource = _tkBus.LayHieuSuatBan(tuNgay, denNgay);
                dgvKhungGio.DataSource = _tkBus.LayThongKeKhungGio(tuNgay, denNgay);
                dgvTopDichVu.DataSource = _tkBus.LayTop5DichVuBanChay(tuNgay, denNgay);

                _dtCanhBaoKho = _tkBus.LayCanhBaoTonKho();
                dgvCanhBaoKho.DataSource = _dtCanhBaoKho;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thống kê", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void VeBieuDoDoanhThu(DataTable dt)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.Titles.Clear();
            chartDoanhThu.Titles.Add("Cơ cấu Doanh thu Tiền giờ vs. Dịch vụ theo ngày");

            Series sGio = new Series("Tiền giờ chơi")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(40, 167, 69)
            };

            Series sDichVu = new Series("Tiền dịch vụ")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(23, 162, 184)
            };

            foreach (DataRow row in dt.Rows)
            {
                string ngay = Convert.ToDateTime(row["Ngay"]).ToString("dd/MM");
                sGio.Points.AddXY(ngay, Convert.ToDecimal(row["TienGioChoi"]));
                sDichVu.Points.AddXY(ngay, Convert.ToDecimal(row["TienDichVu"]));
            }

            chartDoanhThu.Series.Add(sGio);
            chartDoanhThu.Series.Add(sDichVu);
        }

        private void dgvCanhBaoKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvCanhBaoKho.Rows[e.RowIndex].Cells["TonKho"].Value != null)
            {
                int tonKho = Convert.ToInt32(dgvCanhBaoKho.Rows[e.RowIndex].Cells["TonKho"].Value);
                if (tonKho <= 10)
                {
                    dgvCanhBaoKho.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                    dgvCanhBaoKho.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
        }

        private void btnXuatCsv_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "CSV files (*.csv)|*.csv";
                    sfd.FileName = $"CanhBaoNhapHang_{DateTime.Now:yyyyMMdd}.csv";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        _tkBus.XuatCsvCanhBaoNhapHang(_dtCanhBaoKho, sfd.FileName);
                        MessageBox.Show("Xuất báo cáo nhập hàng CSV thành công!",
                            "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}