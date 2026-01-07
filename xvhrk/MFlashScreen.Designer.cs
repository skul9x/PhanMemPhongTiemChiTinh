namespace xvhrk
{
	// Token: 0x0200000D RID: 13
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class MFlashScreen : global::System.Windows.Forms.Form
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x0001AE54 File Offset: 0x00019254
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			bool flag = disposing && this.components != null;
			if (flag)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0001AE8C File Offset: 0x0001928C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::xvhrk.MFlashScreen));
			this.Label2 = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.LinkLabel1 = new global::System.Windows.Forms.LinkLabel();
			this.lblProperty = new global::System.Windows.Forms.Label();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.SuspendLayout();
			this.Label2.BackColor = global::System.Drawing.Color.Transparent;
			this.Label2.Dock = global::System.Windows.Forms.DockStyle.Top;
			this.Label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label2;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 0);
			label.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label2 = this.Label2;
			global::System.Drawing.Size size = new global::System.Drawing.Size(579, 253);
			label2.Size = size;
			this.Label2.TabIndex = 0;
			this.Label2.Text = "We are checking your license. Please wait for a few seconds...";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.BottomCenter;
			this.Label2.UseWaitCursor = true;
			this.PictureBox1.BackColor = global::System.Drawing.Color.Transparent;
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(229, 101);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(111, 107);
			pictureBox2.Size = size;
			this.PictureBox1.TabIndex = 4;
			this.PictureBox1.TabStop = false;
			this.PictureBox1.UseWaitCursor = true;
			this.Label3.AutoSize = true;
			this.Label3.BackColor = global::System.Drawing.Color.Transparent;
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label3;
			location = new global::System.Drawing.Point(6, 26);
			label3.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label4 = this.Label3;
			size = new global::System.Drawing.Size(117, 15);
			label4.Size = size;
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Copyright © Medilab";
			this.Label3.UseWaitCursor = true;
			this.Label4.AutoSize = true;
			this.Label4.BackColor = global::System.Drawing.Color.Transparent;
			this.Label4.Font = new global::System.Drawing.Font("Arial", 14.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label4.ForeColor = global::System.Drawing.Color.Maroon;
			global::System.Windows.Forms.Control label5 = this.Label4;
			location = new global::System.Drawing.Point(5, 1);
			label5.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label6 = this.Label4;
			size = new global::System.Drawing.Size(95, 22);
			label6.Size = size;
			this.Label4.TabIndex = 1;
			this.Label4.Text = "APPType";
			this.Label4.UseWaitCursor = true;
			this.LinkLabel1.AutoSize = true;
			this.LinkLabel1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control linkLabel = this.LinkLabel1;
			location = new global::System.Drawing.Point(9, 45);
			linkLabel.Location = location;
			this.LinkLabel1.Name = "LinkLabel1";
			global::System.Windows.Forms.Control linkLabel2 = this.LinkLabel1;
			size = new global::System.Drawing.Size(147, 16);
			linkLabel2.Size = size;
			this.LinkLabel1.TabIndex = 5;
			this.LinkLabel1.TabStop = true;
			this.LinkLabel1.Text = "vnmedilab@gmail.com";
			this.lblProperty.AutoSize = true;
			global::System.Windows.Forms.Control lblProperty = this.lblProperty;
			location = new global::System.Drawing.Point(12, 325);
			lblProperty.Location = location;
			this.lblProperty.Name = "lblProperty";
			global::System.Windows.Forms.Control lblProperty2 = this.lblProperty;
			size = new global::System.Drawing.Size(73, 13);
			lblProperty2.Size = size;
			this.lblProperty.TabIndex = 6;
			this.lblProperty.Tag = "NewPwd4Hrk";
			this.lblProperty.Text = "NewPwd4Hrk";
			this.lblProperty.Visible = false;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = global::System.Drawing.Color.White;
			this.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("$this.BackgroundImage");
			size = new global::System.Drawing.Size(579, 350);
			this.ClientSize = size;
			this.Controls.Add(this.lblProperty);
			this.Controls.Add(this.LinkLabel1);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label2);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MFlashScreen";
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.TopMost = true;
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x04000050 RID: 80
		private global::System.ComponentModel.IContainer components;
	}
}
