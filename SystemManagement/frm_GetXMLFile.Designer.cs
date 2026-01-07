namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001A RID: 26
	public partial class frm_GetXMLFile : global::System.Windows.Forms.Form
	{
		// Token: 0x0600028B RID: 651 RVA: 0x0001CCE4 File Offset: 0x0001B0E4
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

		// Token: 0x060002A2 RID: 674 RVA: 0x0001CFA8 File Offset: 0x0001B3A8
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_GetXMLFile));
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cmdPath_file = new global::System.Windows.Forms.Button();
			this.txtFilePath = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdNext = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.ToolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			this.Panel1 = new global::System.Windows.Forms.Panel();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.GroupBox1.SuspendLayout();
			this.Panel1.SuspendLayout();
			this.SuspendLayout();
			this.GroupBox1.Controls.Add(this.cmdPath_file);
			this.GroupBox1.Controls.Add(this.txtFilePath);
			this.GroupBox1.Controls.Add(this.Label1);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(2, 59);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(345, 67);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 0;
			this.GroupBox1.TabStop = false;
			this.cmdPath_file.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdPath_file.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPath_file.Image = (global::System.Drawing.Image)resources.GetObject("cmdPath_file.Image");
			global::System.Windows.Forms.Control cmdPath_file = this.cmdPath_file;
			location = new global::System.Drawing.Point(309, 27);
			cmdPath_file.Location = location;
			this.cmdPath_file.Name = "cmdPath_file";
			global::System.Windows.Forms.Control cmdPath_file2 = this.cmdPath_file;
			size = new global::System.Drawing.Size(24, 22);
			cmdPath_file2.Size = size;
			this.cmdPath_file.TabIndex = 31;
			this.cmdPath_file.TabStop = false;
			this.ToolTip1.SetToolTip(this.cmdPath_file, "Click vào đây để hiện thư mục chứa file cấu hình XML cần nạp");
			this.txtFilePath.Enabled = false;
			this.txtFilePath.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtFilePath = this.txtFilePath;
			location = new global::System.Drawing.Point(81, 27);
			txtFilePath.Location = location;
			this.txtFilePath.Name = "txtFilePath";
			global::System.Windows.Forms.Control txtFilePath2 = this.txtFilePath;
			size = new global::System.Drawing.Size(228, 22);
			txtFilePath2.Size = size;
			this.txtFilePath.TabIndex = 1;
			this.txtFilePath.Text = "";
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(6, 30);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(75, 18);
			label2.Size = size;
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Đường dẫn";
			this.cmdNext.Enabled = false;
			this.cmdNext.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdNext = this.cmdNext;
			location = new global::System.Drawing.Point(99, 140);
			cmdNext.Location = location;
			this.cmdNext.Name = "cmdNext";
			global::System.Windows.Forms.Control cmdNext2 = this.cmdNext;
			size = new global::System.Drawing.Size(81, 23);
			cmdNext2.Size = size;
			this.cmdNext.TabIndex = 1;
			this.cmdNext.Text = "Tiếp tục";
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(195, 140);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(81, 23);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 2;
			this.cmdClose.Text = "Thoát";
			this.Panel1.BackColor = global::System.Drawing.Color.White;
			this.Panel1.Controls.Add(this.Label3);
			this.Panel1.Controls.Add(this.PictureBox1);
			this.Panel1.Controls.Add(this.Label2);
			global::System.Windows.Forms.Control panel = this.Panel1;
			location = new global::System.Drawing.Point(3, 1);
			panel.Location = location;
			this.Panel1.Name = "Panel1";
			global::System.Windows.Forms.Control panel2 = this.Panel1;
			size = new global::System.Drawing.Size(343, 61);
			panel2.Size = size;
			this.Panel1.TabIndex = 3;
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label3.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control label3 = this.Label3;
			location = new global::System.Drawing.Point(51, 33);
			label3.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label4 = this.Label3;
			size = new global::System.Drawing.Size(208, 19);
			label4.Size = size;
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Nhấn tiếp tục để Load cấu hình";
			this.PictureBox1.Image = (global::System.Drawing.Image)resources.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			location = new global::System.Drawing.Point(275, 5);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			size = new global::System.Drawing.Size(48, 47);
			pictureBox2.Size = size;
			this.PictureBox1.TabIndex = 1;
			this.PictureBox1.TabStop = false;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label2.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 64);
			global::System.Windows.Forms.Control label5 = this.Label2;
			location = new global::System.Drawing.Point(18, 8);
			label5.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label6 = this.Label2;
			size = new global::System.Drawing.Size(241, 23);
			label6.Size = size;
			this.Label2.TabIndex = 0;
			this.Label2.Text = "Mời bạn chọn file lưu cấu hình XML";
			this.AcceptButton = this.cmdNext;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(349, 172);
			this.ClientSize = size;
			this.Controls.Add(this.Panel1);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdNext);
			this.Controls.Add(this.GroupBox1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "frm_GetXMLFile";
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Nhập cấu hình hệ thống từ File XML";
			this.GroupBox1.ResumeLayout(false);
			this.Panel1.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		// Token: 0x04000111 RID: 273
		private global::System.ComponentModel.IContainer components;
	}
}
