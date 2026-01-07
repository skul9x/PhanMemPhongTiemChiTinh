namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002A RID: 42
	public partial class frmSplash : global::System.Windows.Forms.Form
	{
		// Token: 0x06000950 RID: 2384 RVA: 0x00069B7C File Offset: 0x00067F7C
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				bool flag = this.components != null;
				if (flag)
				{
					this.components.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00069EA0 File Offset: 0x000682A0
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frmSplash));
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.lblIntro = new global::System.Windows.Forms.Label();
			this.Timer1 = new global::System.Windows.Forms.Timer(this.components);
			this.lblLoad = new global::System.Windows.Forms.Label();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.GroupBox2 = new global::System.Windows.Forms.GroupBox();
			this.GroupBox3 = new global::System.Windows.Forms.GroupBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.GroupBox1.SuspendLayout();
			this.SuspendLayout();
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 32);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(536, 272);
			pictureBox2.Size = size;
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.PictureBox1.TabIndex = 0;
			this.PictureBox1.TabStop = false;
			this.lblIntro.BackColor = global::System.Drawing.Color.CornflowerBlue;
			this.lblIntro.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblIntro.ForeColor = global::System.Drawing.Color.Yellow;
			global::System.Windows.Forms.Control lblIntro = this.lblIntro;
			location = new global::System.Drawing.Point(8, 372);
			lblIntro.Location = location;
			this.lblIntro.Name = "lblIntro";
			global::System.Windows.Forms.Control lblIntro2 = this.lblIntro;
			size = new global::System.Drawing.Size(512, 16);
			lblIntro2.Size = size;
			this.lblIntro.TabIndex = 1;
			this.lblIntro.Text = "For Win2000 or higher - Copyright (c) by DVC Company";
			this.lblIntro.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.lblLoad.BackColor = global::System.Drawing.Color.CornflowerBlue;
			this.lblLoad.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.lblLoad.ForeColor = global::System.Drawing.Color.Yellow;
			global::System.Windows.Forms.Control lblLoad = this.lblLoad;
			location = new global::System.Drawing.Point(8, 6);
			lblLoad.Location = location;
			this.lblLoad.Name = "lblLoad";
			global::System.Windows.Forms.Control lblLoad2 = this.lblLoad;
			size = new global::System.Drawing.Size(288, 16);
			lblLoad2.Size = size;
			this.lblLoad.TabIndex = 2;
			this.lblLoad.Text = "Loading";
			this.GroupBox1.Controls.Add(this.GroupBox2);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(0, 24);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(536, 8);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 3;
			this.GroupBox1.TabStop = false;
			global::System.Windows.Forms.Control groupBox3 = this.GroupBox2;
			location = new global::System.Drawing.Point(0, 0);
			groupBox3.Location = location;
			this.GroupBox2.Name = "GroupBox2";
			global::System.Windows.Forms.Control groupBox4 = this.GroupBox2;
			size = new global::System.Drawing.Size(536, 8);
			groupBox4.Size = size;
			this.GroupBox2.TabIndex = 4;
			this.GroupBox2.TabStop = false;
			global::System.Windows.Forms.Control groupBox5 = this.GroupBox3;
			location = new global::System.Drawing.Point(-32, 304);
			groupBox5.Location = location;
			this.GroupBox3.Name = "GroupBox3";
			global::System.Windows.Forms.Control groupBox6 = this.GroupBox3;
			size = new global::System.Drawing.Size(568, 5);
			groupBox6.Size = size;
			this.GroupBox3.TabIndex = 4;
			this.GroupBox3.TabStop = false;
			this.Label1.ForeColor = global::System.Drawing.Color.White;
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(456, 8);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(64, 16);
			label2.Size = size;
			this.Label1.TabIndex = 5;
			this.Label1.Text = "Version 2.0";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.Label2.BackColor = global::System.Drawing.Color.CornflowerBlue;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.Black;
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(0, 312);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(528, 60);
			label4.Size = size;
			this.Label2.TabIndex = 6;
			this.Label2.Text = "Warning: This computer program is protected by copyright law and international treaties. Unauthorized duplication or distribution of this program, or any portion of it, may result in severe civil or criminal penalties and will be prosecuted to the maximum extent possible under the law.";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			this.BackColor = global::System.Drawing.Color.CornflowerBlue;
			size = new global::System.Drawing.Size(528, 392);
			this.ClientSize = size;
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.GroupBox3);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.lblLoad);
			this.Controls.Add(this.lblIntro);
			this.Controls.Add(this.PictureBox1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			this.KeyPreview = true;
			this.Name = "frmSplash";
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "dlgSplash";
			this.TopMost = true;
			this.GroupBox1.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		// Token: 0x04000416 RID: 1046
		private global::System.ComponentModel.IContainer components;
	}
}
