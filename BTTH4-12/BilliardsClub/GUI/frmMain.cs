
using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GUI
{
    public partial class frmMain : Form
    {
        private readonly BanBidaBUS _banBus = new BanBidaBUS();
        private readonly MenuDichVuBUS _menuBus = new MenuDichVuBUS();
        private readonly HoaDonBUS _hdBus = new HoaDonBUS();

        private List<BanBidaDTO> _dsBan = new List<BanBidaDTO>();
        private Dictionary<int, HoaDonDTO> _hdDangMoTheoBan = new Dictionary<int, HoaDonDTO>();
        private Dictionary<int, Button> _buttonTheoBan = new Dictionary<int, Button>();

        private BanBidaDTO _banDangChon;
        private HoaDonDTO _hoaDonHienTai;
        private DataTable _dtChiTietHD;

        public frmMain()
        {
            InitializeComponent();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            TaiDanhSachMenu();
            TaiSoDoBan();
        }

        private void TaiDanhSachMenu()
        {
            var dsMenu = _menuBus.LayDanhSachMenu();
            cboDichVu.DataSource = dsMenu;
            cboDichVu.DisplayMember = "TenDV";
            cboDichVu.ValueMember = "MaDV";
        }

        private void TaiSoDoBan()
        {
            flpBanBida.Controls.Clear();
            _buttonTheoBan.Clear();
            _hdDangMoTheoBan.Clear();

            _dsBan = _banBus.LayDanhSachBan();

            foreach (var ban in _dsBan)
            {
                if (ban.TrangThai == "Đang chơi")
                {
                    var hd = _hdBus.LayHoaDonChuaThanhToanTheoBan(ban.MaBan);
                    if (hd != null)
                        _hdDangMoTheoBan[ban.MaBan] = hd;
                }

                Button btn = new Button
                {
                    Width = 175,
                    Height = 115,
                    Margin = new Padding(8),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Tag = ban,
                    Text = TaoNoiDungNutBan(ban)
                };
                btn.FlatAppearance.BorderSize = 1;

                if (ban.TrangThai == "Trống")
                {
                    btn.BackColor = ColorTranslator.FromHtml("#28A745");
                }
                else if (ban.TrangThai == "Đang chơi")
                {
                    btn.BackColor = ColorTranslator.FromHtml("#DC3545");
                }
                else
                {
                    btn.BackColor = ColorTranslator.FromHtml("#6C757D");
                    btn.Enabled = false;
                }

                btn.Click += BtnBan_Click;
                flpBanBida.Controls.Add(btn);
                _buttonTheoBan[ban.MaBan] = btn;
            }

            CapNhatComboBanTrong();

            if (_banDangChon != null)
            {
                var banCapNhat = _dsBan.FirstOrDefault(x => x.MaBan == _banDangChon.MaBan);
                if (banCapNhat != null && banCapNhat.TrangThai != "Bảo trì")
                    ChonBan(banCapNhat);
                else
                    ResetThongTinBan();
            }
            else
            {
                ResetThongTinBan();
            }
        }

        private string TaoNoiDungNutBan(BanBidaDTO ban)
        {
            if (ban.TrangThai == "Đang chơi" && _hdDangMoTheoBan.ContainsKey(ban.MaBan))
            {
                TimeSpan elapsed = DateTime.Now - _hdDangMoTheoBan[ban.MaBan].GioBatDau;
                if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;
                return $"{ban.TenBan}\n({ban.LoaiBan})\n{ban.GiaTheoGio:N0} đ/h\nĐang chơi: {elapsed:hh\\:mm\\:ss}";
            }
            return $"{ban.TenBan}\n({ban.LoaiBan})\n{ban.GiaTheoGio:N0} đ/h\n[{ban.TrangThai}]";
        }

        private void CapNhatComboBanTrong()
        {
            var dsTrong = _dsBan.Where(b => b.TrangThai == "Trống").ToList();
            cboBanTrong.DataSource = dsTrong;
            cboBanTrong.DisplayMember = "TenBan";
            cboBanTrong.ValueMember = "MaBan";
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn?.Tag is BanBidaDTO ban)
                ChonBan(ban);
        }

        private void ChonBan(BanBidaDTO ban)
        {
            _banDangChon = ban;
            lblBanDangChon.Text = $"Bàn đang chọn: {ban.TenBan} ({ban.LoaiBan})";
            lblTrangThaiBan.Text = $"Trạng thái: {ban.TrangThai} | Giá giờ: {ban.GiaTheoGio:N0} đ/giờ";

            if (ban.TrangThai == "Trống")
            {
                _hoaDonHienTai = null;
                _dtChiTietHD = null;
                dgvChiTietHD.DataSource = null;

                lblGioBatDau.Text = "Giờ bắt đầu: ---";
                lblThoiGianChoi.Text = "Thời gian chơi: 00:00:00";
                lblTamTinhDichVu.Text = "Tạm tính dịch vụ: 0 VNĐ";

                btnMoBan.Enabled = true;
                btnChuyenBan.Enabled = false;
                cboBanTrong.Enabled = false;
                SetTrangThaiGoiDichVu(false);
                btnThanhToan.Enabled = false;
            }
            else if (ban.TrangThai == "Đang chơi")
            {
                _hoaDonHienTai = _hdBus.LayHoaDonChuaThanhToanTheoBan(ban.MaBan);
                if (_hoaDonHienTai != null)
                {
                    _hdDangMoTheoBan[ban.MaBan] = _hoaDonHienTai;
                    lblGioBatDau.Text = $"Giờ bắt đầu: {_hoaDonHienTai.GioBatDau:HH:mm:ss dd/MM}";
                    CapNhatDongHoBanDangChon();

                    _dtChiTietHD = _hdBus.LayChiTietHoaDonDisconnected(_hoaDonHienTai.MaHD);
                    dgvChiTietHD.DataSource = _dtChiTietHD;
                    CapNhatTamTinhDichVu();
                }

                btnMoBan.Enabled = false;
                btnChuyenBan.Enabled = cboBanTrong.Items.Count > 0;
                cboBanTrong.Enabled = cboBanTrong.Items.Count > 0;
                SetTrangThaiGoiDichVu(true);
                btnThanhToan.Enabled = true;
            }
        }

        private void ResetThongTinBan()
        {
            _banDangChon = null;
            _hoaDonHienTai = null;
            _dtChiTietHD = null;
            dgvChiTietHD.DataSource = null;

            lblBanDangChon.Text = "Bàn đang chọn: Chưa chọn bàn";
            lblTrangThaiBan.Text = "Trạng thái: --- | Giá giờ: 0 đ/giờ";
            lblGioBatDau.Text = "Giờ bắt đầu: ---";
            lblThoiGianChoi.Text = "Thời gian chơi: 00:00:00";
            lblTamTinhDichVu.Text = "Tạm tính dịch vụ: 0 VNĐ";

            btnMoBan.Enabled = false;
            btnChuyenBan.Enabled = false;
            cboBanTrong.Enabled = false;
            SetTrangThaiGoiDichVu(false);
            btnThanhToan.Enabled = false;
        }

        private void SetTrangThaiGoiDichVu(bool enabled)
        {
            cboDichVu.Enabled = enabled;
            numSoLuong.Enabled = enabled;
            btnThemMon.Enabled = enabled;
            btnGiamMon.Enabled = enabled;
            btnXoaMon.Enabled = enabled;
        }

        private void CapNhatTamTinhDichVu()
        {
            decimal tongDV = _hdBus.TinhTongTienDichVu(_dtChiTietHD);
            lblTamTinhDichVu.Text = $"Tạm tính dịch vụ: {tongDV:N0} VNĐ";
        }

        private void CapNhatDongHoBanDangChon()
        {
            if (_banDangChon != null && _banDangChon.TrangThai == "Đang chơi" && _hoaDonHienTai != null)
            {
                TimeSpan elapsed = DateTime.Now - _hoaDonHienTai.GioBatDau;
                if (elapsed.TotalSeconds < 0) elapsed = TimeSpan.Zero;
                lblThoiGianChoi.Text = $"Thời gian chơi: {elapsed:hh\\:mm\\:ss}";
            }
        }

        private void timerRealtime_Tick(object sender, EventArgs e)
        {
            foreach (var ban in _dsBan)
            {
                if (ban.TrangThai == "Đang chơi" && _buttonTheoBan.ContainsKey(ban.MaBan))
                {
                    _buttonTheoBan[ban.MaBan].Text = TaoNoiDungNutBan(ban);
                }
            }
            CapNhatDongHoBanDangChon();
        }

        private void btnMoBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (_hdBus.MoBan(_banDangChon))
                {
                    TaiSoDoBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi mở bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (_hoaDonHienTai == null || !(cboBanTrong.SelectedItem is BanBidaDTO banMoi))
                    return;

                if (_hdBus.ChuyenBan(_hoaDonHienTai.MaHD, _banDangChon, banMoi))
                {
                    MessageBox.Show($"Đã chuyển từ {_banDangChon.TenBan} sang {banMoi.TenBan}.",
                        "Chuyển bàn thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _banDangChon = banMoi;
                    TaiSoDoBan();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi chuyển bàn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (_hoaDonHienTai == null || _dtChiTietHD == null)
                    return;

                if (!(cboDichVu.SelectedItem is MenuDichVuDTO dv))
                    return;

                int soLuong = (int)numSoLuong.Value;
                _hdBus.ThemHoacCapNhatMonDisconnected(_dtChiTietHD, _hoaDonHienTai.MaHD, dv, soLuong);
                CapNhatTamTinhDichVu();
                numSoLuong.Value = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Cảnh báo gọi món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGiamMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChiTietHD.CurrentRow == null || _dtChiTietHD == null)
                    return;

                DataRowView drv = dgvChiTietHD.CurrentRow.DataBoundItem as DataRowView;
                if (drv == null) return;

                int maDV = Convert.ToInt32(drv["MaDV"]);
                _hdBus.GiamHoacXoaMonDisconnected(_dtChiTietHD, maDV, false);
                CapNhatTamTinhDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cập nhật món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvChiTietHD.CurrentRow == null || _dtChiTietHD == null)
                    return;

                DataRowView drv = dgvChiTietHD.CurrentRow.DataBoundItem as DataRowView;
                if (drv == null) return;

                int maDV = Convert.ToInt32(drv["MaDV"]);
                _hdBus.GiamHoacXoaMonDisconnected(_dtChiTietHD, maDV, true);
                CapNhatTamTinhDichVu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_banDangChon == null || _hoaDonHienTai == null)
                return;

            decimal tienDichVu = _hdBus.TinhTongTienDichVu(_dtChiTietHD);
            using (frmThanhToan frm = new frmThanhToan(_banDangChon, _hoaDonHienTai, tienDichVu))
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    TaiDanhSachMenu();
                    TaiSoDoBan();
                }
            }
        }

        private void btnBaoCao_Click(object sender, EventArgs e)
        {
            using (frmStatistics frm = new frmStatistics())
            {
                frm.ShowDialog();
            }
        }

        private void btnQuanLyMenu_Click(object sender, EventArgs e)
        {
            using (frmQuanLyMenu frm = new frmQuanLyMenu())
            {
                frm.ShowDialog();
                TaiDanhSachMenu();
            }
        }


        private void frmMain_Load_1(object sender, EventArgs e)
        {

        }
    }
}