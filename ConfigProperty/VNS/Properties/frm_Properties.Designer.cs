namespace VNS.Properties
{
	// Token: 0x02000002 RID: 2
	public partial class frm_Properties : global::System.Windows.Forms.Form
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000022E8 File Offset: 0x000004E8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002320 File Offset: 0x00000520
		private void InitializeComponent()
		{
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.grdProperties = new global::System.Windows.Forms.PropertyGrid();
			this.cmdTestDB = new global::System.Windows.Forms.Button();
			this.lblMsg1 = new global::System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
			this.panel1.Controls.Add(this.lblMsg1);
			this.panel1.Controls.Add(this.cmdTestDB);
			this.panel1.Controls.Add(this.cmdCancel);
			this.panel1.Controls.Add(this.cmdOK);
			this.panel1.Dock = global::System.Windows.Forms.DockStyle.Bottom;
			this.panel1.Location = new global::System.Drawing.Point(0, 518);
			this.panel1.Name = "panel1";
			this.panel1.Size = new global::System.Drawing.Size(784, 44);
			this.panel1.TabIndex = 3;
			this.cmdCancel.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdCancel.Location = new global::System.Drawing.Point(680, 9);
			this.cmdCancel.Name = "cmdCancel";
			this.cmdCancel.Size = new global::System.Drawing.Size(92, 28);
			this.cmdCancel.TabIndex = 1;
			this.cmdCancel.Text = "Cancel";
			this.cmdCancel.UseVisualStyleBackColor = true;
			this.cmdCancel.Click += new global::System.EventHandler(this.cmdCancel_Click);
			this.cmdOK.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdOK.Location = new global::System.Drawing.Point(582, 9);
			this.cmdOK.Name = "cmdOK";
			this.cmdOK.Size = new global::System.Drawing.Size(92, 28);
			this.cmdOK.TabIndex = 0;
			this.cmdOK.Text = "OK";
			this.cmdOK.UseVisualStyleBackColor = true;
			this.cmdOK.Click += new global::System.EventHandler(this.cmdOK_Click);
			this.grdProperties.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.grdProperties.Font = new global::System.Drawing.Font("Arial", 9f);
			this.grdProperties.Location = new global::System.Drawing.Point(0, 0);
			this.grdProperties.Name = "grdProperties";
			this.grdProperties.Size = new global::System.Drawing.Size(784, 518);
			this.grdProperties.TabIndex = 4;
			this.cmdTestDB.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.cmdTestDB.Location = new global::System.Drawing.Point(12, 9);
			this.cmdTestDB.Name = "cmdTestDB";
			this.cmdTestDB.Size = new global::System.Drawing.Size(92, 28);
			this.cmdTestDB.TabIndex = 3;
			this.cmdTestDB.Text = "Test DB";
			this.cmdTestDB.UseVisualStyleBackColor = true;
			this.lblMsg1.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left);
			this.lblMsg1.AutoSize = true;
			this.lblMsg1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblMsg1.Location = new global::System.Drawing.Point(110, 16);
			this.lblMsg1.Name = "lblMsg1";
			this.lblMsg1.Size = new global::System.Drawing.Size(33, 15);
			this.lblMsg1.TabIndex = 65;
			this.lblMsg1.Text = "MSG";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(784, 562);
			base.Controls.Add(this.grdProperties);
			base.Controls.Add(this.panel1);
			base.KeyPreview = true;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "frm_Properties";
			base.ShowIcon = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Cấu hình";
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x04000002 RID: 2
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000003 RID: 3
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.Button cmdOK;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.PropertyGrid grdProperties;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.Button cmdTestDB;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.Label lblMsg1;
	}
}
