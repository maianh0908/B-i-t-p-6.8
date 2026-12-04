using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO LayHoaDonChuaThanhToanTheoBan(int maBan)
        {
            string query = @"SELECT TOP 1 MaHD, MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai
                             FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = 0 ORDER BY MaHD DESC";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = reader.GetInt32(0),
                            MaBan = reader.GetInt32(1),
                            GioBatDau = reader.GetDateTime(2),
                            GioKetThuc = reader.IsDBNull(3) ? (DateTime?)null : reader.GetDateTime(3),
                            TienGioChoi = reader.GetDecimal(4),
                            TienDichVu = reader.GetDecimal(5),
                            GiamGia = reader.GetDecimal(6),
                            TrangThai = reader.GetBoolean(7)
                        };
                    }
                }
            }
            return null;
        }

        public bool MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string insertHD = "INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (@MaBan, GETDATE(), 0)";
                    using (SqlCommand cmd1 = new SqlCommand(insertHD, conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@MaBan", maBan);
                        cmd1.ExecuteNonQuery();
                    }

                    string updateBan = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan";
                    using (SqlCommand cmd2 = new SqlCommand(updateBan, conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@MaBan", maBan);
                        cmd2.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string sqlHD = "UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD AND TrangThai = 0";
                    using (SqlCommand cmd1 = new SqlCommand(sqlHD, conn, transaction))
                    {
                        cmd1.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                        cmd1.Parameters.AddWithValue("@MaHD", maHD);
                        cmd1.ExecuteNonQuery();
                    }

                    string sqlBanCu = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu";
                    using (SqlCommand cmd2 = new SqlCommand(sqlBanCu, conn, transaction))
                    {
                        cmd2.Parameters.AddWithValue("@MaBanCu", maBanCu);
                        cmd2.ExecuteNonQuery();
                    }

                    string sqlBanMoi = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi";
                    using (SqlCommand cmd3 = new SqlCommand(sqlBanMoi, conn, transaction))
                    {
                        cmd3.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                        cmd3.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public DataTable LayChiTietHoaDonDisconnected(int maHD)
        {
            string query = @"SELECT ct.MaHD, ct.MaDV, m.TenDV, m.LoaiDV, ct.SoLuong, ct.DonGia,
                                    (ct.SoLuong * ct.DonGia) AS ThanhTien
                             FROM ChiTietHoaDon ct
                             INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                             WHERE ct.MaHD = @MaHD";

            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
            {
                adapter.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public void LuuChiTietHoaDonDisconnected(DataTable dtChiTiet)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter())
            {
                adapter.InsertCommand = new SqlCommand(
                    "INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)", conn);
                adapter.InsertCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD");
                adapter.InsertCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV");
                adapter.InsertCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                adapter.InsertCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");

                adapter.UpdateCommand = new SqlCommand(
                    "UPDATE ChiTietHoaDon SET SoLuong = @SoLuong, DonGia = @DonGia WHERE MaHD = @MaHD AND MaDV = @MaDV", conn);
                adapter.UpdateCommand.Parameters.Add("@SoLuong", SqlDbType.Int, 0, "SoLuong");
                adapter.UpdateCommand.Parameters.Add("@DonGia", SqlDbType.Decimal, 0, "DonGia");
                adapter.UpdateCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                adapter.UpdateCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

                adapter.DeleteCommand = new SqlCommand(
                    "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV", conn);
                adapter.DeleteCommand.Parameters.Add("@MaHD", SqlDbType.Int, 0, "MaHD").SourceVersion = DataRowVersion.Original;
                adapter.DeleteCommand.Parameters.Add("@MaDV", SqlDbType.Int, 0, "MaDV").SourceVersion = DataRowVersion.Original;

                adapter.Update(dtChiTiet);
            }
        }

        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioKetThuc, decimal tienGioChoi, decimal tienDichVu, decimal giamGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string updateHD = @"UPDATE HoaDon
                                        SET GioKetThuc = @GioKetThuc,
                                            TienGioChoi = @TienGioChoi,
                                            TienDichVu = @TienDichVu,
                                            GiamGia = @GiamGia,
                                            TrangThai = 1
                                        WHERE MaHD = @MaHD AND TrangThai = 0";
                    using (SqlCommand cmdHD = new SqlCommand(updateHD, conn, transaction))
                    {
                        cmdHD.Parameters.AddWithValue("@GioKetThuc", gioKetThuc);
                        cmdHD.Parameters.AddWithValue("@TienGioChoi", tienGioChoi);
                        cmdHD.Parameters.AddWithValue("@TienDichVu", tienDichVu);
                        cmdHD.Parameters.AddWithValue("@GiamGia", giamGia);
                        cmdHD.Parameters.AddWithValue("@MaHD", maHD);

                        if (cmdHD.ExecuteNonQuery() == 0)
                            throw new Exception("Hóa đơn không tồn tại hoặc đã được thanh toán trước đó.");
                    }

                    List<ChiTietHoaDonDTO> dsChiTiet = new List<ChiTietHoaDonDTO>();
                    string selectCT = @"SELECT ct.MaDV, ct.SoLuong, m.LoaiDV, m.TenDV
                                        FROM ChiTietHoaDon ct
                                        INNER JOIN MenuDichVu m ON ct.MaDV = m.MaDV
                                        WHERE ct.MaHD = @MaHD";
                    using (SqlCommand cmdSelect = new SqlCommand(selectCT, conn, transaction))
                    {
                        cmdSelect.Parameters.AddWithValue("@MaHD", maHD);
                        using (SqlDataReader reader = cmdSelect.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                dsChiTiet.Add(new ChiTietHoaDonDTO
                                {
                                    MaDV = reader.GetInt32(0),
                                    SoLuong = reader.GetInt32(1),
                                    LoaiDV = reader.GetString(2),
                                    TenDV = reader.GetString(3)
                                });
                            }
                        }
                    }

                    string updateKho = "UPDATE MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV AND TonKho >= @SoLuong";
                    foreach (var item in dsChiTiet)
                    {
                        if (item.LoaiDV == "Phụ kiện")
                            continue;

                        using (SqlCommand cmdKho = new SqlCommand(updateKho, conn, transaction))
                        {
                            cmdKho.Parameters.AddWithValue("@SoLuong", item.SoLuong);
                            cmdKho.Parameters.AddWithValue("@MaDV", item.MaDV);
                            int rows = cmdKho.ExecuteNonQuery();
                            if (rows == 0)
                                throw new Exception($"Mặt hàng '{item.TenDV}' không đủ tồn kho để xuất bán.");
                        }
                    }

                    string updateBan = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                    using (SqlCommand cmdBan = new SqlCommand(updateBan, conn, transaction))
                    {
                        cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                        cmdBan.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}