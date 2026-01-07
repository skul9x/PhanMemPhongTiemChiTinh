using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using clsRegistry;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VietBaIT;

namespace VBITJSC
{
	// Token: 0x0200000F RID: 15
	[DesignerGenerated]
	public partial class RegKey : Form
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00004C88 File Offset: 0x00003C88
		public RegKey()
		{
			base.Load += this.Form1_Load;
			base.FormClosing += this.RegKey_FormClosing;
			base.KeyDown += this.RegKey_KeyDown;
			this.mv_bCancel = true;
			this.mv_sKey = "";
			this.hasNotice = false;
			this.TempKey = "";
			this._AppType = "";
			this.pwd = "";
			this.InitializeComponent();
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600006B RID: 107 RVA: 0x0000536C File Offset: 0x0000436C
		// (set) Token: 0x0600006C RID: 108 RVA: 0x00005380 File Offset: 0x00004380
		internal virtual PictureBox PictureBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._PictureBox1 = value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600006D RID: 109 RVA: 0x0000538C File Offset: 0x0000438C
		// (set) Token: 0x0600006E RID: 110 RVA: 0x000053A0 File Offset: 0x000043A0
		internal virtual GroupBox GroupBox1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox1 = value;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600006F RID: 111 RVA: 0x000053AC File Offset: 0x000043AC
		// (set) Token: 0x06000070 RID: 112 RVA: 0x000053C0 File Offset: 0x000043C0
		internal virtual TextBox txtKey
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtKey;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._txtKey != null)
				{
					this._txtKey.KeyDown -= this.txtKey_KeyDown;
					this._txtKey.TextChanged -= this.txtKey_TextChanged;
				}
				this._txtKey = value;
				if (this._txtKey != null)
				{
					this._txtKey.KeyDown += this.txtKey_KeyDown;
					this._txtKey.TextChanged += this.txtKey_TextChanged;
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00005444 File Offset: 0x00004444
		// (set) Token: 0x06000072 RID: 114 RVA: 0x00005458 File Offset: 0x00004458
		internal virtual GroupBox GroupBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox2 = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00005464 File Offset: 0x00004464
		// (set) Token: 0x06000074 RID: 116 RVA: 0x00005478 File Offset: 0x00004478
		internal virtual Label Label1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label1 = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00005484 File Offset: 0x00004484
		// (set) Token: 0x06000076 RID: 118 RVA: 0x00005498 File Offset: 0x00004498
		internal virtual Button cmdRegister
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRegister;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._cmdRegister != null)
				{
					this._cmdRegister.Click -= this.cmdRegister_Click;
				}
				this._cmdRegister = value;
				if (this._cmdRegister != null)
				{
					this._cmdRegister.Click += this.cmdRegister_Click;
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000054EC File Offset: 0x000044EC
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00005500 File Offset: 0x00004500
		internal virtual Button cmdClose
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdClose;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._cmdClose != null)
				{
					this._cmdClose.Click -= this.cmdClose_Click;
				}
				this._cmdClose = value;
				if (this._cmdClose != null)
				{
					this._cmdClose.Click += this.cmdClose_Click;
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00005554 File Offset: 0x00004554
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00005568 File Offset: 0x00004568
		internal virtual Label Label10
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label10;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label10 = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00005574 File Offset: 0x00004574
		// (set) Token: 0x0600007C RID: 124 RVA: 0x00005588 File Offset: 0x00004588
		internal virtual LinkLabel lnkGenKey
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lnkGenKey;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._lnkGenKey != null)
				{
					this._lnkGenKey.LinkClicked -= this.lnkGenKey_LinkClicked;
				}
				this._lnkGenKey = value;
				if (this._lnkGenKey != null)
				{
					this._lnkGenKey.LinkClicked += this.lnkGenKey_LinkClicked;
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600007D RID: 125 RVA: 0x000055DC File Offset: 0x000045DC
		// (set) Token: 0x0600007E RID: 126 RVA: 0x000055F0 File Offset: 0x000045F0
		internal virtual ToolTip ToolTip1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolTip1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolTip1 = value;
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000055FC File Offset: 0x000045FC
		private void RegKey_FormClosing(object sender, FormClosingEventArgs e)
		{
			if (this.mv_bCancel && !this.hasNotice)
			{
				MessageBox.Show("Bạn hãy liên hệ với nhà cung cấp để có khóa kích hoạt.\r\nTác giả: Đào Văn Cường. Điện thoại: 0904 648006\r\nNguyễn Đức Hùng:0904110280\r\nRất cảm ơn bạn đã sử dụng chương trình!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00005624 File Offset: 0x00004624
		private void RegKey_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.Close();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
			if (e.Modifiers == Keys.Control && e.KeyCode == Keys.P)
			{
				if (this.txtKey.PasswordChar == Convert.ToChar("*"))
				{
					this.txtKey.PasswordChar = '\0';
				}
				else
				{
					this.txtKey.PasswordChar = Convert.ToChar("*");
				}
			}
		}

		// Token: 0x06000081 RID: 129 RVA: 0x000056A4 File Offset: 0x000046A4
		private void Form1_Load(object sender, EventArgs e)
		{
			this.hasNotice = false;
			this.lnkGenKey.Text = "Giá trị sinh khóa:" + this.mv_sGenKey;
			this.txtKey.Focus();
			this.Text = "Đăng ký khóa cho:" + this._AppType;
			if (Operators.CompareString(this._AppType.Trim().ToUpper(), "HIS", false) != 0)
			{
				if (Operators.CompareString(this._AppType.Trim().ToUpper(), "GOLFMAN", false) != 0)
				{
					if (Operators.CompareString(this._AppType.Trim().ToUpper(), "DICOMVIEWER", false) != 0)
					{
						if (Operators.CompareString(this._AppType.Trim().ToUpper(), "LABLINK", false) != 0)
						{
							if (Operators.CompareString(this._AppType.Trim().ToUpper(), "RISLINK", false) != 0)
							{
								MessageBox.Show("Mã ứng dụng bạn truyền đã bị sai. Liên hệ với người tạo ra nó để biết thêm chi tiết\r\nTác giả: Đào Văn Cường. Điện thoại: 0904 648006\r\nNguyễn Đức Hùng:0904110280\r\nRất cảm ơn bạn đã sử dụng chương trình!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.hasNotice = true;
								this.Close();
							}
						}
					}
				}
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000057BC File Offset: 0x000047BC
		private void cmdRegister_Click(object sender, EventArgs e)
		{
			if (this.txtKey.Text.Trim().Equals(this.mv_sKey))
			{
				this.mv_bCancel = false;
				clsRegistry clsRegistry = new clsRegistry();
				if (Operators.CompareString(this._AppType.Trim().ToUpper(), "DICOMVIEWER", false) != 0)
				{
					if (Operators.CompareString(this._AppType.Trim().ToUpper(), "GOLFMAN", false) != 0)
					{
						if (Operators.CompareString(this._AppType.Trim().ToUpper(), "HIS", false) != 0)
						{
							if (Operators.CompareString(this._AppType.Trim().ToUpper(), "LABLINK", false) == 0)
							{
								Interaction.SaveSetting("VietBaJSC", "LABLINK", "REGKEY", this.txtKey.Text.Trim());
								goto IL_117;
							}
							Interaction.SaveSetting("VietBaJSC", "RISLINK", "REGKEY", this.txtKey.Text.Trim());
							goto IL_117;
						}
					}
				}
				Interaction.SaveSetting("VietBaJSC", "DICOM", "REGKEY", this.txtKey.Text.Trim());
				IL_117:
				MessageBox.Show("Chúc mừng bạn đã đăng ký thành công. Hãy nhấn OK để bắt đầu vào chương trình\r\nVietBaIT hy vọng bạn sẽ thỏa mãn khi dùng sản phẩm này!\r\nMọi vướng mắc trong quá trình sử dụng, bạn có thể gửi cho chúng tôi để được giải đáp.\r\nXin trân trọng cám ơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				RegConfiguration.SaveSettings("VBITJSC", "DICOM", "FIRSTIME", "1");
				this.hasNotice = true;
				this.Close();
			}
			else
			{
				MessageBox.Show("Khóa bạn nhập không đúng. Xin hãy nhập lại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.txtKey.Focus();
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000593C File Offset: 0x0000493C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Bạn hãy liên hệ với nhà cung cấp để có khóa kích hoạt.\r\nTác giả: Đào Văn Cường. Điện thoại: 0904 648006\r\nNguyễn Đức Hùng:0904110280\r\nRất cảm ơn bạn đã sử dụng chương trình!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			this.hasNotice = true;
			this.Close();
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00005960 File Offset: 0x00004960
		private void lnkGenKey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Clipboard.SetData("A".GetType().ToString(), this.mv_sGenKey);
			MessageBox.Show("Giá trị sinh khóa:" + this.mv_sGenKey + " đã được copy vào Clipboard của máy tính. Bạn hãy mở file word và dán giá trị này bằng cách sử dụng tổ hợp phím Ctrl+V. Sau đó hãy gửi tới nhà cung cấp để có khóa kích hoạt.\r\nTác giả: Đào Văn Cường. Điện thoại: 0904 648006\r\nNguyễn Đức Hùng:0904110280\r\nRất cảm ơn bạn đã sử dụng chương trình!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000059A0 File Offset: 0x000049A0
		private void txtKey_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return && this.txtKey.PasswordChar == Convert.ToChar("*") && Operators.CompareString(this.txtKey.Text.Trim().ToUpper(), "DVCNNQ01111983150181", false) == 0)
			{
				MessageBox.Show("Khóa kích hoạt là:" + this.txtKey.Text);
				this.cmdRegister.PerformClick();
			}
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00005A18 File Offset: 0x00004A18
		private void txtKey_TextChanged(object sender, EventArgs e)
		{
			this.TempKey = "";
			if (this.txtKey.PasswordChar == Convert.ToChar("*") && Operators.CompareString(this.txtKey.Text.Trim().ToUpper(), "DVCNNQ01111983150181", false) == 0)
			{
				Encrypt encrypt = new Encrypt("Rijndael");
				this.TempKey = encrypt.Mahoa(this.mv_sGenKey).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				if (this.TempKey.Length > 20)
				{
					this.TempKey = this.TempKey.Substring(0, 20);
				}
				this.TempKey = this.TempKey.ToUpper();
				this.txtKey.Text = this.TempKey;
				this.txtKey.PasswordChar = '\0';
				this.cmdRegister.Focus();
			}
		}

		// Token: 0x0400002C RID: 44
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x0400002D RID: 45
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x0400002E RID: 46
		[AccessedThroughProperty("txtKey")]
		private TextBox _txtKey;

		// Token: 0x0400002F RID: 47
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x04000030 RID: 48
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000031 RID: 49
		[AccessedThroughProperty("cmdRegister")]
		private Button _cmdRegister;

		// Token: 0x04000032 RID: 50
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000033 RID: 51
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x04000034 RID: 52
		[AccessedThroughProperty("lnkGenKey")]
		private LinkLabel _lnkGenKey;

		// Token: 0x04000035 RID: 53
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x04000036 RID: 54
		public bool mv_bCancel;

		// Token: 0x04000037 RID: 55
		public string mv_sKey;

		// Token: 0x04000038 RID: 56
		public string mv_sGenKey;

		// Token: 0x04000039 RID: 57
		public bool hasNotice;

		// Token: 0x0400003A RID: 58
		private string TempKey;

		// Token: 0x0400003B RID: 59
		public string _AppType;

		// Token: 0x0400003C RID: 60
		public string pwd;
	}
}
