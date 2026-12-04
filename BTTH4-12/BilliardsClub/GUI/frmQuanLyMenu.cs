using System;
using System.Windows.Forms;
using BUS;
using DTO;

namespace GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _menuBus = new MenuDichVuBUS();
        private int _selectedMaDV = 0;

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void frmQuanLyMenu_Load(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            dgvMenu.DataSource = _menuBus.LayDanhSachMenu();
        }

        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.CurrentRow?.DataBoundItem is MenuDichVuDTO dv)
            {
                _selectedMaDV = dv.MaDV;
                txtTenDV.Text = dv.TenDV;
                cboLoaiDV.SelectedItem = dv.LoaiDV;
                numDonGia.Value = dv.DonGia;
                numTonKho.Value = dv.TonKho;
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = new MenuDichVuDTO
                {
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem.ToString(),
                    DonGia = numDonGia.Value,
                    TonKho = (int)numTonKho.Value
                };
                if (_menuBus.ThemDichVu(dv))
                {
                    TaiDuLieu();
                    MessageBox.Show("Thêm dịch vụ thành công.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = new MenuDichVuDTO
                {
                    MaDV = _selectedMaDV,
                    TenDV = txtTenDV.Text.Trim(),
                    LoaiDV = cboLoaiDV.SelectedItem.ToString(),
                    DonGia = numDonGia.Value,
                    TonKho = (int)numTonKho.Value
                };
                if (_menuBus.SuaDichVu(dv))
                {
                    TaiDuLieu();
                    MessageBox.Show("Cập nhật dịch vụ thành công.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (_menuBus.XoaDichVu(_selectedMaDV))
                {
                    TaiDuLieu();
                    MessageBox.Show("Xóa dịch vụ thành công.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa dịch vụ đã phát sinh trong hóa đơn.\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}