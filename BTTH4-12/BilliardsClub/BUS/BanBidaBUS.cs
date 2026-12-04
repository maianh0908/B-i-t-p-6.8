using System;
using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _dal = new BanBidaDAL();

        public List<BanBidaDTO> LayDanhSachBan()
        {
            return _dal.LayDanhSachBan();
        }

        public bool CapNhatTrangThaiBan(int maBan, string trangThai)
        {
            if (maBan <= 0)
                throw new Exception("Mã bàn không hợp lệ.");
            return _dal.CapNhatTrangThaiBan(maBan, trangThai);
        }
    }
}