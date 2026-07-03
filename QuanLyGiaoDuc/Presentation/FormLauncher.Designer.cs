#nullable disable
namespace QuanLyGiaoDuc.Presentation
{
    partial class FormLauncher
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.btnClassManager = new System.Windows.Forms.Button();
            this.btnAdvisorManager = new System.Windows.Forms.Button();
            this.panelCard = new System.Windows.Forms.Panel();
            this.panelCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelCard
            // 
            this.panelCard.BackColor = System.Drawing.Color.White;
            this.panelCard.Controls.Add(this.lblHeader);
            this.panelCard.Controls.Add(this.lblSubHeader);
            this.panelCard.Controls.Add(this.btnClassManager);
            this.panelCard.Controls.Add(this.btnAdvisorManager);
            this.panelCard.Location = new System.Drawing.Point(30, 30);
            this.panelCard.Name = "panelCard";
            this.panelCard.Size = new System.Drawing.Size(340, 290);
            this.panelCard.TabIndex = 0;
            this.panelCard.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelCard_Paint);
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI Black", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(79, 70, 229);
            this.lblHeader.Location = new System.Drawing.Point(20, 20);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(300, 35);
            this.lblHeader.Text = "MY TASKS RUNNER";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubHeader
            // 
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSubHeader.Location = new System.Drawing.Point(20, 55);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Size = new System.Drawing.Size(300, 20);
            this.lblSubHeader.Text = "Select form to launch and manage:";
            this.lblSubHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClassManager
            // 
            this.btnClassManager.Location = new System.Drawing.Point(30, 100);
            this.btnClassManager.Name = "btnClassManager";
            this.btnClassManager.Size = new System.Drawing.Size(280, 55);
            this.btnClassManager.TabIndex = 1;
            this.btnClassManager.Text = "📁   Class Management";
            this.btnClassManager.UseVisualStyleBackColor = true;
            // 
            // btnAdvisorManager
            // 
            this.btnAdvisorManager.Location = new System.Drawing.Point(30, 180);
            this.btnAdvisorManager.Name = "btnAdvisorManager";
            this.btnAdvisorManager.Size = new System.Drawing.Size(280, 55);
            this.btnAdvisorManager.TabIndex = 2;
            this.btnAdvisorManager.Text = "👥   Academic Advisor Management";
            this.btnAdvisorManager.UseVisualStyleBackColor = true;
            // 
            // FormLauncher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(400, 350);
            this.Controls.Add(this.panelCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FormLauncher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "My Tasks Runner";
            this.panelCard.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelCard;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSubHeader;
        private System.Windows.Forms.Button btnClassManager;
        private System.Windows.Forms.Button btnAdvisorManager;
    }
}
