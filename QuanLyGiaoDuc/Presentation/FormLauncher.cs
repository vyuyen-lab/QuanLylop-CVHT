#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyGiaoDuc.Presentation;

public partial class FormLauncher : Form
{
    public FormLauncher()
    {
        InitializeComponent();
        CommonHelper.SetCustomIcon(this);
        
        // Cấu hình Design
        CommonHelper.ConfigureFlatButton(btnClassManager, Color.FromArgb(79, 70, 229));
        CommonHelper.ConfigureFlatButton(btnAdvisorManager, Color.FromArgb(16, 185, 129));

        btnClassManager.Click += BtnClassManager_Click;
        btnAdvisorManager.Click += BtnAdvisorManager_Click;
    }

    private void BtnClassManager_Click(object sender, EventArgs e)
    {
        using (FormQuanLyLop frm = new FormQuanLyLop())
        {
            frm.ShowDialog();
        }
    }

    private void BtnAdvisorManager_Click(object sender, EventArgs e)
    {
        using (FormQuanLyCoVan frm = new FormQuanLyCoVan())
        {
            frm.ShowDialog();
        }
    }

    private void PanelCard_Paint(object sender, PaintEventArgs e)
    {
        using (var pen = new Pen(Color.FromArgb(226, 232, 240), 1))
        {
            e.Graphics.DrawRectangle(pen, 0, 0, panelCard.Width - 1, panelCard.Height - 1);
        }
    }
}
