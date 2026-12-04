using System;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class ThongKeDAL
    {
        public DataTable LayTongQuanKPI(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT
                                ISNULL(SUM(TienGioChoi + TienDichVu - GiamGia), 0) AS TongDoanhThu,
                                ISNULL(SUM(TienGioChoi), 0) AS TongTienGio,
                                ISNULL(SUM(TienDichVu), 0) AS TongTienDichVu,
                                COUNT(MaHD) AS SoLuotKhach
                             FROM HoaDon
                             WHERE TrangThai = 1
                               AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT
                                CAST(GioKetThuc AS DATE) AS Ngay,
                                COUNT(MaHD) AS SoHoaDon,
                                SUM(TienGioChoi) AS TienGioChoi,
                                SUM(TienDichVu) AS TienDichVu,
                                SUM(GiamGia) AS GiamGia,
                                SUM(TienGioChoi + TienDichVu - GiamGia) AS TongDoanhThu
                             FROM HoaDon
                             WHERE TrangThai = 1
                               AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY CAST(GioKetThuc AS DATE)
                             ORDER BY Ngay ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable LayHieuSuatBan(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT
                                b.MaBan,
                                b.TenBan,
                                b.LoaiBan,
                                COUNT(h.MaHD) AS SoLuotChoi,
                                ISNULL(ROUND(SUM(DATEDIFF(MINUTE, h.GioBatDau, h.GioKetThuc)) / 60.0, 2), 0) AS TongSoGio,
                                ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS TongDoanhThu
                             FROM BanBida b
                             LEFT JOIN HoaDon h ON b.MaBan = h.MaBan
                                AND h.TrangThai = 1
                                AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                             ORDER BY TongDoanhThu DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable LayThongKeKhungGio(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT
                                KhungGio,
                                COUNT(MaHD) AS SoLuongHoaDon,
                                ISNULL(SUM(TienGioChoi + TienDichVu - GiamGia), 0) AS DoanhThuKhungGio
                             FROM (
                                SELECT
                                    MaHD, TienGioChoi, TienDichVu, GiamGia,
                                    CASE
                                        WHEN DATEPART(HOUR, GioBatDau) >= 8 AND DATEPART(HOUR, GioBatDau) < 12 THEN N'Sáng (08h - 12h)'
                                        WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'Chiều (12h - 18h)'
                                        WHEN DATEPART(HOUR, GioBatDau) >= 18 AND DATEPART(HOUR, GioBatDau) <= 23 THEN N'Tối (18h - 24h)'
                                        ELSE N'Khung giờ khác (00h - 08h)'
                                    END AS KhungGio
                                FROM HoaDon
                                WHERE TrangThai = 1
                                  AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             ) T
                             GROUP BY KhungGio
                             ORDER BY SoLuongHoaDon DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable LayTop5DichVuBanChay(DateTime tuNgay, DateTime denNgay)
        {
            string query = @"SELECT TOP 5
                                m.MaDV,
                                m.TenDV,
                                m.LoaiDV,
                                SUM(ct.SoLuong) AS TongSoLuongBan,
                                SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                             FROM ChiTietHoaDon ct
                             INNER JOIN HoaDon h ON ct.MaHD = h.MaHD
                             INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                             WHERE h.TrangThai = 1
                               AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                             GROUP BY m.MaDV, m.TenDV, m.LoaiDV
                             ORDER BY TongSoLuongBan DESC, TongDoanhThu DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                adapter.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public DataTable LayCanhBaoTonKho()
        {
            string query = @"SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho
                             FROM MenuDichVu
                             WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= 10
                             ORDER BY TonKho ASC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }
    }
}