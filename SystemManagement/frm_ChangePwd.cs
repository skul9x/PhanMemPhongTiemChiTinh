using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000018 RID: 24
	public partial class frm_ChangePwd : Form
	{
		// Token: 0x0600018F RID: 399 RVA: 0x00011174 File Offset: 0x0000F574
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_ChangePwd.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_ChangePwd.__ENCList.Count == frm_ChangePwd.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_ChangePwd.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_ChangePwd.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_ChangePwd.__ENCList[num] = frm_ChangePwd.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_ChangePwd.__ENCList.RemoveRange(num, frm_ChangePwd.__ENCList.Count - num);
						frm_ChangePwd.__ENCList.Capacity = frm_ChangePwd.__ENCList.Count;
					}
					frm_ChangePwd.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
				finally
				{
					bool flag3 = flag;
					if (flag3)
					{
						Monitor.Exit(_ENCList);
					}
				}
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00011284 File Offset: 0x0000F684
		public frm_ChangePwd()
		{
			base.Load += this.frm_ChangePwd_Load;
			base.KeyDown += this.frm_ChangePwd_KeyDown;
			base.KeyPress += this._KeyPress;
			frm_ChangePwd.__ENCAddToList(this);
			this.InitializeComponent();
			this.txtOldPwd.Focus();
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0001132C File Offset: 0x0000F72C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00011344 File Offset: 0x0000F744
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00011350 File Offset: 0x0000F750
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00011368 File Offset: 0x0000F768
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00011374 File Offset: 0x0000F774
		// (set) Token: 0x06000197 RID: 407 RVA: 0x0001138C File Offset: 0x0000F78C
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00011398 File Offset: 0x0000F798
		// (set) Token: 0x06000199 RID: 409 RVA: 0x000113B0 File Offset: 0x0000F7B0
		internal virtual Label Label6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label6 = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000113BC File Offset: 0x0000F7BC
		// (set) Token: 0x0600019B RID: 411 RVA: 0x000113D4 File Offset: 0x0000F7D4
		internal virtual Label Label5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label5 = value;
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x0600019C RID: 412 RVA: 0x000113E0 File Offset: 0x0000F7E0
		// (set) Token: 0x0600019D RID: 413 RVA: 0x000113F8 File Offset: 0x0000F7F8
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00011404 File Offset: 0x0000F804
		// (set) Token: 0x0600019F RID: 415 RVA: 0x0001141C File Offset: 0x0000F81C
		internal virtual System.Windows.Forms.Timer Timer1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Timer1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Timer1 = value;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00011428 File Offset: 0x0000F828
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00011440 File Offset: 0x0000F840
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0001144C File Offset: 0x0000F84C
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00011464 File Offset: 0x0000F864
		internal virtual Label Label4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label4 = value;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00011470 File Offset: 0x0000F870
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00011488 File Offset: 0x0000F888
		internal virtual Button cmdLogin
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdLogin;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdLogin_Click);
				bool flag = this._cmdLogin != null;
				if (flag)
				{
					this._cmdLogin.Click -= value2;
				}
				this._cmdLogin = value;
				flag = (this._cmdLogin != null);
				if (flag)
				{
					this._cmdLogin.Click += value2;
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x000114E8 File Offset: 0x0000F8E8
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00011500 File Offset: 0x0000F900
		internal virtual TextBox txtConfirm
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtConfirm;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtConfirm = value;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0001150C File Offset: 0x0000F90C
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x00011524 File Offset: 0x0000F924
		internal virtual TextBox txtNewPwd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtNewPwd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtNewPwd = value;
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00011530 File Offset: 0x0000F930
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00011548 File Offset: 0x0000F948
		internal virtual TextBox txtOldPwd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtOldPwd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtOldPwd = value;
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00011554 File Offset: 0x0000F954
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0001156C File Offset: 0x0000F96C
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
				this._cmdClose = value;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00011FF0 File Offset: 0x000103F0
		private void cmdLogin_Click(object sender, EventArgs e)
		{
			string sv_sPWD = string.Empty;
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			clsUser sv_oUser = new clsUser();
			try
			{
				sv_sPWD = sv_oEncrypt.Mahoa(this.txtOldPwd.Text.Trim());
				bool flag = !this.txtNewPwd.Text.Trim().Equals(this.txtConfirm.Text.Trim());
				if (flag)
				{
					MessageBox.Show("Mật khẩu xác nhận phải giống mật khẩu mới!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtConfirm.Focus();
				}
				else
				{
					flag = !sv_oUser.bLoginSuccessAdmin(globalModule.gv_sUID, sv_sPWD);
					if (flag)
					{
						MessageBox.Show("Sai mật khẩu đăng nhập", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtOldPwd.Focus();
					}
					else
					{
						flag = this.txtNewPwd.Text.Trim().Equals(this.txtOldPwd.Text.Trim());
						if (flag)
						{
							MessageBox.Show("Đã thay đổi mật khẩu thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							this.Close();
						}
						else
						{
							flag = sv_oUser.bChangePasswordForAdmin(globalModule.gv_sUID, sv_oEncrypt.Mahoa(this.txtNewPwd.Text.Trim()));
							if (flag)
							{
								MessageBox.Show("Đã thay đổi mật khẩu thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.Close();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0001217C File Offset: 0x0001057C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00012188 File Offset: 0x00010588
		private void frm_ChangePwd_Load(object sender, EventArgs e)
		{
			this.txtOldPwd.Focus();
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00012198 File Offset: 0x00010598
		private void frm_ChangePwd_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Keys keyCode = e.KeyCode;
				bool flag = keyCode == Keys.Return;
				if (flag)
				{
					this.ProcessTabKey(true);
				}
				else
				{
					flag = (keyCode == Keys.Escape);
					if (flag)
					{
						this.Close();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000121F8 File Offset: 0x000105F8
		private void _KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				bool flag = Strings.Asc(e.KeyChar) == 13;
				if (flag)
				{
					e.Handled = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x040000A2 RID: 162
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x040000A4 RID: 164
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x040000A5 RID: 165
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x040000A6 RID: 166
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x040000A7 RID: 167
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x040000A8 RID: 168
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x040000A9 RID: 169
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x040000AA RID: 170
		[AccessedThroughProperty("Timer1")]
		private System.Windows.Forms.Timer _Timer1;

		// Token: 0x040000AB RID: 171
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x040000AC RID: 172
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x040000AD RID: 173
		[AccessedThroughProperty("cmdLogin")]
		private Button _cmdLogin;

		// Token: 0x040000AE RID: 174
		[AccessedThroughProperty("txtConfirm")]
		private TextBox _txtConfirm;

		// Token: 0x040000AF RID: 175
		[AccessedThroughProperty("txtNewPwd")]
		private TextBox _txtNewPwd;

		// Token: 0x040000B0 RID: 176
		[AccessedThroughProperty("txtOldPwd")]
		private TextBox _txtOldPwd;

		// Token: 0x040000B1 RID: 177
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;
	}
}
