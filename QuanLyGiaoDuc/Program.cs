#nullable disable
using System;
using System.Windows.Forms;
using QuanLyGiaoDuc.DAL;
using QuanLyGiaoDuc.Presentation;

namespace QuanLyGiaoDuc;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        
        // Khởi tạo cơ sở dữ liệu SQLite (school.db)
        DatabaseHelper.InitializeDatabase();
        
        // Khởi chạy Form Launcher (bộ khởi chạy các task của bạn)
        Application.Run(new FormLauncher());
    }    
}