using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using SQLDMO;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000017 RID: 23
	public partial class frm_BackupAndRestore : Form
	{
		// Token: 0x06000150 RID: 336 RVA: 0x0000EF7C File Offset: 0x0000D37C
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_BackupAndRestore.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_BackupAndRestore.__ENCList.Count == frm_BackupAndRestore.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_BackupAndRestore.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_BackupAndRestore.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_BackupAndRestore.__ENCList[num] = frm_BackupAndRestore.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_BackupAndRestore.__ENCList.RemoveRange(num, frm_BackupAndRestore.__ENCList.Count - num);
						frm_BackupAndRestore.__ENCList.Capacity = frm_BackupAndRestore.__ENCList.Count;
					}
					frm_BackupAndRestore.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000151 RID: 337 RVA: 0x0000F08C File Offset: 0x0000D48C
		public frm_BackupAndRestore()
		{
			base.Load += this.frm_BackupAndRestore_Load;
			frm_BackupAndRestore.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000F0F8 File Offset: 0x0000D4F8
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000F110 File Offset: 0x0000D510
		internal virtual Button cmdPath_file
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdPath_file;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdPath_file_Click);
				bool flag = this._cmdPath_file != null;
				if (flag)
				{
					this._cmdPath_file.Click -= value2;
				}
				this._cmdPath_file = value;
				flag = (this._cmdPath_file != null);
				if (flag)
				{
					this._cmdPath_file.Click += value2;
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000F170 File Offset: 0x0000D570
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000F188 File Offset: 0x0000D588
		internal virtual TextBox txtFile
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFile;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFile = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000F194 File Offset: 0x0000D594
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000F1AC File Offset: 0x0000D5AC
		internal virtual Label label4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._label4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._label4 = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000F1B8 File Offset: 0x0000D5B8
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000F1D0 File Offset: 0x0000D5D0
		internal virtual TextBox txtServer_name
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtServer_name;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtServer_name = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000F1DC File Offset: 0x0000D5DC
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000F1F4 File Offset: 0x0000D5F4
		internal virtual CheckBox chkWindows
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkWindows;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkWindows = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000F200 File Offset: 0x0000D600
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000F218 File Offset: 0x0000D618
		internal virtual Button cmdDisconnect
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdDisconnect;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdDisconnect_Click);
				bool flag = this._cmdDisconnect != null;
				if (flag)
				{
					this._cmdDisconnect.Click -= value2;
				}
				this._cmdDisconnect = value;
				flag = (this._cmdDisconnect != null);
				if (flag)
				{
					this._cmdDisconnect.Click += value2;
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000F278 File Offset: 0x0000D678
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000F290 File Offset: 0x0000D690
		internal virtual Button cmdConnect
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdConnect;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdConnect_Click);
				bool flag = this._cmdConnect != null;
				if (flag)
				{
					this._cmdConnect.Click -= value2;
				}
				this._cmdConnect = value;
				flag = (this._cmdConnect != null);
				if (flag)
				{
					this._cmdConnect.Click += value2;
				}
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000F2F0 File Offset: 0x0000D6F0
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000F308 File Offset: 0x0000D708
		internal virtual Label label3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._label3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._label3 = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000F314 File Offset: 0x0000D714
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000F32C File Offset: 0x0000D72C
		internal virtual Label label2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._label2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._label2 = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000F338 File Offset: 0x0000D738
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000F350 File Offset: 0x0000D750
		internal virtual Label label1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._label1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._label1 = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000167 RID: 359 RVA: 0x0000F35C File Offset: 0x0000D75C
		// (set) Token: 0x06000168 RID: 360 RVA: 0x0000F374 File Offset: 0x0000D774
		internal virtual TextBox txtPassword
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtPassword;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtPassword = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000169 RID: 361 RVA: 0x0000F380 File Offset: 0x0000D780
		// (set) Token: 0x0600016A RID: 362 RVA: 0x0000F398 File Offset: 0x0000D798
		internal virtual TextBox txtUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtUser = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600016B RID: 363 RVA: 0x0000F3A4 File Offset: 0x0000D7A4
		// (set) Token: 0x0600016C RID: 364 RVA: 0x0000F3BC File Offset: 0x0000D7BC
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

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600016D RID: 365 RVA: 0x0000F3C8 File Offset: 0x0000D7C8
		// (set) Token: 0x0600016E RID: 366 RVA: 0x0000F3E0 File Offset: 0x0000D7E0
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

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600016F RID: 367 RVA: 0x0000F3EC File Offset: 0x0000D7EC
		// (set) Token: 0x06000170 RID: 368 RVA: 0x0000F404 File Offset: 0x0000D804
		internal virtual Label Label7
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label7;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label7 = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000171 RID: 369 RVA: 0x0000F410 File Offset: 0x0000D810
		// (set) Token: 0x06000172 RID: 370 RVA: 0x0000F428 File Offset: 0x0000D828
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

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000173 RID: 371 RVA: 0x0000F434 File Offset: 0x0000D834
		// (set) Token: 0x06000174 RID: 372 RVA: 0x0000F44C File Offset: 0x0000D84C
		internal virtual Button cmdBackup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdBackup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdBackup_Click);
				bool flag = this._cmdBackup != null;
				if (flag)
				{
					this._cmdBackup.Click -= value2;
				}
				this._cmdBackup = value;
				flag = (this._cmdBackup != null);
				if (flag)
				{
					this._cmdBackup.Click += value2;
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000175 RID: 373 RVA: 0x0000F4AC File Offset: 0x0000D8AC
		// (set) Token: 0x06000176 RID: 374 RVA: 0x0000F4C4 File Offset: 0x0000D8C4
		internal virtual RadioButton optRestore
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optRestore;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.optBackup_CheckedChanged);
				bool flag = this._optRestore != null;
				if (flag)
				{
					this._optRestore.CheckedChanged -= value2;
				}
				this._optRestore = value;
				flag = (this._optRestore != null);
				if (flag)
				{
					this._optRestore.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000177 RID: 375 RVA: 0x0000F524 File Offset: 0x0000D924
		// (set) Token: 0x06000178 RID: 376 RVA: 0x0000F53C File Offset: 0x0000D93C
		internal virtual RadioButton optBackup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optBackup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.optBackup_CheckedChanged);
				bool flag = this._optBackup != null;
				if (flag)
				{
					this._optBackup.CheckedChanged -= value2;
				}
				this._optBackup = value;
				flag = (this._optBackup != null);
				if (flag)
				{
					this._optBackup.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000179 RID: 377 RVA: 0x0000F59C File Offset: 0x0000D99C
		// (set) Token: 0x0600017A RID: 378 RVA: 0x0000F5B4 File Offset: 0x0000D9B4
		internal virtual ListBox lstDBList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstDBList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lstDBList = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600017B RID: 379 RVA: 0x0000F5C0 File Offset: 0x0000D9C0
		// (set) Token: 0x0600017C RID: 380 RVA: 0x0000F5D8 File Offset: 0x0000D9D8
		internal virtual CheckBox chkGetAccFromConfigFile
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkGetAccFromConfigFile;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkGetAccFromConfigFile_CheckedChanged);
				bool flag = this._chkGetAccFromConfigFile != null;
				if (flag)
				{
					this._chkGetAccFromConfigFile.CheckedChanged -= value2;
				}
				this._chkGetAccFromConfigFile = value;
				flag = (this._chkGetAccFromConfigFile != null);
				if (flag)
				{
					this._chkGetAccFromConfigFile.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600017D RID: 381 RVA: 0x0000F638 File Offset: 0x0000DA38
		// (set) Token: 0x0600017E RID: 382 RVA: 0x0000F650 File Offset: 0x0000DA50
		internal virtual GroupBox grbBackUp
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grbBackUp;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grbBackUp = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600017F RID: 383 RVA: 0x0000F65C File Offset: 0x0000DA5C
		// (set) Token: 0x06000180 RID: 384 RVA: 0x0000F674 File Offset: 0x0000DA74
		internal virtual GroupBox grbConnect
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grbConnect;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grbConnect = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000181 RID: 385 RVA: 0x0000F680 File Offset: 0x0000DA80
		// (set) Token: 0x06000182 RID: 386 RVA: 0x0000F698 File Offset: 0x0000DA98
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

		// Token: 0x06000184 RID: 388 RVA: 0x00010688 File Offset: 0x0000EA88
		private void frm_BackupAndRestore_Load(object sender, EventArgs e)
		{
			try
			{
				this.txtServer_name.Text = "(local)";
				this.txtUser.Text = "sa";
				this.txtPassword.Text = "sa";
				this.optBackup.Checked = true;
				this.cmdBackup.Enabled = false;
				this.cmdDisconnect.Enabled = false;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00010714 File Offset: 0x0000EB14
		private void cmdConnect_Click(object sender, EventArgs e)
		{
			bool flag = Microsoft.VisualBasic.CompilerServices.Operators.CompareString(this.txtServer_name.Text, "", false) == 0;
			if (flag)
			{
				MessageBox.Show("Hãy nhập tên hoặc địa chỉ máy chủ cài CSDL SQL Server!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				try
				{
					this.Cursor = Cursors.WaitCursor;
					this.mv_SQLServer = new SQLServerClass();
					this.lstDBList.Items.Clear();
					this.strConnect = "server=" + this.txtServer_name.Text;
					flag = this.chkWindows.Checked;
					if (flag)
					{
						this.strConnect += ";Integrated Security=SSPI";
						this.mv_SQLServer.Connect(this.txtServer_name.Text, "sa", "");
					}
					else
					{
						this.strConnect = string.Concat(new string[]
						{
							this.strConnect,
							";User Id=",
							this.txtUser.Text,
							";Password=",
							this.txtPassword.Text
						});
						this.mv_SQLServer.Connect(this.txtServer_name.Text, this.txtUser.Text, this.txtPassword.Text);
					}
					try
					{
						foreach (object obj in this.mv_SQLServer.Databases)
						{
							Database db = (Database)obj;
							flag = (db != null);
							if (flag)
							{
								this.lstDBList.Items.Add(db.Name);
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						flag = (enumerator is IDisposable);
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					flag = (this.lstDBList.Items.Count > 0);
					if (flag)
					{
						this.lstDBList.Sorted = true;
					}
					else
					{
						this.lstDBList.Text = "<No databases found>";
					}
					this.Cursor = Cursors.Default;
					try
					{
						foreach (object obj2 in this.grbConnect.Controls)
						{
							Control ctr = (Control)obj2;
							flag = ctr.Name.Equals(this.cmdDisconnect.Name);
							if (flag)
							{
								ctr.Enabled = true;
							}
							else
							{
								ctr.Enabled = false;
							}
						}
					}
					finally
					{
						IEnumerator enumerator2;
						flag = (enumerator2 is IDisposable);
						if (flag)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					try
					{
						foreach (object obj3 in this.grbBackUp.Controls)
						{
							Control ctr2 = (Control)obj3;
							ctr2.Enabled = true;
						}
					}
					finally
					{
						IEnumerator enumerator3;
						flag = (enumerator3 is IDisposable);
						if (flag)
						{
							(enumerator3 as IDisposable).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					this.Cursor = Cursors.Default;
					this.cmdBackup.Enabled = false;
					MessageBox.Show("Không đăng nhập được vào CSDL SQL Server. Mời bạn nhập lại thông tin đăng nhập cho đúng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.cmdDisconnect.Enabled = false;
					this.cmdConnect.Enabled = true;
				}
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00010AD0 File Offset: 0x0000EED0
		private void optBackup_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool @checked = this.optBackup.Checked;
				if (@checked)
				{
					this.cmdBackup.Text = "&Sao lưu";
				}
				else
				{
					this.cmdBackup.Text = "&Phục hồi";
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00010B38 File Offset: 0x0000EF38
		private void cmdPath_file_Click(object sender, EventArgs e)
		{
			bool flag = this.optBackup.Checked;
			if (flag)
			{
				SaveFileDialog sv_oSaveDialog = new SaveFileDialog();
				flag = (sv_oSaveDialog.ShowDialog() == DialogResult.OK);
				if (flag)
				{
					this.txtFile.Text = sv_oSaveDialog.FileName;
				}
				else
				{
					this.txtFile.Text = "Chọn lại File sao lưu";
				}
			}
			else
			{
				OpenFileDialog sv_oOpenDialog = new OpenFileDialog();
				flag = (sv_oOpenDialog.ShowDialog() == DialogResult.OK);
				if (flag)
				{
					this.txtFile.Text = sv_oOpenDialog.FileName;
				}
				else
				{
					this.txtFile.Text = "Chọn lại File phục hồi";
				}
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00010BD0 File Offset: 0x0000EFD0
		private void BackUpDB()
		{
			bool flag = this.lstDBList.SelectedItem == null;
			if (flag)
			{
				MessageBox.Show("Bạn cần chọn một CSDL để sao lưu", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			else
			{
				try
				{
					SQLServerClass sv_SQLServer = new SQLServerClass();
					this.Cursor = Cursors.WaitCursor;
					BackupClass BackUp = new BackupClass();
					BackUp.Devices = BackUp.Files;
					flag = File.Exists(this.txtFile.Text.Trim());
					if (flag)
					{
						File.Delete(this.txtFile.Text.Trim());
					}
					BackUp.Files = this.txtFile.Text;
					BackUp.Database = this.lstDBList.SelectedItem.ToString();
					BackUp.SQLBackup(this.mv_SQLServer);
					MessageBox.Show("Đã sao lưu xong CSDL có tên " + this.lstDBList.SelectedItem.ToString(), globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.Cursor = Cursors.Default;
				}
				catch (Exception ex)
				{
					this.Cursor = Cursors.Default;
					MessageBox.Show("Bạn hãy đóng CSDL trước khi tiến hành BackUp.\r\n" + ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00010D1C File Offset: 0x0000F11C
		private void RestoreDB()
		{
			try
			{
				bool flag = this.lstDBList.SelectedItem == null;
				if (flag)
				{
					MessageBox.Show("Bạn cần chọn một CSDL để phục hồi", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					flag = this.txtFile.Text.Trim().Equals(string.Empty);
					if (flag)
					{
						MessageBox.Show("Bạn hãy chọn file lưu dữ liệu trước khi nhấn nút Phục hồi", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						flag = (this.mv_SQLServer == null);
						if (flag)
						{
							this.mv_SQLServer = new SQLServerClass();
						}
						flag = this.lstDBList.SelectedItem.ToString().Equals(globalModule.gv_sDBName);
						if (flag)
						{
							globalVariables.SqlConn.Dispose();
							GC.Collect();
						}
						this.Cursor = Cursors.WaitCursor;
						RestoreClass Restore = new RestoreClass();
						Restore.Devices = Restore.Files;
						Restore.Files = this.txtFile.Text;
						Restore.ReplaceDatabase = true;
						Restore.Database = this.lstDBList.SelectedItem.ToString();
						Restore.SQLRestore(this.mv_SQLServer);
						flag = (globalVariables.SqlConn.State == ConnectionState.Closed);
						if (flag)
						{
							globalVariables.SqlConn.Open();
						}
						MessageBox.Show("Đã khôi phục thành công CSDL SQL Server", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.Cursor = Cursors.Default;
					}
				}
			}
			catch (Exception ex)
			{
				bool flag = globalVariables.SqlConn.State == ConnectionState.Closed;
				if (flag)
				{
					globalVariables.SqlConn.Open();
				}
				this.Cursor = Cursors.Default;
				MessageBox.Show("Bạn chọn sai CSDL để phục hồi hoặc bạn phải đóng tất cả các thao tác mở CSDL SQL Server trước khi thực hiện phục hồi", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00010EDC File Offset: 0x0000F2DC
		private void cmdDisconnect_Click(object sender, EventArgs e)
		{
			try
			{
				this.mv_SQLServer.DisConnect();
				this.mv_SQLServer = null;
				this.lstDBList.Items.Clear();
				try
				{
					foreach (object obj in this.grbBackUp.Controls)
					{
						Control ctr = (Control)obj;
						bool flag = ctr.Name.Equals(this.cmdClose.Name);
						if (flag)
						{
							ctr.Enabled = true;
						}
						else
						{
							ctr.Enabled = false;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag = enumerator is IDisposable;
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (object obj2 in this.grbConnect.Controls)
					{
						Control ctr2 = (Control)obj2;
						bool flag = ctr2.Name.Equals(this.cmdDisconnect.Name);
						if (flag)
						{
							ctr2.Enabled = false;
						}
						else
						{
							ctr2.Enabled = true;
						}
					}
				}
				finally
				{
					IEnumerator enumerator2;
					bool flag = enumerator2 is IDisposable;
					if (flag)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thực hiện ngắt kết nối CSDL\r\n" + ex.Message, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00011094 File Offset: 0x0000F494
		private void cmdClose_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_SQLServer != null;
				if (flag)
				{
					this.mv_SQLServer.DisConnect();
					this.mv_SQLServer = null;
				}
				this.Close();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x000110F4 File Offset: 0x0000F4F4
		private void cmdBackup_Click(object sender, EventArgs e)
		{
			bool @checked = this.optBackup.Checked;
			if (@checked)
			{
				this.BackUpDB();
			}
			else
			{
				this.RestoreDB();
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00011124 File Offset: 0x0000F524
		private void chkGetAccFromConfigFile_CheckedChanged(object sender, EventArgs e)
		{
			this.txtUser.Text = globalModule.gv_sSecretUID;
			this.txtPassword.Text = globalModule.gv_sSecretPWD;
			this.cmdConnect.Focus();
		}

		// Token: 0x04000086 RID: 134
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000087 RID: 135
		private SQLServerClass mv_SQLServer;

		// Token: 0x04000088 RID: 136
		private string strConnect;

		// Token: 0x0400008A RID: 138
		[AccessedThroughProperty("cmdPath_file")]
		private Button _cmdPath_file;

		// Token: 0x0400008B RID: 139
		[AccessedThroughProperty("txtFile")]
		private TextBox _txtFile;

		// Token: 0x0400008C RID: 140
		[AccessedThroughProperty("label4")]
		private Label _label4;

		// Token: 0x0400008D RID: 141
		[AccessedThroughProperty("txtServer_name")]
		private TextBox _txtServer_name;

		// Token: 0x0400008E RID: 142
		[AccessedThroughProperty("chkWindows")]
		private CheckBox _chkWindows;

		// Token: 0x0400008F RID: 143
		[AccessedThroughProperty("cmdDisconnect")]
		private Button _cmdDisconnect;

		// Token: 0x04000090 RID: 144
		[AccessedThroughProperty("cmdConnect")]
		private Button _cmdConnect;

		// Token: 0x04000091 RID: 145
		[AccessedThroughProperty("label3")]
		private Label _label3;

		// Token: 0x04000092 RID: 146
		[AccessedThroughProperty("label2")]
		private Label _label2;

		// Token: 0x04000093 RID: 147
		[AccessedThroughProperty("label1")]
		private Label _label1;

		// Token: 0x04000094 RID: 148
		[AccessedThroughProperty("txtPassword")]
		private TextBox _txtPassword;

		// Token: 0x04000095 RID: 149
		[AccessedThroughProperty("txtUser")]
		private TextBox _txtUser;

		// Token: 0x04000096 RID: 150
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x04000097 RID: 151
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x04000098 RID: 152
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x04000099 RID: 153
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x0400009A RID: 154
		[AccessedThroughProperty("cmdBackup")]
		private Button _cmdBackup;

		// Token: 0x0400009B RID: 155
		[AccessedThroughProperty("optRestore")]
		private RadioButton _optRestore;

		// Token: 0x0400009C RID: 156
		[AccessedThroughProperty("optBackup")]
		private RadioButton _optBackup;

		// Token: 0x0400009D RID: 157
		[AccessedThroughProperty("lstDBList")]
		private ListBox _lstDBList;

		// Token: 0x0400009E RID: 158
		[AccessedThroughProperty("chkGetAccFromConfigFile")]
		private CheckBox _chkGetAccFromConfigFile;

		// Token: 0x0400009F RID: 159
		[AccessedThroughProperty("grbBackUp")]
		private GroupBox _grbBackUp;

		// Token: 0x040000A0 RID: 160
		[AccessedThroughProperty("grbConnect")]
		private GroupBox _grbConnect;

		// Token: 0x040000A1 RID: 161
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;
	}
}
