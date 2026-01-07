namespace CIS.CoreApp
{
	// Token: 0x02000017 RID: 23
	public partial class frm_Settings : global::System.Windows.Forms.Form
	{
		// Token: 0x060000E9 RID: 233 RVA: 0x0000F5A0 File Offset: 0x0000D7A0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000F5D8 File Offset: 0x0000D7D8
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::CIS.CoreApp.frm_Settings));
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdPrintSettings = new global::System.Windows.Forms.Button();
			this.cmdLoadSysparams = new global::Janus.Windows.EditControls.UIButton();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.grdProperties = new global::System.Windows.Forms.PropertyGrid();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.cmdPrintSettings);
			this.panel1.Controls.Add(this.cmdLoadSysparams);
			this.panel1.Controls.Add(this.cmdCancel);
			this.panel1.Controls.Add(this.cmdOK);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 518);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 44);
			this.panel1.TabIndex = 5;
			this.cmdPrintSettings.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdPrintSettings.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPrintSettings.Location = new global::System.Drawing.Point(198, 6);
			this.cmdPrintSettings.Name = "cmdPrintSettings";
			this.cmdPrintSettings.Size = new global::System.Drawing.Size(92, 35);
			this.cmdPrintSettings.TabIndex = 374;
			this.cmdPrintSettings.Text = "Cấu hình in";
			this.cmdPrintSettings.UseVisualStyleBackColor = true;
			this.cmdPrintSettings.Click += new global::System.EventHandler(this.cmdPrintSettings_Click);
			this.cmdLoadSysparams.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdLoadSysparams.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdLoadSysparams.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("cmdLoadSysparams.Image");
			this.cmdLoadSysparams.ImageHorizontalAlignment = global::Janus.Windows.EditControls.ImageHorizontalAlignment.Near;
			this.cmdLoadSysparams.ImageSize = new global::System.Drawing.Size(23, 23);
			this.cmdLoadSysparams.Location = new global::System.Drawing.Point(3, 6);
			this.cmdLoadSysparams.Name = "cmdLoadSysparams";
			this.cmdLoadSysparams.Office2007ColorScheme = global::Janus.Windows.UI.Office2007ColorScheme.Custom;
			this.cmdLoadSysparams.Office2007CustomColor = global::System.Drawing.Color.White;
			this.cmdLoadSysparams.Size = new global::System.Drawing.Size(189, 35);
			this.cmdLoadSysparams.TabIndex = 373;
			this.cmdLoadSysparams.Text = "Nạp lại các biến hệ thống";
			this.cmdLoadSysparams.TextHorizontalAlignment = global::Janus.Windows.EditControls.TextAlignment.Near;
			this.cmdLoadSysparams.VisualStyle = global::Janus.Windows.UI.VisualStyle.OfficeXP;
			this.cmdCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdCancel.Location = new global::System.Drawing.Point(680, 6);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(92, 35);
			this.cmdCancel.TabIndex = 1;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			this.cmdOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdOK.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdOK.Location = new global::System.Drawing.Point(575, 6);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(92, 35);
			this.cmdOK.TabIndex = 0;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.cmdOK.Click += new global::System.EventHandler(this.cmdOK_Click);
			this.grdProperties.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdProperties.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdProperties.Location = new global::System.Drawing.Point(0, 0);
			this.grdProperties.Name = "grdProperties";
			this.grdProperties.Size = new global::System.Drawing.Size(784, 518);
			this.grdProperties.TabIndex = 7;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdProperties);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Settings";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cấu hình ứng dụng";
			base.Load += new global::System.EventHandler(this.frm_Settings_Load);
			this.panel1.ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x040000A5 RID: 165
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x040000A6 RID: 166
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x040000A7 RID: 167
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.Button cmdOK;

		// Token: 0x040000A9 RID: 169
		private global::Janus.Windows.EditControls.UIButton cmdLoadSysparams;

		// Token: 0x040000AA RID: 170
		private global::System.Windows.Forms.Button cmdPrintSettings;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.PropertyGrid grdProperties;
	}
}
