using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> LayDanhSachMenu()
        {
            return _dal.LayDanhSachMenu();
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            ValidateDichVu(dv);
            return _dal.ThemDichVu(dv);
        }

        public bool SuaDichVu(MenuDichVuDTO dv)
        {
            if (dv.MaDV <= 0)
                throw new Exception("Vui lòng chọn dịch vụ cần sửa.");
            ValidateDichVu(dv);
            return _dal.SuaDichVu(dv);
        }

        public bool XoaDichVu(int maDV)
        {
            if (maDV <= 0)
                throw new Exception("Vui lòng chọn dịch vụ cần xóa.");
            return _dal.XoaDichVu(maDV);
        }

        private void ValidateDichVu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Tên dịch vụ không được để trống.");
            if (dv.DonGia < 0)
                throw new Exception("Đơn giá không được nhỏ hơn 0.");
            if (dv.TonKho < 0)
                throw new Exception("Số lượng tồn kho không hợp lệ.");
        }
    }
}