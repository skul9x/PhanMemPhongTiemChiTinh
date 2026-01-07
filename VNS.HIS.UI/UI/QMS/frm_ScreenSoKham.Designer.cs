namespace VNS.UI.QMS
{
	// Token: 0x020000FC RID: 252
	public partial class frm_ScreenSoKham : global::System.Windows.Forms.Form
	{
		// Token: 0x06001A85 RID: 6789 RVA: 0x003435A4 File Offset: 0x003417A4
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x003435DC File Offset: 0x003417DC
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VNS.UI.QMS.frm_ScreenSoKham));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.grpThongTin = new global::Janus.Windows.EditControls.UIGroupBox();
			this.lblQuaySo = new global::System.Windows.Forms.Label();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.lblTenDonVi = new global::System.Windows.Forms.Label();
			this.cmdConfig = new global::System.Windows.Forms.Button();
			this.lblSoKham = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTin).BeginInit();
			this.grpThongTin.SuspendLayout();
			this.panel2.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.grpThongTin);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new global::System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(732, 611);
			this.panel1.TabIndex = 0;
			this.grpThongTin.BackColor = global::System.Drawing.Color.Black;
			this.grpThongTin.BorderColor = global::System.Drawing.Color.Black;
			this.grpThongTin.Controls.Add(this.lblQuaySo);
			this.grpThongTin.Controls.Add(this.panel2);
			this.grpThongTin.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grpThongTin.Font = new global::System.Drawing.Font("Times New Roman", 50f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grpThongTin.ForeColor = global::System.Drawing.Color.Red;
			this.grpThongTin.FormatStyle.BackColor = global::System.Drawing.Color.Black;
			this.grpThongTin.FormatStyle.Font = new global::System.Drawing.Font("Times New Roman", 55f, global::System.Drawing.FontStyle.Bold);
			this.grpThongTin.FormatStyle.FontBold = global::Janus.Windows.UI.TriState.True;
			this.grpThongTin.FormatStyle.ForeColor = global::System.Drawing.Color.Yellow;
			this.grpThongTin.FrameStyle = global::Janus.Windows.EditControls.FrameStyle.None;
			this.grpThongTin.Location = new global::System.Drawing.Point(0, 0);
			this.grpThongTin.Name = "grpThongTin";
			this.grpThongTin.Size = new global::System.Drawing.Size(732, 611);
			this.grpThongTin.TabIndex = 1;
			this.grpThongTin.Text = "Thông tin số khám";
			this.grpThongTin.TextAlignment = global::Janus.Windows.EditControls.TextAlignment.Center;
			this.grpThongTin.UseCompatibleTextRendering = true;
			this.grpThongTin.VisualStyle = global::Janus.Windows.UI.Dock.PanelVisualStyle.VS2005;
			this.lblQuaySo.AutoSize = true;
			this.lblQuaySo.BackColor = global::System.Drawing.Color.Black;
			this.lblQuaySo.Dock = global::System.Windows.Forms.DockStyle.Left;
			this.lblQuaySo.Font = new global::System.Drawing.Font("Times New Roman", 18f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblQuaySo.ForeColor = global::System.Drawing.Color.White;
			this.lblQuaySo.Location = new global::System.Drawing.Point(0, 88);
			this.lblQuaySo.Name = "lblQuaySo";
			this.lblQuaySo.Size = new global::System.Drawing.Size(109, 26);
			this.lblQuaySo.TabIndex = 3;
			this.lblQuaySo.Text = "Quầy số :";
			this.panel2.BackColor = global::System.Drawing.Color.Black;
			this.panel2.Controls.Add(this.lblTenDonVi);
			this.panel2.Controls.Add(this.cmdConfig);
			this.panel2.Controls.Add(this.lblSoKham);
			this.panel2.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.panel2.Location = new global::System.Drawing.Point(0, 88);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(732, 520);
			this.panel2.TabIndex = 1;
			this.lblTenDonVi.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblTenDonVi.AutoSize = true;
			this.lblTenDonVi.BackColor = global::System.Drawing.Color.Black;
			this.lblTenDonVi.Font = new global::System.Drawing.Font("Times New Roman", 14f, global::System.Drawing.FontStyle.Bold);
			this.lblTenDonVi.ForeColor = global::System.Drawing.Color.White;
			this.lblTenDonVi.Location = new global::System.Drawing.Point(3, 494);
			this.lblTenDonVi.Name = "lblTenDonVi";
			this.lblTenDonVi.Size = new global::System.Drawing.Size(346, 22);
			this.lblTenDonVi.TabIndex = 2;
			this.lblTenDonVi.Text = "BỆNH VIỆN NỘI TIẾT TRUNG ƯƠNG";
			this.cmdConfig.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdConfig.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdConfig.BackgroundImage");
			this.cmdConfig.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
			this.cmdConfig.Location = new global::System.Drawing.Point(690, 481);
			this.cmdConfig.Name = "cmdConfig";
			this.cmdConfig.Size = new global::System.Drawing.Size(40, 40);
			this.cmdConfig.TabIndex = 1;
			this.cmdConfig.UseVisualStyleBackColor = true;
			this.cmdConfig.Visible = false;
			this.lblSoKham.BackColor = global::System.Drawing.Color.Black;
			this.lblSoKham.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.lblSoKham.Font = new global::System.Drawing.Font("Times New Roman", 300f, global::System.Drawing.FontStyle.Bold);
			this.lblSoKham.ForeColor = global::System.Drawing.Color.Red;
			this.lblSoKham.Location = new global::System.Drawing.Point(0, 0);
			this.lblSoKham.Name = "lblSoKham";
			this.lblSoKham.Size = new global::System.Drawing.Size(732, 520);
			this.lblSoKham.TabIndex = 0;
			this.lblSoKham.Text = "1";
			this.lblSoKham.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.None;
			base.ClientSize = new global::System.Drawing.Size(732, 611);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_ScreenSoKham";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Quầy số";
			base.TopMost = true;
			base.WindowState = global::System.Windows.Forms.FormWindowState.Maximized;
			base.Load += new global::System.EventHandler(this.frm_ScreenSoKham_Load);
			this.panel1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.grpThongTin).EndInit();
			this.grpThongTin.ResumeLayout(false);
			this.grpThongTin.PerformLayout();
			this.panel2.ResumeLayout(false);
			this.panel2.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04002B41 RID: 11073
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04002B42 RID: 11074
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04002B43 RID: 11075
		private global::Janus.Windows.EditControls.UIGroupBox grpThongTin;

		// Token: 0x04002B44 RID: 11076
		private global::System.Windows.Forms.Label lblQuaySo;

		// Token: 0x04002B45 RID: 11077
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x04002B46 RID: 11078
		private global::System.Windows.Forms.Label lblTenDonVi;

		// Token: 0x04002B47 RID: 11079
		private global::System.Windows.Forms.Button cmdConfig;

		// Token: 0x04002B48 RID: 11080
		private global::System.Windows.Forms.Label lblSoKham;
	}
}
