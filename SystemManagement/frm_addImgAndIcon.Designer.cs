namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000015 RID: 21
	public partial class frm_addImgAndIcon : global::System.Windows.Forms.Form
	{
		// Token: 0x06000110 RID: 272 RVA: 0x0000CAF0 File Offset: 0x0000AEF0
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

		// Token: 0x06000123 RID: 291 RVA: 0x0000CE3C File Offset: 0x0000B23C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_addImgAndIcon));
			this.cmdRemove = new global::System.Windows.Forms.Button();
			this.lstImgAndIcon = new global::System.Windows.Forms.ListBox();
			this.cmdOpen = new global::System.Windows.Forms.Button();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.cmdOK = new global::System.Windows.Forms.Button();
			this.GroupBox2 = new global::System.Windows.Forms.GroupBox();
			this.GroupBox1.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.SuspendLayout();
			this.cmdRemove.Enabled = false;
			this.cmdRemove.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdRemove.Image = (global::System.Drawing.Image)resources.GetObject("cmdRemove.Image");
			this.cmdRemove.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdRemove = this.cmdRemove;
			global::System.Drawing.Point location = new global::System.Drawing.Point(87, 243);
			cmdRemove.Location = location;
			this.cmdRemove.Name = "cmdRemove";
			global::System.Windows.Forms.Control cmdRemove2 = this.cmdRemove;
			global::System.Drawing.Size size = new global::System.Drawing.Size(69, 23);
			cmdRemove2.Size = size;
			this.cmdRemove.TabIndex = 5;
			this.cmdRemove.Text = "&Delete";
			this.cmdRemove.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			global::System.Windows.Forms.Control lstImgAndIcon = this.lstImgAndIcon;
			location = new global::System.Drawing.Point(3, 3);
			lstImgAndIcon.Location = location;
			this.lstImgAndIcon.Name = "lstImgAndIcon";
			global::System.Windows.Forms.Control lstImgAndIcon2 = this.lstImgAndIcon;
			size = new global::System.Drawing.Size(189, 225);
			lstImgAndIcon2.Size = size;
			this.lstImgAndIcon.TabIndex = 3;
			this.cmdOpen.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdOpen.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdOpen.Image = (global::System.Drawing.Image)resources.GetObject("cmdOpen.Image");
			this.cmdOpen.ImageAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			global::System.Windows.Forms.Control cmdOpen = this.cmdOpen;
			location = new global::System.Drawing.Point(195, 3);
			cmdOpen.Location = location;
			this.cmdOpen.Name = "cmdOpen";
			global::System.Windows.Forms.Control cmdOpen2 = this.cmdOpen;
			size = new global::System.Drawing.Size(27, 24);
			cmdOpen2.Size = size;
			this.cmdOpen.TabIndex = 8;
			this.cmdOpen.TabStop = false;
			this.cmdOpen.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			this.GroupBox1.Controls.Add(this.PictureBox1);
			this.GroupBox1.Controls.Add(this.Label1);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(195, 33);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(168, 195);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 9;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Khung hiển thị";
			this.PictureBox1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(18, 45);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(138, 117);
			pictureBox2.Size = size;
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.PictureBox1.TabIndex = 3;
			this.PictureBox1.TabStop = false;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(24, 90);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(123, 21);
			label2.Size = size;
			this.Label1.TabIndex = 4;
			this.Label1.Text = "Not Available";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.cmdClose.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdClose.Image = (global::System.Drawing.Image)resources.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(273, 243);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(79, 24);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 11;
			this.cmdClose.Text = "&Thoát";
			this.cmdOK.Enabled = false;
			this.cmdOK.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdOK.Image = (global::System.Drawing.Image)resources.GetObject("cmdOK.Image");
			this.cmdOK.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdOK = this.cmdOK;
			location = new global::System.Drawing.Point(6, 243);
			cmdOK.Location = location;
			this.cmdOK.Name = "cmdOK";
			global::System.Windows.Forms.Control cmdOK2 = this.cmdOK;
			size = new global::System.Drawing.Size(72, 23);
			cmdOK2.Size = size;
			this.cmdOK.TabIndex = 10;
			this.cmdOK.Text = "&Save";
			this.cmdOK.TextAlign = global::System.Drawing.ContentAlignment.MiddleRight;
			global::System.Windows.Forms.Control groupBox3 = this.GroupBox2;
			location = new global::System.Drawing.Point(3, 231);
			groupBox3.Location = location;
			this.GroupBox2.Name = "GroupBox2";
			global::System.Windows.Forms.Control groupBox4 = this.GroupBox2;
			size = new global::System.Drawing.Size(357, 3);
			groupBox4.Size = size;
			this.GroupBox2.TabIndex = 12;
			this.GroupBox2.TabStop = false;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(364, 278);
			this.ClientSize = size;
			this.Controls.Add(this.GroupBox2);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdOK);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.cmdOpen);
			this.Controls.Add(this.cmdRemove);
			this.Controls.Add(this.lstImgAndIcon);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.Name = "frm_addImgAndIcon";
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Thêm ảnh nền và Icon";
			this.GroupBox1.ResumeLayout(false);
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.ResumeLayout(false);
		}

		// Token: 0x0400006A RID: 106
		private global::System.ComponentModel.IContainer components;
	}
}
