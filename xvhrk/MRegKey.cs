using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using AppType;
using CmLibs;
using Microsoft.VisualBasic.CompilerServices;
using xvect;

namespace xvhrk
{
	// Token: 0x02000013 RID: 19
	[DesignerGenerated]
	public partial class MRegKey : Form
	{
		// Token: 0x060000DF RID: 223 RVA: 0x000131CC File Offset: 0x000115CC
		public MRegKey()
		{
			base.Load += this.Form1_Load;
			base.FormClosing += this.MRegKey_FormClosing;
			base.KeyDown += this.MRegKey_KeyDown;
			MRegKey.__ENCAddToList(this);
			this.mv_bCancel = true;
			this.mv_sKey = "";
			this.hasNotice = false;
			this.TempKey = "";
			this._AppType = "";
			this.pwd = "";
			this.loopNum = 1;
			this.sv_oEncrypt = new Encrypt("Rijndael");
			this._AppName = AppEnum.AppName.XFILM;
			this.blnRaiseEvent = true;
			this.InitializeComponent();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00013290 File Offset: 0x00011690
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = MRegKey.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = MRegKey.__ENCList.Count == MRegKey.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = MRegKey.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = MRegKey.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									MRegKey.__ENCList[num] = MRegKey.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						MRegKey.__ENCList.RemoveRange(num, MRegKey.__ENCList.Count - num);
						MRegKey.__ENCList.Capacity = MRegKey.__ENCList.Count;
					}
					MRegKey.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x000143EC File Offset: 0x000127EC
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00014404 File Offset: 0x00012804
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

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00014410 File Offset: 0x00012810
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00014428 File Offset: 0x00012828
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00014434 File Offset: 0x00012834
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x0001444C File Offset: 0x0001284C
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
				EventHandler value2 = new EventHandler(this.txtKey_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.txtKey_KeyDown);
				bool flag = this._txtKey != null;
				if (flag)
				{
					this._txtKey.TextChanged -= value2;
					this._txtKey.KeyDown -= value3;
				}
				this._txtKey = value;
				flag = (this._txtKey != null);
				if (flag)
				{
					this._txtKey.TextChanged += value2;
					this._txtKey.KeyDown += value3;
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000144D4 File Offset: 0x000128D4
		// (set) Token: 0x060000EA RID: 234 RVA: 0x000144EC File Offset: 0x000128EC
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

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000EB RID: 235 RVA: 0x000144F8 File Offset: 0x000128F8
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00014510 File Offset: 0x00012910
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

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0001451C File Offset: 0x0001291C
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00014534 File Offset: 0x00012934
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
				EventHandler value2 = new EventHandler(this.cmdRegister_Click);
				bool flag = this._cmdRegister != null;
				if (flag)
				{
					this._cmdRegister.Click -= value2;
				}
				this._cmdRegister = value;
				flag = (this._cmdRegister != null);
				if (flag)
				{
					this._cmdRegister.Click += value2;
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00014594 File Offset: 0x00012994
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x000145AC File Offset: 0x000129AC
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
				EventHandler value2 = new EventHandler(this.cmdClose_Click);
				bool flag = this._cmdClose != null;
				if (flag)
				{
					this._cmdClose.Click -= value2;
				}
				this._cmdClose = value;
				flag = (this._cmdClose != null);
				if (flag)
				{
					this._cmdClose.Click += value2;
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0001460C File Offset: 0x00012A0C
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00014624 File Offset: 0x00012A24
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

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00014630 File Offset: 0x00012A30
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00014648 File Offset: 0x00012A48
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
				LinkLabelLinkClickedEventHandler value2 = new LinkLabelLinkClickedEventHandler(this.lnkGenKey_LinkClicked);
				bool flag = this._lnkGenKey != null;
				if (flag)
				{
					this._lnkGenKey.LinkClicked -= value2;
				}
				this._lnkGenKey = value;
				flag = (this._lnkGenKey != null);
				if (flag)
				{
					this._lnkGenKey.LinkClicked += value2;
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000146A8 File Offset: 0x00012AA8
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000146C0 File Offset: 0x00012AC0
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

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x000146CC File Offset: 0x00012ACC
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x000146E4 File Offset: 0x00012AE4
		internal virtual TextBox txtExpValue
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtExpValue;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtExpValue = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000146F0 File Offset: 0x00012AF0
		// (set) Token: 0x060000FA RID: 250 RVA: 0x00014708 File Offset: 0x00012B08
		internal virtual Label Label2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label2 = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00014714 File Offset: 0x00012B14
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0001472C File Offset: 0x00012B2C
		internal virtual Button cmdBrowseLicfile
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdBrowseLicfile;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdBrowseLicfile_Click);
				bool flag = this._cmdBrowseLicfile != null;
				if (flag)
				{
					this._cmdBrowseLicfile.Click -= value2;
				}
				this._cmdBrowseLicfile = value;
				flag = (this._cmdBrowseLicfile != null);
				if (flag)
				{
					this._cmdBrowseLicfile.Click += value2;
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0001478C File Offset: 0x00012B8C
		// (set) Token: 0x060000FE RID: 254 RVA: 0x000147A4 File Offset: 0x00012BA4
		internal virtual Label Label3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label3 = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000FF RID: 255 RVA: 0x000147B0 File Offset: 0x00012BB0
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000147C8 File Offset: 0x00012BC8
		internal virtual TextBox textBoxDescription
		{
			[DebuggerNonUserCode]
			get
			{
				return this._textBoxDescription;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._textBoxDescription = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000101 RID: 257 RVA: 0x000147D4 File Offset: 0x00012BD4
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000147EC File Offset: 0x00012BEC
		internal virtual Button cmdNext
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdNext;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdNext_Click);
				bool flag = this._cmdNext != null;
				if (flag)
				{
					this._cmdNext.Click -= value2;
				}
				this._cmdNext = value;
				flag = (this._cmdNext != null);
				if (flag)
				{
					this._cmdNext.Click += value2;
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000103 RID: 259 RVA: 0x0001484C File Offset: 0x00012C4C
		// (set) Token: 0x06000104 RID: 260 RVA: 0x00014864 File Offset: 0x00012C64
		internal virtual Label lblRegSuccess
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblRegSuccess;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblRegSuccess = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00014870 File Offset: 0x00012C70
		// (set) Token: 0x06000106 RID: 262 RVA: 0x00014888 File Offset: 0x00012C88
		internal virtual Panel pnlReg
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlReg;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlReg = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00014894 File Offset: 0x00012C94
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000148AC File Offset: 0x00012CAC
		internal virtual Panel Panel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel1 = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000109 RID: 265 RVA: 0x000148B8 File Offset: 0x00012CB8
		// (set) Token: 0x0600010A RID: 266 RVA: 0x000148D0 File Offset: 0x00012CD0
		internal virtual Button cmdClose2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdClose2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdClose2_Click);
				bool flag = this._cmdClose2 != null;
				if (flag)
				{
					this._cmdClose2.Click -= value2;
				}
				this._cmdClose2 = value;
				flag = (this._cmdClose2 != null);
				if (flag)
				{
					this._cmdClose2.Click += value2;
				}
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00014930 File Offset: 0x00012D30
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00014948 File Offset: 0x00012D48
		public virtual TextBox txtexpd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtexpd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtexpd_TextChanged);
				bool flag = this._txtexpd != null;
				if (flag)
				{
					this._txtexpd.TextChanged -= value2;
				}
				this._txtexpd = value;
				flag = (this._txtexpd != null);
				if (flag)
				{
					this._txtexpd.TextChanged += value2;
				}
			}
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000149A8 File Offset: 0x00012DA8
		private void MRegKey_FormClosing(object sender, FormClosingEventArgs e)
		{
			bool flag = this.cmdNext.Visible;
			if (flag)
			{
				this.hasNotice = false;
			}
			else
			{
				flag = (this.mv_bCancel && !this.hasNotice);
				if (flag)
				{
					MessageBox.Show("Cảm ơn bạn đã thử dùng phần mềm!\r\nĐể biết thêm thông tin, vui lòng liên hệ qua email: vinapacs@gmail.com ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00014A00 File Offset: 0x00012E00
		private void MRegKey_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				this.Close();
			}
			flag = (e.KeyCode == Keys.Return);
			if (flag)
			{
				this.ProcessTabKey(true);
			}
			flag = (e.Modifiers == Keys.Control && e.KeyCode == Keys.P);
			if (flag)
			{
				bool flag2 = this.txtKey.PasswordChar == Convert.ToChar("*");
				if (flag2)
				{
					this.txtKey.PasswordChar = '\0';
				}
				else
				{
					this.txtKey.PasswordChar = Convert.ToChar("*");
				}
			}
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00014AA0 File Offset: 0x00012EA0
		private void Form1_Load(object sender, EventArgs e)
		{
			try
			{
				this.textBoxDescription.Text = string.Concat(new string[]
				{
					"Màn hình này chỉ hiển thị khi bạn kích hoạt chạy ngay sau khi cài lần đầu tiên hoặc khi phần mềm của bạn chưa được cấp phép",
					Environment.NewLine,
					"Để có được giấy phép sử dụng phần mềm, bạn thực hiện các bước sau:",
					Environment.NewLine,
					"- Bước 1:Nhấn vào link Gửi thông tin. Sau đó mở Notepad hoặc Word dùng Ctrl+V để dán thông tin này vào và gửi tới cho chúng tôi. Bạn nên gửi kèm theo thông tin Họ tên, nơi làm việc hiện tại...",
					Environment.NewLine,
					"- Bước 2: Nhận file chứa key kích hoạt phần mềm do nhà cung cấp gửi tới(File có đuôi .lic). Mở file này bằng cách chọn nút Open",
					Environment.NewLine,
					"- Bước 3: Nhấn nút đăng ký để hoàn tất việc đăng ký bản quyền sử dụng phần mềm. ",
					Environment.NewLine,
					"Cảm ơn bạn đã quan tâm đến phần mềm. Mọi liên lạc xin gửi tới: \r\nEmail: vinapacs@gmail.com\r\nPhone: 0915 150 148"
				});
				this.hasNotice = false;
				this.lnkGenKey.Text = "Gửi thông tin";
				this.txtKey.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00014B78 File Offset: 0x00012F78
		private void cmdRegister_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.txtKey.Text.Trim().Equals(this.mv_sKey);
				if (flag)
				{
					this.mv_bCancel = false;
					this.expd = this.txtexpd.Text.Trim();
					this.pnlReg.Visible = false;
					this.cmdRegister.Visible = false;
					this.cmdClose.Visible = false;
					this.cmdNext.Visible = true;
					this.AcceptButton = this.cmdNext;
					this.lblRegSuccess.Visible = true;
					this.lblRegSuccess.Text = "Đăng ký thành công. Nhấn nút tiếp tục để bắt đầu sử dụng chương trình";
					this.hasNotice = true;
				}
				else
				{
					MessageBox.Show("Giá trị khóa kích hoạt phần mềm không hợp lệ . Vui lòng kiểm tra lại hoặc liên hệ với chúng tôi qua email : vinapacs@gmail.com để được hỗ trợ chi tiết", "warning", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtKey.Focus();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00014C74 File Offset: 0x00013074
		private void cmdClose_Click(object sender, EventArgs e)
		{
			bool visible = this.cmdNext.Visible;
			if (visible)
			{
				this.hasNotice = false;
				this.Close();
			}
			else
			{
				MessageBox.Show("Để biết thêm thông tin, vui lòng liên hệ qua email: vinapacs@gmail.com ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.hasNotice = true;
				this.Close();
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00014CC8 File Offset: 0x000130C8
		private void lnkGenKey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			try
			{
				Clipboard.SetData("A".GetType().ToString(), this.mv_sGenKey);
				MessageBox.Show("Sử dụng tổ hợp phím Ctrl+V để copy thông tin này gửi tới chúng tôi. Trong vòng 2 ngày kể từ khi nhận được dữ liệu bạn gửi, chúng tôi sẽ phản hồi và gửi lại giấy phép sử dụng phần mềm cho bạn", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00014D28 File Offset: 0x00013128
		private void txtKey_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return && this.txtKey.PasswordChar == Convert.ToChar("*") && Operators.CompareString(this.txtKey.Text.Trim().ToUpper(), this.sv_oEncrypt.Fam_PWD, false) == 0;
			if (flag)
			{
				MessageBox.Show("Your activate key is:" + this.txtKey.Text);
				this.cmdRegister.PerformClick();
			}
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00014DB4 File Offset: 0x000131B4
		private void txtKey_TextChanged(object sender, EventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
			finally
			{
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00014DF4 File Offset: 0x000131F4
		private void cmdBrowseLicfile_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog openFileDialog = new OpenFileDialog();
				openFileDialog.Filter = "License file|*.lic|All files (*.*)|*.*";
				openFileDialog.Multiselect = false;
				bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					StreamReader streamReader = new StreamReader(openFileDialog.FileName);
					try
					{
						object obj = streamReader.ReadToEnd();
						flag = (obj != null);
						if (flag)
						{
							this.txtKey.Text = obj.ToString().Trim().Split(new char[]
							{
								'|'
							})[2];
							this.txtexpd.Text = obj.ToString().Trim().Split(new char[]
							{
								'|'
							})[0] + "|" + obj.ToString().Trim().Split(new char[]
							{
								'|'
							})[1];
						}
					}
					finally
					{
						flag = (streamReader != null);
						if (flag)
						{
							((IDisposable)streamReader).Dispose();
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Exception-->" + ex.Message);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00014F40 File Offset: 0x00013340
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.hasNotice = true;
			this.Close();
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00014F54 File Offset: 0x00013354
		private void cmdClose2_Click(object sender, EventArgs e)
		{
			this.cmdClose_Click(this.cmdClose, e);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00014F68 File Offset: 0x00013368
		private void txtexpd_TextChanged(object sender, EventArgs e)
		{
			this.txtExpValue.Text = this.getValidValue(this.txtexpd.Text.Trim());
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00014F90 File Offset: 0x00013390
		public string getValidValue(string value)
		{
			string result;
			try
			{
				bool flag = Operators.CompareString(value.Trim(), "", false) == 0;
				if (flag)
				{
					result = "invalid";
				}
				else
				{
					Encrypt encrypt = new Encrypt();
					encrypt.UpdateAlgName(encrypt.AlgName);
					encrypt.sPwd = Utility.getAPPName(this._AppName) + this.txtKey.Text.Trim();
					string text = encrypt.GiaiMa(value.Split(new char[]
					{
						'|'
					})[0]);
					flag = (text.Length == 8);
					if (flag)
					{
						DateTime dateTime = new DateTime(Convert.ToInt32(text.Substring(0, 4)), Convert.ToInt32(text.Substring(4, 2)), Convert.ToInt32(text.Substring(6, 2)));
						string text2 = dateTime.ToString("dd/MM/yyyy");
						result = text2;
					}
					else
					{
						result = "invalid";
					}
				}
			}
			catch (Exception ex)
			{
				result = "invalid";
			}
			return result;
		}

		// Token: 0x0400005E RID: 94
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000060 RID: 96
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000061 RID: 97
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000062 RID: 98
		[AccessedThroughProperty("txtKey")]
		private TextBox _txtKey;

		// Token: 0x04000063 RID: 99
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x04000064 RID: 100
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000065 RID: 101
		[AccessedThroughProperty("cmdRegister")]
		private Button _cmdRegister;

		// Token: 0x04000066 RID: 102
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000067 RID: 103
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x04000068 RID: 104
		[AccessedThroughProperty("lnkGenKey")]
		private LinkLabel _lnkGenKey;

		// Token: 0x04000069 RID: 105
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x0400006A RID: 106
		[AccessedThroughProperty("txtExpValue")]
		private TextBox _txtExpValue;

		// Token: 0x0400006B RID: 107
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400006C RID: 108
		[AccessedThroughProperty("cmdBrowseLicfile")]
		private Button _cmdBrowseLicfile;

		// Token: 0x0400006D RID: 109
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400006E RID: 110
		[AccessedThroughProperty("textBoxDescription")]
		private TextBox _textBoxDescription;

		// Token: 0x0400006F RID: 111
		[AccessedThroughProperty("cmdNext")]
		private Button _cmdNext;

		// Token: 0x04000070 RID: 112
		[AccessedThroughProperty("lblRegSuccess")]
		private Label _lblRegSuccess;

		// Token: 0x04000071 RID: 113
		[AccessedThroughProperty("pnlReg")]
		private Panel _pnlReg;

		// Token: 0x04000072 RID: 114
		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		// Token: 0x04000073 RID: 115
		[AccessedThroughProperty("cmdClose2")]
		private Button _cmdClose2;

		// Token: 0x04000074 RID: 116
		[AccessedThroughProperty("txtexpd")]
		private TextBox _txtexpd;

		// Token: 0x04000075 RID: 117
		public bool mv_bCancel;

		// Token: 0x04000076 RID: 118
		public string mv_sKey;

		// Token: 0x04000077 RID: 119
		public string mv_sGenKey;

		// Token: 0x04000078 RID: 120
		public bool hasNotice;

		// Token: 0x04000079 RID: 121
		private string TempKey;

		// Token: 0x0400007A RID: 122
		public string _AppType;

		// Token: 0x0400007B RID: 123
		public string pwd;

		// Token: 0x0400007C RID: 124
		public int loopNum;

		// Token: 0x0400007D RID: 125
		public string expd;

		// Token: 0x0400007E RID: 126
		private Encrypt sv_oEncrypt;

		// Token: 0x0400007F RID: 127
		public AppEnum.AppName _AppName;

		// Token: 0x04000080 RID: 128
		private object blnRaiseEvent;
	}
}
