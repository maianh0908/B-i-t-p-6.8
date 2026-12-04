using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> LayDanhSachMenu()
        {
            List<MenuDichVuDTO> ds = new List<MenuDichVuDTO>();
            string query = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu ORDER BY LoaiDV, TenDV";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ds.Add(new MenuDichVuDTO
                        {
                            MaDV = reader.GetInt32(0),
                            TenDV = reader.GetString(1),
                            LoaiDV = reader.GetString(2),
                            DonGia = reader.GetDecimal(3),
                            TonKho = reader.GetInt32(4)
                        });
                    }
                }
            }
            return ds;
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            string query = "INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool SuaDichVu(MenuDichVuDTO dv)
        {
            string query = "UPDATE MenuDichVu SET TenDV = @TenDV, LoaiDV = @LoaiDV, DonGia = @DonGia, TonKho = @TonKho WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", dv.MaDV);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDichVu(int maDV)
        {
            string query = "DELETE FROM MenuDichVu WHERE MaDV = @MaDV";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}