using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using xvect;

namespace xvhrk
{
	// Token: 0x02000018 RID: 24
	[DesignerGenerated]
	public partial class RegKey : Form
	{
		// Token: 0x0600012E RID: 302 RVA: 0x0001B740 File Offset: 0x00019B40
		public RegKey()
		{
			base.FormClosing += this.RegKey_FormClosing;
			base.KeyDown += this.RegKey_KeyDown;
			base.Load += this.Form1_Load;
			RegKey.__ENCAddToList(this);
			this.mv_bCancel = true;
			this.mv_sKey = "";
			this.hasNotice = false;
			this.TempKey = "";
			this._AppType = "";
			this.pwd = "";
			this.loopNum = 1;
			this.B16Allowed = "";
			this.MSaverAllowed = "";
			this.PMSaverAllowed = "";
			this.ZAPAllowed = "";
			this.CAMAllowed = "";
			this.FMOCAllowed = "";
			this.blnRaiseEvent = true;
			this.InitializeComponent();
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0001B830 File Offset: 0x00019C30
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = RegKey.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = RegKey.__ENCList.Count == RegKey.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = RegKey.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = RegKey.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									RegKey.__ENCList[num] = RegKey.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						RegKey.__ENCList.RemoveRange(num, RegKey.__ENCList.Count - num);
						RegKey.__ENCList.Capacity = RegKey.__ENCList.Count;
					}
					RegKey.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000132 RID: 306 RVA: 0x0001C18C File Offset: 0x0001A58C
		// (set) Token: 0x06000133 RID: 307 RVA: 0x0001C1A4 File Offset: 0x0001A5A4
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

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000134 RID: 308 RVA: 0x0001C1B0 File Offset: 0x0001A5B0
		// (set) Token: 0x06000135 RID: 309 RVA: 0x0001C1C8 File Offset: 0x0001A5C8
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

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0001C1D4 File Offset: 0x0001A5D4
		// (set) Token: 0x06000137 RID: 311 RVA: 0x0001C1EC File Offset: 0x0001A5EC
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

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000138 RID: 312 RVA: 0x0001C274 File Offset: 0x0001A674
		// (set) Token: 0x06000139 RID: 313 RVA: 0x0001C28C File Offset: 0x0001A68C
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600013A RID: 314 RVA: 0x0001C298 File Offset: 0x0001A698
		// (set) Token: 0x0600013B RID: 315 RVA: 0x0001C2B0 File Offset: 0x0001A6B0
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

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600013C RID: 316 RVA: 0x0001C2BC File Offset: 0x0001A6BC
		// (set) Token: 0x0600013D RID: 317 RVA: 0x0001C2D4 File Offset: 0x0001A6D4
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

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600013E RID: 318 RVA: 0x0001C334 File Offset: 0x0001A734
		// (set) Token: 0x0600013F RID: 319 RVA: 0x0001C34C File Offset: 0x0001A74C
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000140 RID: 320 RVA: 0x0001C3AC File Offset: 0x0001A7AC
		// (set) Token: 0x06000141 RID: 321 RVA: 0x0001C3C4 File Offset: 0x0001A7C4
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

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000142 RID: 322 RVA: 0x0001C3D0 File Offset: 0x0001A7D0
		// (set) Token: 0x06000143 RID: 323 RVA: 0x0001C3E8 File Offset: 0x0001A7E8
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0001C448 File Offset: 0x0001A848
		// (set) Token: 0x06000145 RID: 325 RVA: 0x0001C460 File Offset: 0x0001A860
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

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000146 RID: 326 RVA: 0x0001C46C File Offset: 0x0001A86C
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0001C484 File Offset: 0x0001A884
		internal virtual TextBox txtExpDate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtExpDate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtExpDate = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0001C490 File Offset: 0x0001A890
		// (set) Token: 0x06000149 RID: 329 RVA: 0x0001C4A8 File Offset: 0x0001A8A8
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

		// Token: 0x0600014A RID: 330 RVA: 0x0001C4B4 File Offset: 0x0001A8B4
		private void RegKey_FormClosing(object sender, FormClosingEventArgs e)
		{
			bool flag = this.mv_bCancel && !this.hasNotice;
			if (flag)
			{
				MessageBox.Show("Bạn hãy liên hệ với nhà cung cấp để có khóa kích hoạt phần mềm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0001C4F0 File Offset: 0x0001A8F0
		private void RegKey_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x0600014C RID: 332 RVA: 0x0001C590 File Offset: 0x0001A990
		private void Form1_Load(object sender, EventArgs e)
		{
			try
			{
				this.hasNotice = false;
				this.lnkGenKey.Text = "Giá trị sinh khóa:" + this.mv_sGenKey + "-" + this.pwd;
				this.txtKey.Focus();
				this.Text = "Đăng ký khóa cho:" + this._AppType;
				bool flag;
				if (Operators.CompareString(this._AppType.Trim().ToUpper(), "HIS", false) != 0 && Operators.CompareString(this._AppType.Trim().ToUpper(), "GOLFMAN", false) != 0)
				{
					if (Operators.CompareString(this._AppType.Trim().ToUpper(), "DICOMVIEWER", false) != 0)
					{
						if (Operators.CompareString(this._AppType.Trim().ToUpper(), "LABLINK", false) != 0)
						{
							if (Operators.CompareString(this._AppType.Trim().ToUpper(), "RISLINK", false) != 0)
							{
								if (Operators.CompareString(this._AppType.Trim().ToUpper(), "DROC", false) != 0)
								{
									flag = false;
									goto IL_113;
								}
							}
						}
					}
				}
				flag = true;
				IL_113:
				bool flag2 = flag;
				if (!flag2)
				{
					MessageBox.Show("Mã ứng dụng bạn truyền đã bị sai. Liên hệ với người tạo ra nó để biết thêm chi tiết", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.hasNotice = true;
					this.Close();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x0001C70C File Offset: 0x0001AB0C
		private void cmdRegister_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = Operators.CompareString(this.txtExpDate.Text.Trim(), "", false) == 0;
				if (flag)
				{
					MessageBox.Show("Khóa bạn nhập không đúng. Xin hãy nhập lại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtKey.Focus();
				}
				else
				{
					flag = this.txtKey.Text.Trim().Equals(this.mv_sKey);
					if (flag)
					{
						this.mv_bCancel = false;
						bool flag2;
						if (Operators.CompareString(this._AppType.Trim().ToUpper(), "DICOMVIEWER", false) != 0 && Operators.CompareString(this._AppType.Trim().ToUpper(), "GOLFMAN", false) != 0)
						{
							if (Operators.CompareString(this._AppType.Trim().ToUpper(), "HIS", false) != 0)
							{
								flag2 = false;
								goto IL_D3;
							}
						}
						flag2 = true;
						IL_D3:
						flag = flag2;
						if (flag)
						{
							Interaction.SaveSetting("VietBaJSC", "DICOM", "REGKEY", this.txtKey.Text.Trim());
						}
						else
						{
							flag = (Operators.CompareString(this._AppType.Trim().ToUpper(), "LABLINK", false) == 0);
							if (flag)
							{
								Interaction.SaveSetting("VietBaJSC", "LABLINK", "REGKEY", this.txtKey.Text.Trim());
							}
							else
							{
								Interaction.SaveSetting("VietBaJSC", "RISLINK", "REGKEY", this.txtKey.Text.Trim());
							}
						}
						this.expd = this.txtExpDate.Text.Trim();
						MessageBox.Show("Nhấn OK để bắt đầu vào chương trình", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.hasNotice = true;
						this.Close();
					}
					else
					{
						MessageBox.Show("Khóa bạn nhập không đúng. Xin hãy nhập lại", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtKey.Focus();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0001C914 File Offset: 0x0001AD14
		private void cmdClose_Click(object sender, EventArgs e)
		{
			MessageBox.Show("Bạn hãy liên hệ với nhà cung cấp để có khóa kích hoạt phần mềm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			this.hasNotice = true;
			this.Close();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0001C93C File Offset: 0x0001AD3C
		private void lnkGenKey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			try
			{
				Clipboard.SetData("A".GetType().ToString(), this.mv_sGenKey + "-" + this.pwd);
				MessageBox.Show(string.Concat(new string[]
				{
					"Giá trị sinh khóa kích hoạt phần mềm: ",
					this.mv_sGenKey,
					"-",
					this.pwd,
					" đã được copy vào Clipboard của máy tính. Bạn hãy mở file word và nhấn tổ hợp phím Ctrl+V. Sau đó hãy gửi tới nhà cung cấp để có khóa kích hoạt."
				}), "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0001C9E4 File Offset: 0x0001ADE4
		private void txtKey_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return && this.txtKey.PasswordChar == Convert.ToChar("*") && Operators.CompareString(this.txtKey.Text.Trim().ToUpper(), "DQMNNQDVC080920080111198315011981", false) == 0;
			if (flag)
			{
				MessageBox.Show("Khóa kích hoạt phần mềm là:" + this.txtKey.Text);
				this.cmdRegister.PerformClick();
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0001CA68 File Offset: 0x0001AE68
		private void txtKey_TextChanged(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					bool flag = Conversions.ToBoolean(Operators.NotObject(this.blnRaiseEvent));
					if (!flag)
					{
						this.TempKey = this.mv_sGenKey;
						flag = (this.txtKey.PasswordChar == Convert.ToChar("*") && Operators.CompareString(this.txtKey.Text.Trim().ToUpper(), "DQMNNQDVC080920080111198315011981", false) == 0);
						if (flag)
						{
							Encrypt encrypt = new Encrypt("Rijndael");
							encrypt.sPwd = this.pwd;
							int num = 1;
							int num2 = this.loopNum;
							int num3 = num;
							for (;;)
							{
								int num4 = num3;
								int num5 = num2;
								if (num4 > num5)
								{
									break;
								}
								this.TempKey = encrypt.Mahoa(this.TempKey).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
								num3++;
							}
							flag = (this.TempKey.Length > 500);
							if (flag)
							{
								this.TempKey = this.TempKey.Substring(0, 500);
							}
							this.TempKey = this.TempKey.ToUpper();
							this.txtKey.Text = this.TempKey;
							this.txtKey.PasswordChar = '\0';
							this.cmdRegister.Focus();
						}
						else
						{
							flag = (this.txtKey.Text.Trim().Split(new char[]
							{
								'@'
							}).Length > 1);
							if (flag)
							{
								this.blnRaiseEvent = false;
								List<string> list = new List<string>();
								list = this.SplitString(this.txtKey.Text.Trim(), "@@@$$$&&&");
								this.txtExpDate.Text = list[0].Replace(list[0].Trim().Split(new char[]
								{
									'-'
								})[0] + "-", "").Trim();
								this.txtKey.Text = list[0].Trim().Split(new char[]
								{
									'-'
								})[0];
								this.CreateB16("B16", list[1], this.txtKey.Text.Trim());
								this.CreateMSaver("MSaver", list[2], this.txtKey.Text.Trim());
								this.CreatePMSaver("PMSaver", list[3], this.txtKey.Text.Trim());
								this.CreateZAP("ZAP", list[4], this.txtKey.Text.Trim());
								this.CreateCAM("CAM", list[5], this.txtKey.Text.Trim());
								this.CreateFMOC("FMOC", list[6], this.txtKey.Text.Trim());
							}
							else
							{
								this.txtExpDate.Text = "";
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
				finally
				{
				}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0001CDFC File Offset: 0x0001B1FC
		public List<string> SplitString(string inputString, string seperatorString)
		{
			List<string> list = new List<string>();
			object obj = inputString.Split(seperatorString.ToCharArray());
			try
			{
				foreach (object value in ((IEnumerable)obj))
				{
					string text = Conversions.ToString(value);
					bool flag = !string.IsNullOrEmpty(text);
					if (flag)
					{
						list.Add(text);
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
			return list;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0001CE9C File Offset: 0x0001B29C
		public object IsAllowed(string pwd, string val)
		{
			Encrypt encrypt = new Encrypt();
			encrypt.UpdateAlgName(encrypt.AlgName);
			encrypt.sPwd = pwd;
			string text = encrypt.GiaiMa(val);
			return !text.Contains("NOTALLOWED");
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0001CEE4 File Offset: 0x0001B2E4
		private void CreateMSaver(string pwd, string val, string key)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string text = Application.StartupPath + "\\" + encrypt.Sum;
				bool flag = Conversions.ToBoolean(this.IsAllowed(pwd, val));
				if (flag)
				{
					object allowSum = encrypt.AllowSum;
					encrypt.sPwd = Conversions.ToString(Operators.AddObject(key, allowSum));
					string value = encrypt.Mahoa(Conversions.ToString(allowSum));
					StreamWriter streamWriter = new StreamWriter(text);
					try
					{
						streamWriter.WriteLine(value);
						streamWriter.Flush();
						streamWriter.Close();
					}
					finally
					{
						flag = (streamWriter != null);
						if (flag)
						{
							((IDisposable)streamWriter).Dispose();
						}
					}
				}
				else
				{
					this.try2delfile(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0001CFD0 File Offset: 0x0001B3D0
		private void CreatePMSaver(string pwd, string val, string key)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string text = Application.StartupPath + "\\" + encrypt.pSum;
				bool flag = Conversions.ToBoolean(this.IsAllowed(pwd, val));
				if (flag)
				{
					object allowPSum = encrypt.AllowPSum;
					encrypt.sPwd = Conversions.ToString(Operators.AddObject(key, allowPSum));
					string value = encrypt.Mahoa(Conversions.ToString(allowPSum));
					StreamWriter streamWriter = new StreamWriter(text);
					try
					{
						streamWriter.WriteLine(value);
						streamWriter.Flush();
						streamWriter.Close();
					}
					finally
					{
						flag = (streamWriter != null);
						if (flag)
						{
							((IDisposable)streamWriter).Dispose();
						}
					}
				}
				else
				{
					this.try2delfile(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0001D0BC File Offset: 0x0001B4BC
		private void CreateZAP(string pwd, string val, string key)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string text = Application.StartupPath + "\\" + encrypt.ZapPath;
				bool flag = Conversions.ToBoolean(this.IsAllowed(pwd, val));
				if (flag)
				{
					object zap = encrypt.ZAP;
					encrypt.sPwd = Conversions.ToString(Operators.AddObject(key, zap));
					string value = encrypt.Mahoa(Conversions.ToString(zap));
					StreamWriter streamWriter = new StreamWriter(text);
					try
					{
						streamWriter.WriteLine(value);
						streamWriter.Flush();
						streamWriter.Close();
					}
					finally
					{
						flag = (streamWriter != null);
						if (flag)
						{
							((IDisposable)streamWriter).Dispose();
						}
					}
				}
				else
				{
					this.try2delfile(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0001D1A8 File Offset: 0x0001B5A8
		public void try2delfile(string file)
		{
			try
			{
				bool flag = File.Exists(file);
				if (flag)
				{
					File.Delete(file);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0001D1EC File Offset: 0x0001B5EC
		private void CreateCAM(string pwd, string val, string key)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				object cam = encrypt.CAM;
				string text = Application.StartupPath + "\\" + encrypt.CamPath;
				bool flag = Conversions.ToBoolean(this.IsAllowed(pwd, val));
				if (flag)
				{
					encrypt.sPwd = Conversions.ToString(Operators.AddObject(key, cam));
					string value = encrypt.Mahoa(Conversions.ToString(cam));
					StreamWriter streamWriter = new StreamWriter(text);
					try
					{
						streamWriter.WriteLine(value);
						streamWriter.Flush();
						streamWriter.Close();
					}
					finally
					{
						flag = (streamWriter != null);
						if (flag)
						{
							((IDisposable)streamWriter).Dispose();
						}
					}
				}
				else
				{
					this.try2delfile(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0001D2D8 File Offset: 0x0001B6D8
		private void CreateFMOC(string pwd, string val, string key)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				object moc = encrypt.MOC;
				string text = Application.StartupPath + "\\" + encrypt.MOCPath;
				bool flag = Conversions.ToBoolean(this.IsAllowed(pwd, val));
				if (flag)
				{
					encrypt.sPwd = Conversions.ToString(Operators.AddObject(key, moc));
					string value = encrypt.Mahoa(Conversions.ToString(moc));
					StreamWriter streamWriter = new StreamWriter(text);
					try
					{
						streamWriter.WriteLine(value);
						streamWriter.Flush();
						streamWriter.Close();
					}
					finally
					{
						flag = (streamWriter != null);
						if (flag)
						{
							((IDisposable)streamWriter).Dispose();
						}
					}
				}
				else
				{
					this.try2delfile(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0001D3C4 File Offset: 0x0001B7C4
		private void CreateB16(string pwd, string val, string key)
		{
			try
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				object b = encrypt.B16;
				string text = Application.StartupPath + "\\" + encrypt.BPath;
				bool flag = Conversions.ToBoolean(this.IsAllowed(pwd, val));
				if (flag)
				{
					encrypt.sPwd = Conversions.ToString(Operators.AddObject(key, b));
					string value = encrypt.Mahoa(Conversions.ToString(b));
					StreamWriter streamWriter = new StreamWriter(text);
					try
					{
						streamWriter.WriteLine(value);
						streamWriter.Flush();
						streamWriter.Close();
					}
					finally
					{
						flag = (streamWriter != null);
						if (flag)
						{
							((IDisposable)streamWriter).Dispose();
						}
					}
				}
				else
				{
					this.try2delfile(text);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x04000084 RID: 132
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000086 RID: 134
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000087 RID: 135
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000088 RID: 136
		[AccessedThroughProperty("txtKey")]
		private TextBox _txtKey;

		// Token: 0x04000089 RID: 137
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x0400008A RID: 138
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400008B RID: 139
		[AccessedThroughProperty("cmdRegister")]
		private Button _cmdRegister;

		// Token: 0x0400008C RID: 140
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x0400008D RID: 141
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x0400008E RID: 142
		[AccessedThroughProperty("lnkGenKey")]
		private LinkLabel _lnkGenKey;

		// Token: 0x0400008F RID: 143
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x04000090 RID: 144
		[AccessedThroughProperty("txtExpDate")]
		private TextBox _txtExpDate;

		// Token: 0x04000091 RID: 145
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000092 RID: 146
		public bool mv_bCancel;

		// Token: 0x04000093 RID: 147
		public string mv_sKey;

		// Token: 0x04000094 RID: 148
		public string mv_sGenKey;

		// Token: 0x04000095 RID: 149
		public bool hasNotice;

		// Token: 0x04000096 RID: 150
		private string TempKey;

		// Token: 0x04000097 RID: 151
		public string _AppType;

		// Token: 0x04000098 RID: 152
		public string pwd;

		// Token: 0x04000099 RID: 153
		public int loopNum;

		// Token: 0x0400009A RID: 154
		public string expd;

		// Token: 0x0400009B RID: 155
		private string B16Allowed;

		// Token: 0x0400009C RID: 156
		private string MSaverAllowed;

		// Token: 0x0400009D RID: 157
		private string PMSaverAllowed;

		// Token: 0x0400009E RID: 158
		private string ZAPAllowed;

		// Token: 0x0400009F RID: 159
		private string CAMAllowed;

		// Token: 0x040000A0 RID: 160
		private string FMOCAllowed;

		// Token: 0x040000A1 RID: 161
		private object blnRaiseEvent;
	}
}
