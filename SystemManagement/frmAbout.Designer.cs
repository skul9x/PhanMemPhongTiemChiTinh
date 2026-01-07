namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000024 RID: 36
	public partial class frmAbout : global::System.Windows.Forms.Form
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x00037BC8 File Offset: 0x00035FC8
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

		// Token: 0x0600058A RID: 1418 RVA: 0x00037F4C File Offset: 0x0003634C
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frmAbout));
			this.LinkLabel1 = new global::System.Windows.Forms.LinkLabel();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.lblAbout = new global::System.Windows.Forms.Label();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.SuspendLayout();
			this.LinkLabel1.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.LinkLabel1.BackColor = global::System.Drawing.SystemColors.Control;
			this.LinkLabel1.Font = new global::System.Drawing.Font("Tahoma", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.LinkLabel1.ForeColor = global::System.Drawing.Color.FromArgb(64, 0, 0);
			this.LinkLabel1.LinkColor = global::System.Drawing.Color.FromArgb(0, 64, 0);
			global::System.Windows.Forms.Control linkLabel = this.LinkLabel1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(247, 244);
			linkLabel.Location = location;
			this.LinkLabel1.Name = "LinkLabel1";
			global::System.Windows.Forms.Control linkLabel2 = this.LinkLabel1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(207, 23);
			linkLabel2.Size = size;
			this.LinkLabel1.TabIndex = 0;
			this.LinkLabel1.TabStop = true;
			this.LinkLabel1.Text = "Email: Mabujin2003@yahoo.com";
			this.PictureBox1.BackColor = global::System.Drawing.SystemColors.Control;
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(3, 0);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(231, 339);
			pictureBox2.Size = size;
			this.PictureBox1.SizeMode = global::System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.PictureBox1.TabIndex = 1;
			this.PictureBox1.TabStop = false;
			this.lblAbout.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.lblAbout.BackColor = global::System.Drawing.SystemColors.Control;
			this.lblAbout.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.lblAbout.ForeColor = global::System.Drawing.Color.FromArgb(64, 0, 0);
			global::System.Windows.Forms.Control lblAbout = this.lblAbout;
			location = new global::System.Drawing.Point(241, 1);
			lblAbout.Location = location;
			this.lblAbout.Name = "lblAbout";
			global::System.Windows.Forms.Control lblAbout2 = this.lblAbout;
			size = new global::System.Drawing.Size(224, 27);
			lblAbout2.Size = size;
			this.lblAbout.TabIndex = 2;
			this.lblAbout.Text = "Tác giả : Đào Văn Cường          ";
			this.Label1.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.Label1.BackColor = global::System.Drawing.SystemColors.Control;
			this.Label1.BorderStyle = global::System.Windows.Forms.BorderStyle.Fixed3D;
			this.Label1.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Label1.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(241, 82);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(225, 240);
			label2.Size = size;
			this.Label1.TabIndex = 3;
			this.Label1.Text = "Phần mềm đã được bảo hộ quyền tác giả. Việc sao chép dưới bất cứ hình thức hoặc bằng bất kỳ phương tiện nào cũng là bất hợp pháp và phải chịu mức truy tố cao nhất trước pháp luật. ";
			this.Label2.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.Label2.BackColor = global::System.Drawing.SystemColors.Control;
			this.Label2.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 11.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Label2.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(241, 31);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(225, 48);
			label4.Size = size;
			this.Label2.TabIndex = 4;
			this.Label2.Text = "Company: EVNIT 16 Le Dai Hanh - Hai Ba Trung - Ha Noi";
			this.Label3.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.Label3.BackColor = global::System.Drawing.SystemColors.Control;
			this.Label3.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Label3.ForeColor = global::System.Drawing.Color.FromArgb(64, 0, 0);
			global::System.Windows.Forms.Control label5 = this.Label3;
			location = new global::System.Drawing.Point(247, 196);
			label5.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label6 = this.Label3;
			size = new global::System.Drawing.Size(210, 18);
			label6.Size = size;
			this.Label3.TabIndex = 5;
			this.Label3.Text = "Mobile: 0904648006";
			this.Label4.Anchor = global::System.Windows.Forms.AnchorStyles.None;
			this.Label4.BackColor = global::System.Drawing.SystemColors.Control;
			this.Label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 163);
			this.Label4.ForeColor = global::System.Drawing.Color.FromArgb(64, 0, 0);
			global::System.Windows.Forms.Control label7 = this.Label4;
			location = new global::System.Drawing.Point(247, 217);
			label7.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label8 = this.Label4;
			size = new global::System.Drawing.Size(210, 24);
			label8.Size = size;
			this.Label4.TabIndex = 8;
			this.Label4.Text = "Phone Number: (08)046442376";
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			this.BackColor = global::System.Drawing.SystemColors.Control;
			size = new global::System.Drawing.Size(471, 321);
			this.ClientSize = size;
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.lblAbout);
			this.Controls.Add(this.PictureBox1);
			this.Controls.Add(this.LinkLabel1);
			this.Controls.Add(this.Label1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.None;
			this.KeyPreview = true;
			this.Name = "frmAbout";
			this.ShowInTaskbar = false;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.ResumeLayout(false);
		}

		// Token: 0x04000275 RID: 629
		private global::System.ComponentModel.IContainer components;
	}
}
