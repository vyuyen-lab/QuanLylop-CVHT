#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyGiaoDuc.Presentation;

public static class CommonHelper
{
    // Tạo Icon động hình tròn chứa chữ "E" trên nền màu Indigo để gán cho các Form
    public static void SetCustomIcon(Form form)
    {
        try
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    
                    // Vẽ nền tròn Indigo
                    using (Brush brush = new SolidBrush(Color.FromArgb(79, 70, 229)))
                    {
                        g.FillEllipse(brush, 1, 1, 30, 30);
                    }

                    // Vẽ chữ E trắng chính giữa
                    using (Font font = new Font("Segoe UI", 15F, FontStyle.Bold))
                    {
                        using (Brush textBrush = new SolidBrush(Color.White))
                        {
                            g.DrawString("E", font, textBrush, new PointF(7, 2));
                        }
                    }
                }

                // Gán icon cho Form
                IntPtr hIcon = bmp.GetHicon();
                form.Icon = Icon.FromHandle(hIcon);
            }
        }
        catch
        {
            // Bỏ qua nếu môi trường không hỗ trợ vẽ Icon
        }
    }

    public static void ConfigureFlatButton(Button btn, Color backColor)
    {
        btn.BackColor = backColor;
        btn.ForeColor = Color.White;
        btn.FlatStyle = FlatStyle.Flat;
        btn.FlatAppearance.BorderSize = 0;
        btn.Cursor = Cursors.Hand;
        btn.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);

        // Hover Effect
        btn.MouseEnter += (s, e) => btn.BackColor = Color.FromArgb(
            Math.Max(0, backColor.R - 20),
            Math.Max(0, backColor.G - 20),
            Math.Max(0, backColor.B - 20)
        );
        btn.MouseLeave += (s, e) => btn.BackColor = backColor;
    }

    public static void ConfigureDataGridView(DataGridView dgv)
    {
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgv.EnableHeadersVisualStyles = false;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.MultiSelect = false;
        dgv.AllowUserToAddRows = false;
        dgv.GridColor = Color.FromArgb(226, 232, 240);
        dgv.ReadOnly = true;

        // Header style
        dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(79, 70, 229);
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
        dgv.ColumnHeadersHeight = 40;

        // Row style
        dgv.RowTemplate.Height = 35;
        dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 242, 255);
        dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(79, 70, 229);
        dgv.DefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
        dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);

        // Xen kẽ các dòng màu xám nhạt
        dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
    }
}
