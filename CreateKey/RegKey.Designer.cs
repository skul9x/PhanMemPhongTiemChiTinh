namespace VBITJSC
{
	// Token: 0x0200000F RID: 15
	[global::Microsoft.VisualBasic.CompilerServices.DesignerGenerated]
	public partial class RegKey : global::System.Windows.Forms.Form
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00004D14 File Offset: 0x00003D14
		[global::System.Diagnostics.DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.components != null)
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004D34 File Offset: 0x00003D34
		[global::System.Diagnostics.DebuggerStepThrough]
		private void InitializeComponent()
		{
			this.components = new global::System.ComponentModel.Container();
			global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::VBITJSC.RegKey));
			this.PictureBox1 = new global::System.Windows.Forms.PictureBox();
			this.GroupBox1 = new global::System.Windows.Forms.GroupBox();
			this.txtKey = new global::System.Windows.Forms.TextBox();
			this.GroupBox2 = new global::System.Windows.Forms.GroupBox();
			this.Label1 = new global::System.Windows.Forms.Label();
			this.cmdRegister = new global::System.Windows.Forms.Button();
			this.cmdClose = new global::System.Windows.Forms.Button();
			this.Label10 = new global::System.Windows.Forms.Label();
			this.lnkGenKey = new global::System.Windows.Forms.LinkLabel();
			this.ToolTip1 = new global::System.Windows.Forms.ToolTip(this.components);
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).BeginInit();
			this.SuspendLayout();
			this.PictureBox1.Image = (global::System.Drawing.Image)componentResourceManager.GetObject("PictureBox1.Image");
			global::System.Windows.Forms.Control pictureBox = this.PictureBox1;
			global::System.Drawing.Point location = new global::System.Drawing.Point(9, 12);
			pictureBox.Location = location;
			this.PictureBox1.Name = "PictureBox1";
			global::System.Windows.Forms.Control pictureBox2 = this.PictureBox1;
			global::System.Drawing.Size size = new global::System.Drawing.Size(53, 54);
			pictureBox2.Size = size;
			this.PictureBox1.TabIndex = 0;
			this.PictureBox1.TabStop = false;
			this.GroupBox1.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control groupBox = this.GroupBox1;
			location = new global::System.Drawing.Point(2, 80);
			groupBox.Location = location;
			this.GroupBox1.Name = "GroupBox1";
			global::System.Windows.Forms.Control groupBox2 = this.GroupBox1;
			size = new global::System.Drawing.Size(396, 2);
			groupBox2.Size = size;
			this.GroupBox1.TabIndex = 1;
			this.GroupBox1.TabStop = false;
			this.txtKey.BackColor = global::System.Drawing.Color.WhiteSmoke;
			global::System.Windows.Forms.Control txtKey = this.txtKey;
			location = new global::System.Drawing.Point(66, 110);
			txtKey.Location = location;
			this.txtKey.MaxLength = 32;
			this.txtKey.Name = "txtKey";
			global::System.Windows.Forms.Control txtKey2 = this.txtKey;
			size = new global::System.Drawing.Size(293, 20);
			txtKey2.Size = size;
			this.txtKey.TabIndex = 0;
			this.txtKey.TextAlign = global::System.Windows.Forms.HorizontalAlignment.Center;
			this.GroupBox2.Anchor = (global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right);
			global::System.Windows.Forms.Control groupBox3 = this.GroupBox2;
			location = new global::System.Drawing.Point(2, 162);
			groupBox3.Location = location;
			this.GroupBox2.Name = "GroupBox2";
			global::System.Windows.Forms.Control groupBox4 = this.GroupBox2;
			size = new global::System.Drawing.Size(396, 2);
			groupBox4.Size = size;
			this.GroupBox2.TabIndex = 194;
			this.GroupBox2.TabStop = false;
			this.Label1.AutoSize = true;
			this.Label1.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control label = this.Label1;
			location = new global::System.Drawing.Point(6, 113);
			label.Location = location;
			this.Label1.Name = "Label1";
			global::System.Windows.Forms.Control label2 = this.Label1;
			size = new global::System.Drawing.Size(42, 14);
			label2.Size = size;
			this.Label1.TabIndex = 195;
			this.Label1.Text = "Giá trị:";
			this.cmdRegister.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdRegister = this.cmdRegister;
			location = new global::System.Drawing.Point(94, 181);
			cmdRegister.Location = location;
			this.cmdRegister.Name = "cmdRegister";
			global::System.Windows.Forms.Control cmdRegister2 = this.cmdRegister;
			size = new global::System.Drawing.Size(90, 30);
			cmdRegister2.Size = size;
			this.cmdRegister.TabIndex = 1;
			this.cmdRegister.Text = "Đăng &ký";
			this.cmdRegister.UseVisualStyleBackColor = true;
			this.cmdClose.Font = new global::System.Drawing.Font("Arial", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			global::System.Windows.Forms.Control cmdClose = this.cmdClose;
			location = new global::System.Drawing.Point(198, 181);
			cmdClose.Location = location;
			this.cmdClose.Name = "cmdClose";
			global::System.Windows.Forms.Control cmdClose2 = this.cmdClose;
			size = new global::System.Drawing.Size(90, 30);
			cmdClose2.Size = size;
			this.cmdClose.TabIndex = 3;
			this.cmdClose.Text = "&Thoát";
			this.cmdClose.UseVisualStyleBackColor = true;
			this.Label10.Font = new global::System.Drawing.Font("Arial", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.Label10.ForeColor = global::System.Drawing.Color.FromArgb(64, 0, 0);
			global::System.Windows.Forms.Control label3 = this.Label10;
			location = new global::System.Drawing.Point(75, 6);
			label3.Location = location;
			this.Label10.Name = "Label10";
			global::System.Windows.Forms.Control label4 = this.Label10;
			size = new global::System.Drawing.Size(323, 71);
			label4.Size = size;
			this.Label10.TabIndex = 193;
			this.Label10.Text = "Đây là lần đầu tiên bạn sử dụng chương trình nên Bạn phải nhập khóa kích hoạt. Bạn hãy nhập khóa mà nhà cung cấp đã đưa kèm theo sản phẩm khi bán";
			this.lnkGenKey.AutoSize = true;
			global::System.Windows.Forms.Control lnkGenKey = this.lnkGenKey;
			location = new global::System.Drawing.Point(63, 133);
			lnkGenKey.Location = location;
			this.lnkGenKey.Name = "lnkGenKey";
			global::System.Windows.Forms.Control lnkGenKey2 = this.lnkGenKey;
			size = new global::System.Drawing.Size(0, 13);
			lnkGenKey2.Size = size;
			this.lnkGenKey.TabIndex = 196;
			this.ToolTip1.SetToolTip(this.lnkGenKey, "Nhấn vào đây để copy Giá trị sinh khóa gửi tới nhà cung cấp...");
			this.AcceptButton = this.cmdRegister;
			global::System.Drawing.SizeF autoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			this.AutoScaleDimensions = autoScaleDimensions;
			this.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			size = new global::System.Drawing.Size(400, 229);
			this.ClientSize = size;
			this.Controls.Add(this.lnkGenKey);
			this.Controls.Add(this.cmdClose);
			this.Controls.Add(this.cmdRegister);
			this.Controls.Add(this.Label1);
			this.Controls.Add(this.GroupBox2);
			this.Controls.Add(this.Label10);
			this.Controls.Add(this.txtKey);
			this.Controls.Add(this.GroupBox1);
			this.Controls.Add(this.PictureBox1);
			this.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.KeyPreview = true;
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "RegKey";
			this.ShowIcon = false;
			this.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
			this.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Đăng ký khóa cho ứng dụng";
			((global::System.ComponentModel.ISupportInitialize)this.PictureBox1).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		// Token: 0x0400002B RID: 43
		private global::System.ComponentModel.IContainer components;
	}
}
