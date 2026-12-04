using System;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();
        private readonly BanBidaDTO _ban;
        private readonly HoaDonDTO _hoaDon;
        private readonly decimal _tienDichVu;
        private readonly DateTime _gioKetThuc;
        private decimal _tienGioChoi;

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, decimal tienDichVu)
        {
            InitializeComponent();
            _ban = ban;
            _hoaDon = hoaDon;
            _tienDichVu = tienDichVu;
            _gioKetThuc = DateTime.Now;
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            double tongPhut = Math.Max(0, (_gioKetThuc - _hoaDon.GioBatDau).TotalMinutes);
            decimal soGioQuyDoi = _hdBus.TinhSoGioLamTron15Phut(_hoaDon.GioBatDau, _gioKetThuc);
            _tienGioChoi = _hdBus.TinhTienGioChoi(_hoaDon.GioBatDau, _gioKetThuc, _ban.GiaTheoGio);

            lblTenBan.Text = $"Hóa đơn #{_hoaDon.MaHD} - {_ban.TenBan} ({_ban.LoaiBan})";
            lblThoiGian.Text = $"Vào: {_hoaDon.GioBatDau:HH:mm:ss}  |  Ra: {_gioKetThuc:HH:mm:ss}";
            lblChiTietGio.Text = $"Thực tế: {Math.Ceiling(tongPhut)} phút -> Quy đổi block 15p: {soGioQuyDoi:0.##} giờ";
            lblTienGio.Text = $"Tiền giờ chơi ({_ban.GiaTheoGio:N0} đ/h): {_tienGioChoi:N0} VNĐ";
            lblTienDichVu.Text = $"Tiền dịch vụ & đồ uống: {_tienDichVu:N0} VNĐ";

            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            decimal.TryParse(txtGiamGia.Text.Trim(), out decimal giamGia);
            decimal tong = _tienGioChoi + _tienDichVu - giamGia;
            lblTongThanhToan.Text = $"TỔNG CẦN TRẢ: {tong:N0} VNĐ";
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtGiamGia.Text.Trim(), out decimal giamGia))
                    throw new Exception("Số tiền giảm giá không hợp lệ.");

                bool ok = _hdBus.ThanhToanHoaDon(
                    _hoaDon.MaHD,
                    _ban.MaBan,
                    _gioKetThuc,
                    _tienGioChoi,
                    _tienDichVu,
                    giamGia);

                if (ok)
                {
                    MessageBox.Show("Thanh toán thành công! Đã cập nhật kho hàng và trả bàn trống.",
                        "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giao dịch thất bại và đã Rollback:\n" + ex.Message,
                    "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}