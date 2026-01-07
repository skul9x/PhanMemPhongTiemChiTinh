namespace VMS.LIS.CommonLibrary
{
	// Token: 0x02000061 RID: 97
	public partial class Processing : global::System.Windows.Forms.Form
	{
		// Token: 0x060003C9 RID: 969 RVA: 0x000200DC File Offset: 0x0001E2DC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00020114 File Offset: 0x0001E314
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VMS.LIS.CommonLibrary.Processing));
			this.Label1 = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.GroupBox1.SuspendLayout();
			base.SuspendLayout();
			this.Label1.BackColor = global::System.Drawing.Color.White;
			this.Label1.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label1.Location = new global::System.Drawing.Point(3, 16);
			this.Label1.Name = "Label1";
			this.Label1.Size = new global::System.Drawing.Size(457, 105);
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Please wait for a few seconds...";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.Label1.UseWaitCursor = true;
			this.PictureBox1.BackColor = global::System.Drawing.Color.White;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			this.PictureBox1.Location = new global::System.Drawing.Point(205, 91);
			this.PictureBox1.Name = "PictureBox1";
			this.PictureBox1.Size = new global::System.Drawing.Size(32, 32);
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.PictureBox1.TabIndex = 3;
			this.PictureBox1.TabStop = false;
			this.PictureBox1.UseWaitCursor = true;
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.Location = new global::System.Drawing.Point(7, 35);
			this.Label3.Name = "Label3";
			this.Label3.Size = new global::System.Drawing.Size(106, 14);
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Copyright © YR.Com";
			this.Label3.UseWaitCursor = true;
			this.Label2.AutoSize = true;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.Maroon;
			this.Label2.Location = new global::System.Drawing.Point(6, 10);
			this.Label2.Name = "Label2";
			this.Label2.Size = new global::System.Drawing.Size(80, 22);
			this.Label2.TabIndex = 1;
			this.Label2.Text = "YR.APP";
			this.Label2.UseWaitCursor = true;
			this.GroupBox1.BackColor = global::System.Drawing.Color.White;
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			this.GroupBox1.Location = new global::System.Drawing.Point(0, 0);
			this.GroupBox1.Name = "GroupBox1";
			this.GroupBox1.Size = new global::System.Drawing.Size(463, 149);
			this.GroupBox1.TabIndex = 4;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.UseWaitCursor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(463, 149);
			base.Controls.Add(this.PictureBox1);
			base.Controls.Add(this.GroupBox1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			base.KeyPreview = true;
			base.Name = "Processing";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Processing";
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400024A RID: 586
		private global::System.ComponentModel.IContainer components = null;

		// Token: 0x0400024B RID: 587
		internal global::System.Windows.Forms.Label Label1;

		// Token: 0x0400024C RID: 588
		internal global::System.Windows.Forms.PictureBox PictureBox1;

		// Token: 0x0400024D RID: 589
		internal global::System.Windows.Forms.Label Label3;

		// Token: 0x0400024E RID: 590
		internal global::System.Windows.Forms.Label Label2;

		// Token: 0x0400024F RID: 591
		internal global::System.Windows.Forms.GroupBox GroupBox1;
	}
}
