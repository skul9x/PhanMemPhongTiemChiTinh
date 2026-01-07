using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using AppLogger;
using clsRegistry;
using Microsoft.VisualBasic;
using VBITJSC;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000025 RID: 37
	public partial class frmLogin : Form
	{
		// Token: 0x06000596 RID: 1430 RVA: 0x00038684 File Offset: 0x00036A84
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmLogin.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmLogin.__ENCList.Count == frmLogin.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmLogin.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmLogin.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmLogin.__ENCList[num] = frmLogin.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmLogin.__ENCList.RemoveRange(num, frmLogin.__ENCList.Count - num);
						frmLogin.__ENCList.Capacity = frmLogin.__ENCList.Count;
					}
					frmLogin.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000597 RID: 1431 RVA: 0x00038794 File Offset: 0x00036B94
		public frmLogin()
		{
			base.KeyDown += this.frmLogin_KeyDown;
			base.KeyPress += this._KeyPress;
			base.Load += this.frmLogin_Load;
			frmLogin.__ENCAddToList(this);
			this.InitializeComponent();
			globalModule.gv_bIncreateOrDecrete = true;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000599 RID: 1433 RVA: 0x00038838 File Offset: 0x00036C38
		// (set) Token: 0x0600059A RID: 1434 RVA: 0x00038850 File Offset: 0x00036C50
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

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x0003885C File Offset: 0x00036C5C
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x00038874 File Offset: 0x00036C74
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

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x00038880 File Offset: 0x00036C80
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x00038898 File Offset: 0x00036C98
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

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x000388A4 File Offset: 0x00036CA4
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x000388BC File Offset: 0x00036CBC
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

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0003891C File Offset: 0x00036D1C
		// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00038934 File Offset: 0x00036D34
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

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00038994 File Offset: 0x00036D94
		// (set) Token: 0x060005A4 RID: 1444 RVA: 0x000389AC File Offset: 0x00036DAC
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

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x000389B8 File Offset: 0x00036DB8
		// (set) Token: 0x060005A6 RID: 1446 RVA: 0x000389D0 File Offset: 0x00036DD0
		internal virtual TextBox txtPWD
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtPWD;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtPWD = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x000389DC File Offset: 0x00036DDC
		// (set) Token: 0x060005A8 RID: 1448 RVA: 0x000389F4 File Offset: 0x00036DF4
		internal virtual TextBox txtUID
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtUID;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtUID = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00038A00 File Offset: 0x00036E00
		// (set) Token: 0x060005AA RID: 1450 RVA: 0x00038A18 File Offset: 0x00036E18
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

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x00038A24 File Offset: 0x00036E24
		// (set) Token: 0x060005AC RID: 1452 RVA: 0x00038A3C File Offset: 0x00036E3C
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

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x00038A48 File Offset: 0x00036E48
		// (set) Token: 0x060005AE RID: 1454 RVA: 0x00038A60 File Offset: 0x00036E60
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

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00038A6C File Offset: 0x00036E6C
		// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00038A84 File Offset: 0x00036E84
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

		// Token: 0x060005B2 RID: 1458 RVA: 0x00039318 File Offset: 0x00037718
		private bool mf_bCheckData()
		{
			bool mf_bCheckData;
			try
			{
				bool flag = this.txtUID.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					mf_bCheckData = false;
				}
				else
				{
					mf_bCheckData = true;
				}
			}
			catch (Exception ex)
			{
				mf_bCheckData = false;
			}
			return mf_bCheckData;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x00039390 File Offset: 0x00037790
		private void frmLogin_Load(object sender, EventArgs e)
		{
			clsRegistry _clsRegistry = new clsRegistry();
			try
			{
				string sv_sUID = RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "Sys_MAN_UID");
				string sv_sPwd = RegConfiguration.GetSettings("DVC_COMPANY", "Sys_MAN_DVC", "Sys_MAN_PWD");
				this.txtUID.Text = sv_sUID.Trim();
				this.txtUID.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00039410 File Offset: 0x00037810
		private bool CheckFileNotFound()
		{
			bool CheckFileNotFound;
			try
			{
				bool flag = !File.Exists(Application.StartupPath + "\\Encrypt.Dll");
				if (flag)
				{
					MessageBox.Show("Bạn cần phải có file Encrypt.Dll để thực hiện giải mã mật khẩu quản trị", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					CheckFileNotFound = false;
				}
				else
				{
					flag = !File.Exists(Application.StartupPath + "\\data.dat");
					if (flag)
					{
						MessageBox.Show("Bạn cần phải có file data.dat để hỗ trợ việc mã hóa và giải mã dữ liệu", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						CheckFileNotFound = false;
					}
					else
					{
						CheckFileNotFound = true;
					}
				}
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("CheckFileNotFound.Excaption..." + ex.Message);
			}
			return CheckFileNotFound;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000394D0 File Offset: 0x000378D0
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

		// Token: 0x060005B6 RID: 1462 RVA: 0x00039520 File Offset: 0x00037920
		private void cmdLogin_Click(object sender, EventArgs e)
		{
			string sv_sUID = string.Empty;
			string sv_sPWD = string.Empty;
			Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
			clsRegistry _clsRegistry = new clsRegistry();
			try
			{
				bool flag = this.mf_bCheckData();
				if (flag)
				{
					this.Cursor = Cursors.WaitCursor;
					globalModule.gv_sUID = this.txtUID.Text.Trim();
					NLogAction.Log.Trace("Mahoa...");
					globalModule.gv_sPWD = sv_oEncrypt.Mahoa(this.txtPWD.Text.Trim());
					flag = this.bLoginSuccess();
					if (flag)
					{
						RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "Sys_MAN_UID", this.txtUID.Text.Trim());
						RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "Sys_MAN_PWD", this.txtPWD.Text.Trim());
						NLogAction.Log.Trace("SaveSettings OK...");
						globalModule.gv_bLoginSuccess = true;
						this.Close();
					}
					else
					{
						globalModule.gv_bLoginSuccess = false;
					}
				}
				this.Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				NLogAction.Log.Trace("cmdLogin_Click.Exception-->" + ex.Message);
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00039680 File Offset: 0x00037A80
		private bool bLoginSuccess()
		{
			clsUser sv_oUser = new clsUser();
			bool flag = !globalModule.gv_ConnectSuccess;
			bool bLoginSuccess;
			if (flag)
			{
				bLoginSuccess = false;
			}
			else
			{
				NLogAction.Log.Trace("Check bIsExistedAmin");
				flag = !sv_oUser.bIsExistedAmin(globalModule.gv_sUID);
				if (flag)
				{
					MessageBox.Show("Không tồn tại người quản trị có tên đăng nhập là " + globalModule.gv_sUID + ". Đề nghị nhập lại", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtUID.Focus();
					bLoginSuccess = false;
				}
				else
				{
					NLogAction.Log.Trace("Check bLoginSuccessAdmin");
					flag = !sv_oUser.bLoginSuccessAdmin(globalModule.gv_sUID, globalModule.gv_sPWD);
					if (flag)
					{
						MessageBox.Show("Sai mật khẩu đăng nhập", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtPWD.Focus();
						bLoginSuccess = false;
					}
					else
					{
						NLogAction.Log.Trace("bLoginSuccess=true-->");
						bLoginSuccess = true;
					}
				}
			}
			return bLoginSuccess;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00039760 File Offset: 0x00037B60
		private void cmdClose_Click(object sender, EventArgs e)
		{
			try
			{
				this.Close();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0003979C File Offset: 0x00037B9C
		private void frmLogin_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return;
			if (flag)
			{
				this.ProcessTabKey(true);
			}
		}

		// Token: 0x0400027D RID: 637
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400027F RID: 639
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000280 RID: 640
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x04000281 RID: 641
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x04000282 RID: 642
		[AccessedThroughProperty("cmdLogin")]
		private Button _cmdLogin;

		// Token: 0x04000283 RID: 643
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000284 RID: 644
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000285 RID: 645
		[AccessedThroughProperty("txtPWD")]
		private TextBox _txtPWD;

		// Token: 0x04000286 RID: 646
		[AccessedThroughProperty("txtUID")]
		private TextBox _txtUID;

		// Token: 0x04000287 RID: 647
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000288 RID: 648
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000289 RID: 649
		[AccessedThroughProperty("Timer1")]
		private System.Windows.Forms.Timer _Timer1;

		// Token: 0x0400028A RID: 650
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;
	}
}
