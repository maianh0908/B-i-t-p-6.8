using System;
using System.Data;
using System.IO;
using System.Text;
using DAL;

namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public DataTable LayTongQuanKPI(DateTime tuNgay, DateTime denNgay)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.LayTongQuanKPI(tuNgay, denNgay);
        }

        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.LayDoanhThuTheoNgay(tuNgay, denNgay);
        }

        public DataTable LayHieuSuatBan(DateTime tuNgay, DateTime denNgay)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.LayHieuSuatBan(tuNgay, denNgay);
        }

        public DataTable LayThongKeKhungGio(DateTime tuNgay, DateTime denNgay)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.LayThongKeKhungGio(tuNgay, denNgay);
        }

        public DataTable LayTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay)
        {
            ValidateKhoangNgay(tuNgay, denNgay);
            return _dal.LayTop5DichVuBanChay(tuNgay, denNgay);
        }

        public DataTable LayCanhBaoTonKho()
        {
            return _dal.LayCanhBaoTonKho();
        }

        public void XuatCsvCanhBaoNhapHang(DataTable dtCanhBao, string filePath)
        {
            if (dtCanhBao == null || dtCanhBao.Rows.Count == 0)
                throw new Exception("Không có mặt hàng nào sắp hết để xuất báo cáo.");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("MaDV,TenDV,LoaiDV,DonGia,TonKhoHienTai,DeXuatNhapThem");

            foreach (DataRow row in dtCanhBao.Rows)
            {
                int tonKho = Convert.ToInt32(row["TonKho"]);
                int deXuatNhap = 30 - tonKho;
                string tenDv = row["TenDV"].ToString().Replace(",", " ");
                string loaiDv = row["LoaiDV"].ToString().Replace(",", " ");

                sb.AppendLine($"{row["MaDV"]},{tenDv},{loaiDv},{row["DonGia"]},{tonKho},{deXuatNhap}");
            }

            File.WriteAllText(filePath, sb.ToString(), new UTF8Encoding(true));
        }

        private void ValidateKhoangNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay.Date > denNgay.Date)
                throw new Exception("Từ ngày không được lớn hơn Đến ngày.");
        }
    }
}