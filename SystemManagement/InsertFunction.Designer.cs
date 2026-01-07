namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200002B RID: 43
	public partial class InsertFunction : global::System.Windows.Forms.Form
	{
		// Token: 0x06000970 RID: 2416 RVA: 0x0006A86C File Offset: 0x00068C6C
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

		// Token: 0x0600098B RID: 2443 RVA: 0x0006AB78 File Offset: 0x00068F78
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.InsertFunction));
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cmdGetFuntion = new global::System.Windows.Forms.Button();
			this.CboForms = new global::System.Windows.Forms.ComboBox();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.txtDllName = new global::System.Windows.Forms.TextBox();
			this.txtFunctionName = new global::System.Windows.Forms.TextBox();
			this.chkEnable = new global::System.Windows.Forms.CheckBox();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdSave = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.GroupBox1.SuspendLayout();
			this.SuspendLayout();
			this.GroupBox1.Controls.Add(this.cmdGetFuntion);
			this.GroupBox1.Controls.Add(this.CboForms);
			this.GroupBox1.Controls.Add(this.txtDesc);
			this.GroupBox1.Controls.Add(this.txtDllName);
			this.GroupBox1.Controls.Add(this.txtFunctionName);
			this.GroupBox1.Controls.Add(this.chkEnable);
			this.GroupBox1.Controls.Add(this.Label4);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(0, 0);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(542, 322);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 0;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin biểu mẫu";
			this.cmdGetFuntion.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdGetFuntion.Font = new global::System.Drawing.Font("Arial", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdGetFuntion.Image = (global::System.Drawing.Image)resources.GetObject("cmdGetFuntion.Image");
			global::System.Windows.Forms.Control cmdGetFuntion = this.cmdGetFuntion;
			location = new global::System.Drawing.Point(512, 57);
			cmdGetFuntion.Location = location;
			this.cmdGetFuntion.Name = "cmdGetFuntion";
			global::System.Windows.Forms.Control cmdGetFuntion2 = this.cmdGetFuntion;
			size = new global::System.Drawing.Size(24, 21);
			cmdGetFuntion2.Size = size;
			this.cmdGetFuntion.TabIndex = 1;
			this.cmdGetFuntion.TabStop = false;
			global::System.Windows.Forms.Control cboForms = this.CboForms;
			location = new global::System.Drawing.Point(108, 89);
			cboForms.Location = location;
			this.CboForms.Name = "CboForms";
			global::System.Windows.Forms.Control cboForms2 = this.CboForms;
			size = new global::System.Drawing.Size(398, 24);
			cboForms2.Size = size;
			this.CboForms.TabIndex = 2;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtDesc = this.txtDesc;
			location = new global::System.Drawing.Point(108, 119);
			txtDesc.Location = location;
			this.txtDesc.MaxLength = 1000;
			this.txtDesc.Multiline = true;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			global::System.Windows.Forms.Control txtDesc2 = this.txtDesc;
			size = new global::System.Drawing.Size(398, 159);
			txtDesc2.Size = size;
			this.txtDesc.TabIndex = 4;
			this.txtDllName.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtDllName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtDllName = this.txtDllName;
			location = new global::System.Drawing.Point(108, 56);
			txtDllName.Location = location;
			this.txtDllName.MaxLength = 100;
			this.txtDllName.Name = "txtDllName";
			global::System.Windows.Forms.Control txtDllName2 = this.txtDllName;
			size = new global::System.Drawing.Size(398, 22);
			txtDllName2.Size = size;
			this.txtDllName.TabIndex = 1;
			this.txtFunctionName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtFunctionName = this.txtFunctionName;
			location = new global::System.Drawing.Point(108, 24);
			txtFunctionName.Location = location;
			this.txtFunctionName.MaxLength = 150;
			this.txtFunctionName.Name = "txtFunctionName";
			global::System.Windows.Forms.Control txtFunctionName2 = this.txtFunctionName;
			size = new global::System.Drawing.Size(428, 22);
			txtFunctionName2.Size = size;
			this.txtFunctionName.TabIndex = 0;
			this.chkEnable.Checked = true;
			this.chkEnable.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.chkEnable.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control chkEnable = this.chkEnable;
			location = new global::System.Drawing.Point(108, 284);
			chkEnable.Location = location;
			this.chkEnable.Name = "chkEnable";
			global::System.Windows.Forms.Control chkEnable2 = this.chkEnable;
			size = new global::System.Drawing.Size(251, 32);
			chkEnable2.Size = size;
			this.chkEnable.TabIndex = 5;
			this.chkEnable.Text = "Kích hoạt ngay sau khi thêm";
			this.Label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label4;
			location = new global::System.Drawing.Point(5, 118);
			label.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label2 = this.Label4;
			size = new global::System.Drawing.Size(101, 16);
			label2.Size = size;
			this.Label4.TabIndex = 31;
			this.Label4.Text = "Mô tả thêm";
			this.Label4.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label3;
			location = new global::System.Drawing.Point(5, 94);
			label3.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label4 = this.Label3;
			size = new global::System.Drawing.Size(101, 16);
			label4.Size = size;
			this.Label3.TabIndex = 28;
			this.Label3.Text = "Tên Form";
			this.Label3.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label5 = this.Label2;
			location = new global::System.Drawing.Point(5, 60);
			label5.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label6 = this.Label2;
			size = new global::System.Drawing.Size(101, 16);
			label6.Size = size;
			this.Label2.TabIndex = 27;
			this.Label2.Text = "Tên DLL";
			this.Label2.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label7 = this.Label1;
			location = new global::System.Drawing.Point(5, 28);
			label7.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label8 = this.Label1;
			size = new global::System.Drawing.Size(101, 16);
			label8.Size = size;
			this.Label1.TabIndex = 24;
			this.Label1.Text = "Tên chức năng";
			this.Label1.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.cmdSave.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)resources.GetObject("cmdSave.Image");
			this.cmdSave.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdSave = this.cmdSave;
			location = new global::System.Drawing.Point(376, 328);
			cmdSave.Location = location;
			this.cmdSave.Name = "cmdSave";
			global::System.Windows.Forms.Control cmdSave2 = this.cmdSave;
			size = new global::System.Drawing.Size(80, 25);
			cmdSave2.Size = size;
			this.cmdSave.TabIndex = 6;
			this.cmdSave.Text = "&Ghi";
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdClose.Image = (global::System.Drawing.Image)resources.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(462, 328);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(80, 25);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 17;
			this.cmdClose.Text = "Th&oát";
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(550, 358);
			this.ClientSize = size;
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.cmdSave);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "InsertFunction";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Tag = "Thêm mới biểu mẫu";
			this.Text = "Thêm chức năng";
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			this.ResumeLayout(false);
		}

		// Token: 0x04000427 RID: 1063
		private global::System.ComponentModel.IContainer components;
	}
}
