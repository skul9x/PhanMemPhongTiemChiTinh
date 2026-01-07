namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000016 RID: 22
	public partial class frm_AddParameter : global::System.Windows.Forms.Form
	{
		// Token: 0x0600012E RID: 302 RVA: 0x0000DB18 File Offset: 0x0000BF18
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

		// Token: 0x06000147 RID: 327 RVA: 0x0000DD58 File Offset: 0x0000C158
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			global::System.ComponentModel.ComponentResourceManager resources = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VietBaIT.HISLink.SystemManagement.frm_AddParameter));
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.cboParamType = new global::System.Windows.Forms.ComboBox();
			this.txtDesc = new global::System.Windows.Forms.TextBox();
			this.txtParamValue = new global::System.Windows.Forms.TextBox();
			this.txtParamName = new global::System.Windows.Forms.TextBox();
			this.Label4 = new global::System.Windows.Forms.Label();
			this.Label3 = new global::System.Windows.Forms.Label();
			this.Label2 = new global::System.Windows.Forms.Label();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdSave = new global::System.Windows.Forms.Button();
			this.txt_ID = new global::System.Windows.Forms.TextBox();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.GroupBox1.SuspendLayout();
			this.SuspendLayout();
			this.GroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			this.GroupBox1.Controls.Add(this.cboParamType);
			this.GroupBox1.Controls.Add(this.txtDesc);
			this.GroupBox1.Controls.Add(this.txtParamValue);
			this.GroupBox1.Controls.Add(this.txtParamName);
			this.GroupBox1.Controls.Add(this.Label4);
			this.GroupBox1.Controls.Add(this.Label3);
			this.GroupBox1.Controls.Add(this.Label2);
			this.GroupBox1.Controls.Add(this.Label1);
			this.GroupBox1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(3, 3);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(384, 214);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 0;
			this.GroupBox1.TabStop = false;
			this.GroupBox1.Text = "Thông tin tham số";
			this.cboParamType.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cboParamType.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cboParamType.Items.AddRange(new object[]
			{
				"bigint",
				"boolean",
				"char",
				"datetime",
				"decimal",
				"float",
				"int",
				"money",
				"numeric",
				"nvarchar",
				"real",
				"smallint"
			});
			global::System.Windows.Forms.Control cboParamType = this.cboParamType;
			location = new global::System.Drawing.Point(117, 115);
			cboParamType.Location = location;
			this.cboParamType.Name = "cboParamType";
			global::System.Windows.Forms.Control cboParamType2 = this.cboParamType;
			size = new global::System.Drawing.Size(261, 24);
			cboParamType2.Size = size;
			this.cboParamType.TabIndex = 2;
			this.txtDesc.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtDesc = this.txtDesc;
			location = new global::System.Drawing.Point(117, 145);
			txtDesc.Location = location;
			this.txtDesc.Multiline = true;
			this.txtDesc.Name = "txtDesc";
			this.txtDesc.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			global::System.Windows.Forms.Control txtDesc2 = this.txtDesc;
			size = new global::System.Drawing.Size(261, 60);
			txtDesc2.Size = size;
			this.txtDesc.TabIndex = 3;
			this.txtParamValue.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtParamValue = this.txtParamValue;
			location = new global::System.Drawing.Point(117, 51);
			txtParamValue.Location = location;
			this.txtParamValue.MaxLength = 300;
			this.txtParamValue.Multiline = true;
			this.txtParamValue.Name = "txtParamValue";
			this.txtParamValue.ScrollBars = global::System.Windows.Forms.ScrollBars.Vertical;
			global::System.Windows.Forms.Control txtParamValue2 = this.txtParamValue;
			size = new global::System.Drawing.Size(261, 58);
			txtParamValue2.Size = size;
			this.txtParamValue.TabIndex = 1;
			this.txtParamName.CharacterCasing = global::System.Windows.Forms.CharacterCasing.Upper;
			this.txtParamName.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txtParamName = this.txtParamName;
			location = new global::System.Drawing.Point(117, 24);
			txtParamName.Location = location;
			this.txtParamName.Name = "txtParamName";
			global::System.Windows.Forms.Control txtParamName2 = this.txtParamName;
			size = new global::System.Drawing.Size(261, 22);
			txtParamName2.Size = size;
			this.txtParamName.TabIndex = 0;
			this.Label4.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label4;
			location = new global::System.Drawing.Point(12, 145);
			label.Location = location;
			this.Label4.Name = "Label4";
			global::System.Windows.Forms.Control label2 = this.Label4;
			size = new global::System.Drawing.Size(100, 23);
			label2.Size = size;
			this.Label4.TabIndex = 3;
			this.Label4.Text = "Diễn giải";
			this.Label3.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label3 = this.Label3;
			location = new global::System.Drawing.Point(12, 118);
			label3.Location = location;
			this.Label3.Name = "Label3";
			global::System.Windows.Forms.Control label4 = this.Label3;
			size = new global::System.Drawing.Size(100, 23);
			label4.Size = size;
			this.Label3.TabIndex = 2;
			this.Label3.Text = "Kiểu dữ liệu";
			this.Label2.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label5 = this.Label2;
			location = new global::System.Drawing.Point(12, 51);
			label5.Location = location;
			this.Label2.Name = "Label2";
			global::System.Windows.Forms.Control label6 = this.Label2;
			size = new global::System.Drawing.Size(100, 23);
			label6.Size = size;
			this.Label2.TabIndex = 1;
			this.Label2.Text = "Giá trị tham số";
			this.Label1.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label7 = this.Label1;
			location = new global::System.Drawing.Point(12, 24);
			label7.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label8 = this.Label1;
			size = new global::System.Drawing.Size(100, 23);
			label8.Size = size;
			this.Label1.TabIndex = 0;
			this.Label1.Text = "Tên tham số";
			this.cmdSave.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdSave.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdSave.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.cmdSave.Image = (global::System.Drawing.Image)resources.GetObject("cmdSave.Image");
			this.cmdSave.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdSave = this.cmdSave;
			location = new global::System.Drawing.Point(201, 226);
			cmdSave.Location = location;
			this.cmdSave.Name = "cmdSave";
			global::System.Windows.Forms.Control cmdSave2 = this.cmdSave;
			size = new global::System.Drawing.Size(87, 25);
			cmdSave2.Size = size;
			this.cmdSave.TabIndex = 4;
			this.cmdSave.Text = "Ghi";
			this.txt_ID.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control txt_ID = this.txt_ID;
			location = new global::System.Drawing.Point(24, 207);
			txt_ID.Location = location;
			this.txt_ID.Name = "txt_ID";
			global::System.Windows.Forms.Control txt_ID2 = this.txt_ID;
			size = new global::System.Drawing.Size(3, 20);
			txt_ID2.Size = size;
			this.txt_ID.TabIndex = 6;
			this.txt_ID.Visible = false;
			this.cmdClose.Anchor = (global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right);
			this.cmdClose.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cmdClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.cmdClose.Image = (global::System.Drawing.Image)resources.GetObject("cmdClose.Image");
			this.cmdClose.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(294, 226);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(87, 25);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 16;
			this.cmdClose.Text = "Th&oát";
			size = new global::System.Drawing.Size(5, 13);
			this.AutoScaleBaseSize = size;
			size = new global::System.Drawing.Size(390, 258);
			this.ClientSize = size;
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.txt_ID);
			this.Controls.Add(this.cmdSave);
			this.Controls.Add(this.GroupBox1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Icon = (global::System.Drawing.Icon)resources.GetObject("$this.Icon");
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.Name = "frm_AddParameter";
			this.ShowInTaskbar = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Tham số hệ thống";
			this.GroupBox1.ResumeLayout(false);
			this.GroupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x04000079 RID: 121
		private global::System.ComponentModel.IContainer components;
	}
}
