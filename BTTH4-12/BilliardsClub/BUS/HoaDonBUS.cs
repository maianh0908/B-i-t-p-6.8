using System;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public HoaDonDTO LayHoaDonChuaThanhToanTheoBan(int maBan)
        {
            return _dal.LayHoaDonChuaThanhToanTheoBan(maBan);
        }

        public bool MoBan(BanBidaDTO ban)
        {
            if (ban == null)
                throw new Exception("Vui lòng chọn bàn cần mở.");
            if (ban.TrangThai != "Trống")
                throw new Exception("Chỉ có thể mở bàn đang ở trạng thái Trống.");
            return _dal.MoBan(ban.MaBan);
        }

        public bool ChuyenBan(int maHD, BanBidaDTO banCu, BanBidaDTO banMoi)
        {
            if (banCu == null || banCu.TrangThai != "Đang chơi")
                throw new Exception("Bàn nguồn phải là bàn đang chơi.");
            if (banMoi == null || banMoi.TrangThai != "Trống")
                throw new Exception("Bàn đích phải là bàn đang trống.");
            if (banCu.MaBan == banMoi.MaBan)
                throw new Exception("Bàn đích phải khác bàn hiện tại.");

            return _dal.ChuyenBan(maHD, banCu.MaBan, banMoi.MaBan);
        }

        public DataTable LayChiTietHoaDonDisconnected(int maHD)
        {
            return _dal.LayChiTietHoaDonDisconnected(maHD);
        }

        public void ThemHoacCapNhatMonDisconnected(DataTable dtChiTiet, int maHD, MenuDichVuDTO dv, int soLuongThem)
        {
            if (soLuongThem <= 0)
                throw new Exception("Số lượng gọi phải lớn hơn 0.");

            DataRow existingRow = null;
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToInt32(row["MaDV"]) == dv.MaDV)
                {
                    existingRow = row;
                    break;
                }
            }

            int soLuongHienTai = existingRow != null ? Convert.ToInt32(existingRow["SoLuong"]) : 0;
            int tongSoLuongMoi = soLuongHienTai + soLuongThem;

            if ((dv.LoaiDV == "Đồ ăn" || dv.LoaiDV == "Đồ uống") && tongSoLuongMoi > dv.TonKho)
                throw new Exception($"Số lượng vượt quá tồn kho hiện tại ({dv.TonKho}) của '{dv.TenDV}'.");

            if (existingRow != null)
            {
                existingRow["SoLuong"] = tongSoLuongMoi;
                existingRow["ThanhTien"] = tongSoLuongMoi * Convert.ToDecimal(existingRow["DonGia"]);
            }
            else
            {
                DataRow newRow = dtChiTiet.NewRow();
                newRow["MaHD"] = maHD;
                newRow["MaDV"] = dv.MaDV;
                newRow["TenDV"] = dv.TenDV;
                newRow["LoaiDV"] = dv.LoaiDV;
                newRow["SoLuong"] = soLuongThem;
                newRow["DonGia"] = dv.DonGia;
                newRow["ThanhTien"] = soLuongThem * dv.DonGia;
                dtChiTiet.Rows.Add(newRow);
            }

            _dal.LuuChiTietHoaDonDisconnected(dtChiTiet);
        }

        public void GiamHoacXoaMonDisconnected(DataTable dtChiTiet, int maDV, bool xoaHan)
        {
            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted && Convert.ToInt32(row["MaDV"]) == maDV)
                {
                    int sl = Convert.ToInt32(row["SoLuong"]);
                    if (xoaHan || sl <= 1)
                    {
                        row.Delete();
                    }
                    else
                    {
                        int slMoi = sl - 1;
                        row["SoLuong"] = slMoi;
                        row["ThanhTien"] = slMoi * Convert.ToDecimal(row["DonGia"]);
                    }
                    break;
                }
            }

            _dal.LuuChiTietHoaDonDisconnected(dtChiTiet);
        }

        public decimal TinhSoGioLamTron15Phut(DateTime gioBatDau, DateTime gioKetThuc)
        {
            double tongPhut = (gioKetThuc - gioBatDau).TotalMinutes;
            if (tongPhut < 0) tongPhut = 0;

            int soBlock15Phut = (int)Math.Ceiling(tongPhut / 15.0);
            if (soBlock15Phut < 1) soBlock15Phut = 1;

            return soBlock15Phut * 0.25m;
        }

        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio)
        {
            decimal soGio = TinhSoGioLamTron15Phut(gioBatDau, gioKetThuc);
            return Math.Round(soGio * giaTheoGio, 0);
        }

        public decimal TinhTongTienDichVu(DataTable dtChiTiet)
        {
            decimal tong = 0;
            if (dtChiTiet == null) return 0;

            foreach (DataRow row in dtChiTiet.Rows)
            {
                if (row.RowState != DataRowState.Deleted)
                    tong += Convert.ToDecimal(row["ThanhTien"]);
            }
            return tong;
        }

        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            if (giamGia < 0)
                throw new Exception("Giảm giá không được nhỏ hơn 0.");
            if (giamGia > tienGioChoi + tienDichVu)
                throw new Exception("Giảm giá không được lớn hơn tổng tiền hóa đơn.");

            return _dal.ThanhToanHoaDon(maHD, maBan, gioKetThuc, tienGioChoi, tienDichVu, giamGia);
        }
    }
}