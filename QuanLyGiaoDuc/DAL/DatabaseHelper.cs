#nullable disable
using System;
using System.Data;
using Microsoft.Data.Sqlite;

namespace QuanLyGiaoDuc.DAL;

public static class DatabaseHelper
{
    // CSDL SQLite dạng file lưu trực tiếp trong thư mục chạy chương trình
    public const string ConnectionString = "Data Source=school.db";

    public static SqliteConnection GetConnection()
    {
        return new SqliteConnection(ConnectionString);
    }

    public static void InitializeDatabase()
    {
        SqliteConnection conn = new SqliteConnection(ConnectionString);
        try
        {
            conn.Open();

            // 1. Tạo bảng Lop
            string createLopTable = @"
                CREATE TABLE IF NOT EXISTS Lop (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MaLop TEXT NOT NULL UNIQUE,
                    TenLop TEXT NOT NULL,
                    SoLuong INTEGER NOT NULL,
                    MaKhoa TEXT NOT NULL
                );";
            using (var cmd = new SqliteCommand(createLopTable, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Chèn dữ liệu mẫu cho Lớp nếu bảng trống
            string countLop = "SELECT COUNT(*) FROM Lop";
            using (var cmdCount = new SqliteCommand(countLop, conn))
            {
                long count = (long)cmdCount.ExecuteScalar();
                if (count == 0)
                {
                    string insertLop = @"
                        INSERT INTO Lop (MaLop, TenLop, SoLuong, MaKhoa) VALUES 
                        ('CNTT1', 'Information Technology 1', 50, 'FIT'),
                        ('CNTT2', 'Information Technology 2', 45, 'FIT'),
                        ('QTKD1', 'Business Administration 1', 60, 'FBA');";
                    using (var cmdInsert = new SqliteCommand(insertLop, conn))
                    {
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }

            // 2. Tạo bảng CoVanHocTap
            string createCoVanTable = @"
                CREATE TABLE IF NOT EXISTS CoVanHocTap (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    MaCoVan TEXT NOT NULL UNIQUE,
                    TenCoVan TEXT NOT NULL,
                    NgaySinh TEXT NOT NULL,
                    GioiTinh TEXT NOT NULL,
                    MaLop TEXT NOT NULL,
                    MaKhoa TEXT NOT NULL
                );";
            using (var cmd = new SqliteCommand(createCoVanTable, conn))
            {
                cmd.ExecuteNonQuery();
            }

            // Chèn dữ liệu mẫu cho Cố vấn nếu bảng trống
            string countCoVan = "SELECT COUNT(*) FROM CoVanHocTap";
            using (var cmdCount = new SqliteCommand(countCoVan, conn))
            {
                long count = (long)cmdCount.ExecuteScalar();
                if (count == 0)
                {
                    string insertCoVan = @"
                        INSERT INTO CoVanHocTap (MaCoVan, TenCoVan, NgaySinh, GioiTinh, MaLop, MaKhoa) VALUES
                        ('CV01', 'John Doe', '1985-05-12', 'Male', 'CNTT1', 'FIT'),
                        ('CV02', 'Jane Smith', '1990-08-25', 'Female', 'CNTT2', 'FIT');";
                    using (var cmdInsert = new SqliteCommand(insertCoVan, conn))
                    {
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Windows.Forms.MessageBox.Show($"SQLite Database Initialization Error: {ex.Message}", "Database Error", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
        }
        finally
        {
            if (conn != null && conn.State != ConnectionState.Closed)
            {
                conn.Close();
                conn.Dispose();
            }
        }
    }
}
