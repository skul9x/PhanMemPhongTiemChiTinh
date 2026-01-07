namespace VBITJSC
{
	// Token: 0x02000008 RID: 8
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class frm_CheckingKey : global::System.Windows.Forms.Form
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00004448 File Offset: 0x00003448
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00004468 File Offset: 0x00003468
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VBITJSC.frm_CheckingKey));
			this.label1 = new global::System.Windows.Forms.Label();
			this.progressBar1 = new global::System.Windows.Forms.ProgressBar();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.GroupBox1.SuspendLayout();
			this.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.ForeColor = global::System.Drawing.Color.Maroon;
			global::System.Windows.Forms.Control label = this.label1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(49, 11);
			label.Location = location;
			this.label1.Name = "label1";
			global::System.Windows.Forms.Control label2 = this.label1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(252, 16);
			label2.Size = size;
			this.label1.TabIndex = 3;
			this.label1.Text = "Đang kiểm tra bản quyền phần mềm...";
			global::System.Windows.Forms.Control progressBar = this.progressBar1;
			location = new global::System.Drawing.Point(50, 38);
			progressBar.Location = location;
			this.progressBar1.MarqueeAnimationSpeed = 50;
			this.progressBar1.Name = "progressBar1";
			global::System.Windows.Forms.Control progressBar2 = this.progressBar1;
			size = new global::System.Drawing.Size(251, 19);
			progressBar2.Size = size;
			this.progressBar1.Step = 1;
			this.progressBar1.Style = global::System.Windows.Forms.ProgressBarStyle.Marquee;
			this.progressBar1.TabIndex = 2;
			this.Label2.BackColor = global::System.Drawing.Color.White;
			this.Label2.Dock = global::System.Windows.Forms.DockStyle.Top;
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(3, 16);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(427, 83);
			label4.Size = size;
			this.Label2.TabIndex = 0;
			this.Label2.Text = "Please wait for a few seconds...";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.Label2.UseWaitCursor = true;
			this.PictureBox1.BackColor = global::System.Drawing.Color.White;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(195, 77);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(32, 32);
			pictureBox2.Size = size;
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.AutoSize;
			this.PictureBox1.TabIndex = 4;
			this.PictureBox1.TabStop = false;
			this.PictureBox1.UseWaitCursor = true;
			this.Label3.AutoSize = true;
			this.Label3.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label5 = this.Label3;
			location = new global::System.Drawing.Point(7, 29);
			label5.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label6 = this.Label3;
			size = new global::System.Drawing.Size(107, 14);
			label6.Size = size;
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Copyright © VietBaIT";
			this.Label3.UseWaitCursor = true;
			this.Label4.AutoSize = true;
			this.Label4.Font = new global::System.Drawing.Font("Arial", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label4.ForeColor = global::System.Drawing.Color.Maroon;
			global::System.Windows.Forms.Control label7 = this.Label4;
			location = new global::System.Drawing.Point(6, 10);
			label7.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label8 = this.Label4;
			size = new global::System.Drawing.Size(80, 19);
			label8.Size = size;
			this.Label4.TabIndex = 1;
			this.Label4.Text = "APPType";
			this.Label4.UseWaitCursor = true;
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.Label4);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Dock = global::System.Windows.Forms.DockStyle.Fill;
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(0, 0);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(433, 137);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 5;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.UseWaitCursor = true;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.White;
			size = new global::System.Drawing.Size(433, 137);
			this.ClientSize = size;
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.progressBar1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frm_CheckingKey";
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.TopMost = true;
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x0400001A RID: 26
		private global::System.ComponentModel.IContainer components;
	}
}
