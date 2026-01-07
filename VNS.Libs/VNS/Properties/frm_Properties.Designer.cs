namespace VNS.Properties
{
	// Token: 0x0200006A RID: 106
	public partial class frm_Properties : global::System.Windows.Forms.Form
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0001B9D8 File Offset: 0x00019BD8
		private void InitializeComponent()
		{
			this.panel1 = new global::System.Windows.Forms.Panel();
			this.cmdCancel = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.grdProperties = new global::System.Windows.Forms.PropertyGrid();
			this.panel1.SuspendLayout();
			base.SuspendLayout();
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
			this.grdProperties.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.grdProperties.Location = new global::System.Drawing.Point(0, 0);
			this.grdProperties.Name = "grdProperties";
			this.grdProperties.Size = new global::System.Drawing.Size(784, 518);
			this.grdProperties.TabIndex = 4;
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
			base.ResumeLayout(false);
		}

		// Token: 0x04000293 RID: 659
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x04000294 RID: 660
		private global::System.Windows.Forms.Panel panel1;

		// Token: 0x04000295 RID: 661
		private global::System.Windows.Forms.Button cmdCancel;

		// Token: 0x04000296 RID: 662
		private global::System.Windows.Forms.Button cmdOK;

		// Token: 0x04000297 RID: 663
		private global::System.Windows.Forms.PropertyGrid grdProperties;
	}
}
