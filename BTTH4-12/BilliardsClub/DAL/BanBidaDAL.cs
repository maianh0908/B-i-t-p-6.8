using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> LayDanhSachBan()
        {
            List<BanBidaDTO> ds = new List<BanBidaDTO>();
            string query = "SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai FROM BanBida ORDER BY MaBan";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ds.Add(new BanBidaDTO
                        {
                            MaBan = reader.GetInt32(0),
                            TenBan = reader.GetString(1),
                            LoaiBan = reader.GetString(2),
                            GiaTheoGio = reader.GetDecimal(3),
                            TrangThai = reader.GetString(4)
                        });
                    }
                }
            }
            return ds;
        }

        public bool CapNhatTrangThaiBan(int maBan, string trangThai)
        {
            string query = "UPDATE BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}