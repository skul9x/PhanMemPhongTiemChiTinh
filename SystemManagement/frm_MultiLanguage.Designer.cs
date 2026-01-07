namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001E RID: 30
	public partial class frm_MultiLanguage : global::System.Windows.Forms.Form
	{
		// Token: 0x06000341 RID: 833 RVA: 0x00021BCC File Offset: 0x0001FFCC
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

		// Token: 0x0600035E RID: 862 RVA: 0x00021E00 File Offset: 0x00020200
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.Resources.ResourceManager resources = new global::System.Resources.ResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_MultiLanguage));
			this.cmdPath_file = new global::System.Windows.Forms.Button();
			this.txtFilePath = new global::System.Windows.Forms.TextBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.TreeView2 = new global::System.Windows.Forms.TreeView();
			this.cboFormList = new global::System.Windows.Forms.ComboBox();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.txtVn = new global::System.Windows.Forms.TextBox();
			this.txtEn = new global::System.Windows.Forms.TextBox();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.cmdSave = new global::System.Windows.Forms.Button();
			this.GroupBox2 = new global::System.Windows.Forms.GroupBox();
			this.SuspendLayout();
			this.cmdPath_file.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdPath_file.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdPath_file.Image = (global::System.Drawing.Image)resources.GetObject("cmdPath_file.Image");
			global::System.Windows.Forms.Control cmdPath_file = this.cmdPath_file;
			global::System.Drawing.Point location = new global::System.Drawing.Point(438, 9);
			cmdPath_file.Location = location;
			this.cmdPath_file.Name = "cmdPath_file";
			global::System.Windows.Forms.Control cmdPath_file2 = this.cmdPath_file;
			global::System.Drawing.Size size = new global::System.Drawing.Size(24, 22);
			cmdPath_file2.Size = size;
			this.cmdPath_file.TabIndex = 34;
			this.cmdPath_file.TabStop = false;
			this.txtFilePath.Enabled = false;
			this.txtFilePath.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtFilePath = this.txtFilePath;
			location = new global::System.Drawing.Point(132, 9);
			txtFilePath.Location = location;
			this.txtFilePath.Name = "txtFilePath";
			global::System.Windows.Forms.Control txtFilePath2 = this.txtFilePath;
			size = new global::System.Drawing.Size(303, 22);
			txtFilePath2.Size = size;
			this.txtFilePath.TabIndex = 33;
			this.txtFilePath.Text = "";
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(3, 12);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(126, 18);
			label2.Size = size;
			this.Label1.TabIndex = 32;
			this.Label1.Text = "Đường dẫn file DLL";
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label2;
			location = new global::System.Drawing.Point(3, 39);
			label3.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label4 = this.Label2;
			size = new global::System.Drawing.Size(126, 18);
			label4.Size = size;
			this.Label2.TabIndex = 35;
			this.Label2.Text = "Danh sách các Form";
			this.TreeView2.ImageIndex = -1;
			global::System.Windows.Forms.Control treeView = this.TreeView2;
			location = new global::System.Drawing.Point(3, 75);
			treeView.Location = location;
			this.TreeView2.Name = "TreeView2";
			this.TreeView2.SelectedImageIndex = -1;
			global::System.Windows.Forms.Control treeView2 = this.TreeView2;
			size = new global::System.Drawing.Size(252, 348);
			treeView2.Size = size;
			this.TreeView2.TabIndex = 36;
			global::System.Windows.Forms.Control cboFormList = this.cboFormList;
			location = new global::System.Drawing.Point(132, 36);
			cboFormList.Location = location;
			this.cboFormList.Name = "cboFormList";
			global::System.Windows.Forms.Control cboFormList2 = this.cboFormList;
			size = new global::System.Drawing.Size(330, 21);
			cboFormList2.Size = size;
			this.cboFormList.TabIndex = 37;
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(3, 63);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(477, 3);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 38;
			this.GroupBox1.TabStop = false;
			global::System.Windows.Forms.Control label5 = this.Label3;
			location = new global::System.Drawing.Point(261, 87);
			label5.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label6 = this.Label3;
			size = new global::System.Drawing.Size(63, 18);
			label6.Size = size;
			this.Label3.TabIndex = 39;
			this.Label3.Text = "Tiếng Việt";
			global::System.Windows.Forms.Control label7 = this.Label4;
			location = new global::System.Drawing.Point(261, 180);
			label7.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label8 = this.Label4;
			size = new global::System.Drawing.Size(63, 18);
			label8.Size = size;
			this.Label4.TabIndex = 40;
			this.Label4.Text = "Tiếng Anh";
			global::System.Windows.Forms.Control txtVn = this.txtVn;
			location = new global::System.Drawing.Point(261, 108);
			txtVn.Location = location;
			this.txtVn.Multiline = true;
			this.txtVn.Name = "txtVn";
			this.txtVn.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			global::System.Windows.Forms.Control txtVn2 = this.txtVn;
			size = new global::System.Drawing.Size(219, 63);
			txtVn2.Size = size;
			this.txtVn.TabIndex = 41;
			this.txtVn.Text = "";
			global::System.Windows.Forms.Control txtEn = this.txtEn;
			location = new global::System.Drawing.Point(261, 201);
			txtEn.Location = location;
			this.txtEn.Multiline = true;
			this.txtEn.Name = "txtEn";
			this.txtEn.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			global::System.Windows.Forms.Control txtEn2 = this.txtEn;
			size = new global::System.Drawing.Size(219, 63);
			txtEn2.Size = size;
			this.txtEn.TabIndex = 42;
			this.txtEn.Text = "";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdClose.Image = (global::System.Drawing.Image)resources.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(393, 390);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(87, 25);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 44;
			this.cmdClose.Text = "Th&oát";
			this.cmdSave.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)resources.GetObject("cmdSave.Image");
			this.cmdSave.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdSave = this.cmdSave;
			location = new global::System.Drawing.Point(300, 390);
			cmdSave.Location = location;
			this.cmdSave.Name = "cmdSave";
			global::System.Windows.Forms.Control cmdSave2 = this.cmdSave;
			size = new global::System.Drawing.Size(87, 25);
			cmdSave2.Size = size;
			this.cmdSave.TabIndex = 43;
			this.cmdSave.Text = "Ghi";
			global::System.Windows.Forms.Control groupBox3 = this.GroupBox2;
			location = new global::System.Drawing.Point(258, 375);
			groupBox3.Location = location;
			this.GroupBox2.Name = "GroupBox2";
			global::System.Windows.Forms.Control groupBox4 = this.GroupBox2;
			size = new global::System.Drawing.Size(225, 3);
			groupBox4.Size = size;
			this.GroupBox2.TabIndex = 45;
			this.GroupBox2.TabStop = false;
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(484, 426);
			this.ClientSize = size;
			this.Controls.Add(this.GroupBox2);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdSave);
			this.Controls.Add(this.txtEn);
			this.Controls.Add(this.txtVn);
			this.Controls.Add(this.Label4);
			this.Controls.Add(this.Label3);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.cboFormList);
			this.Controls.Add(this.TreeView2);
			this.Controls.Add(this.Label2);
			this.Controls.Add(this.cmdPath_file);
			this.Controls.Add(this.txtFilePath);
			this.Controls.Add(this.Label1);
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.Name = "frm_MultiLanguage";
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Khai báo ngôn ngữ cho các Control hiển thị trên Form";
			this.ResumeLayout(false);
		}

		// Token: 0x0400015C RID: 348
		private global::System.ComponentModel.IContainer components;
	}
}
