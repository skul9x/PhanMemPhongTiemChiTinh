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
	// Token: 0x0200001A RID: 26
	[DesignerGenerated]
	public partial class VBRegister : Form
	{
		// Token: 0x0600015E RID: 350 RVA: 0x0001D4C0 File Offset: 0x0001B8C0
		public VBRegister()
		{
			base.Load += this.Form1_Load;
			base.FormClosing += this.VBRegister_FormClosing;
			base.KeyDown += this.VBRegister_KeyDown;
			VBRegister.__ENCAddToList(this);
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

		// Token: 0x0600015F RID: 351 RVA: 0x0001D584 File Offset: 0x0001B984
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = VBRegister.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = VBRegister.__ENCList.Count == VBRegister.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = VBRegister.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = VBRegister.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									VBRegister.__ENCList[num] = VBRegister.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						VBRegister.__ENCList.RemoveRange(num, VBRegister.__ENCList.Count - num);
						VBRegister.__ENCList.Capacity = VBRegister.__ENCList.Count;
					}
					VBRegister.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000162 RID: 354 RVA: 0x0001E234 File Offset: 0x0001C634
		// (set) Token: 0x06000163 RID: 355 RVA: 0x0001E24C File Offset: 0x0001C64C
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

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0001E2D4 File Offset: 0x0001C6D4
		// (set) Token: 0x06000165 RID: 357 RVA: 0x0001E2EC File Offset: 0x0001C6EC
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

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000166 RID: 358 RVA: 0x0001E2F8 File Offset: 0x0001C6F8
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0001E310 File Offset: 0x0001C710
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

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0001E370 File Offset: 0x0001C770
		// (set) Token: 0x06000169 RID: 361 RVA: 0x0001E388 File Offset: 0x0001C788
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

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600016A RID: 362 RVA: 0x0001E3E8 File Offset: 0x0001C7E8
		// (set) Token: 0x0600016B RID: 363 RVA: 0x0001E400 File Offset: 0x0001C800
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

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0001E460 File Offset: 0x0001C860
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0001E478 File Offset: 0x0001C878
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

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0001E484 File Offset: 0x0001C884
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0001E49C File Offset: 0x0001C89C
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

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0001E4A8 File Offset: 0x0001C8A8
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0001E4C0 File Offset: 0x0001C8C0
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

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0001E4CC File Offset: 0x0001C8CC
		// (set) Token: 0x06000173 RID: 371 RVA: 0x0001E4E4 File Offset: 0x0001C8E4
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

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0001E544 File Offset: 0x0001C944
		// (set) Token: 0x06000175 RID: 373 RVA: 0x0001E55C File Offset: 0x0001C95C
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

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0001E5BC File Offset: 0x0001C9BC
		// (set) Token: 0x06000177 RID: 375 RVA: 0x0001E5D4 File Offset: 0x0001C9D4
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0001E5E0 File Offset: 0x0001C9E0
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0001E5F8 File Offset: 0x0001C9F8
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0001E604 File Offset: 0x0001CA04
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0001E61C File Offset: 0x0001CA1C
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
				PaintEventHandler value2 = new PaintEventHandler(this.Panel1_Paint);
				bool flag = this._Panel1 != null;
				if (flag)
				{
					this._Panel1.Paint -= value2;
				}
				this._Panel1 = value;
				flag = (this._Panel1 != null);
				if (flag)
				{
					this._Panel1.Paint += value2;
				}
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0001E67C File Offset: 0x0001CA7C
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0001E694 File Offset: 0x0001CA94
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0001E6F4 File Offset: 0x0001CAF4
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0001E70C File Offset: 0x0001CB0C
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

		// Token: 0x06000180 RID: 384 RVA: 0x0001E76C File Offset: 0x0001CB6C
		private void VBRegister_FormClosing(object sender, FormClosingEventArgs e)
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
					MessageBox.Show("Thanks! ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x0001E7C4 File Offset: 0x0001CBC4
		private void VBRegister_KeyDown(object sender, KeyEventArgs e)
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

		// Token: 0x06000182 RID: 386 RVA: 0x0001E864 File Offset: 0x0001CC64
		private void Form1_Load(object sender, EventArgs e)
		{
			try
			{
				this.hasNotice = false;
				this.lnkGenKey.Text = "Genkey";
				this.txtKey.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0001E8BC File Offset: 0x0001CCBC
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
					this.lblRegSuccess.Text = "Success.Pls press continue";
					this.hasNotice = true;
				}
				else
				{
					MessageBox.Show("Your key is not valid", "warning", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtKey.Focus();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x0001E9B8 File Offset: 0x0001CDB8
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
				MessageBox.Show("Thanks. See you again", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.hasNotice = true;
				this.Close();
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0001EA0C File Offset: 0x0001CE0C
		private void lnkGenKey_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			try
			{
				Clipboard.SetData("A".GetType().ToString(), this.mv_sGenKey);
				MessageBox.Show("Ctrl+V to copy value and send to us", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000186 RID: 390 RVA: 0x0001EA6C File Offset: 0x0001CE6C
		private void txtKey_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return && this.txtKey.PasswordChar == Convert.ToChar("*") && Operators.CompareString(this.txtKey.Text.Trim().ToUpper(), this.sv_oEncrypt.Fam_PWD, false) == 0;
			if (flag)
			{
				MessageBox.Show("Your activate key is:" + this.txtKey.Text);
				this.cmdRegister.PerformClick();
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x0001EAF8 File Offset: 0x0001CEF8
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

		// Token: 0x06000188 RID: 392 RVA: 0x0001EB38 File Offset: 0x0001CF38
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

		// Token: 0x06000189 RID: 393 RVA: 0x0001EC84 File Offset: 0x0001D084
		private void cmdNext_Click(object sender, EventArgs e)
		{
			this.hasNotice = true;
			this.Close();
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0001EC98 File Offset: 0x0001D098
		private void cmdClose2_Click(object sender, EventArgs e)
		{
			this.cmdClose_Click(this.cmdClose, e);
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0001ECAC File Offset: 0x0001D0AC
		private void txtexpd_TextChanged(object sender, EventArgs e)
		{
			this.txtExpValue.Text = this.getValidValue(this.txtexpd.Text.Trim());
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0001ECD4 File Offset: 0x0001D0D4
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

		// Token: 0x0600018D RID: 397 RVA: 0x0001EDF8 File Offset: 0x0001D1F8
		private void Panel1_Paint(object sender, PaintEventArgs e)
		{
		}

		// Token: 0x040000A5 RID: 165
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x040000A7 RID: 167
		[AccessedThroughProperty("txtKey")]
		private TextBox _txtKey;

		// Token: 0x040000A8 RID: 168
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x040000A9 RID: 169
		[AccessedThroughProperty("cmdRegister")]
		private Button _cmdRegister;

		// Token: 0x040000AA RID: 170
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x040000AB RID: 171
		[AccessedThroughProperty("lnkGenKey")]
		private LinkLabel _lnkGenKey;

		// Token: 0x040000AC RID: 172
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x040000AD RID: 173
		[AccessedThroughProperty("txtExpValue")]
		private TextBox _txtExpValue;

		// Token: 0x040000AE RID: 174
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x040000AF RID: 175
		[AccessedThroughProperty("cmdBrowseLicfile")]
		private Button _cmdBrowseLicfile;

		// Token: 0x040000B0 RID: 176
		[AccessedThroughProperty("cmdNext")]
		private Button _cmdNext;

		// Token: 0x040000B1 RID: 177
		[AccessedThroughProperty("lblRegSuccess")]
		private Label _lblRegSuccess;

		// Token: 0x040000B2 RID: 178
		[AccessedThroughProperty("pnlReg")]
		private Panel _pnlReg;

		// Token: 0x040000B3 RID: 179
		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		// Token: 0x040000B4 RID: 180
		[AccessedThroughProperty("cmdClose2")]
		private Button _cmdClose2;

		// Token: 0x040000B5 RID: 181
		[AccessedThroughProperty("txtexpd")]
		private TextBox _txtexpd;

		// Token: 0x040000B6 RID: 182
		public bool mv_bCancel;

		// Token: 0x040000B7 RID: 183
		public string mv_sKey;

		// Token: 0x040000B8 RID: 184
		public string mv_sGenKey;

		// Token: 0x040000B9 RID: 185
		public bool hasNotice;

		// Token: 0x040000BA RID: 186
		private string TempKey;

		// Token: 0x040000BB RID: 187
		public string _AppType;

		// Token: 0x040000BC RID: 188
		public string pwd;

		// Token: 0x040000BD RID: 189
		public int loopNum;

		// Token: 0x040000BE RID: 190
		public string expd;

		// Token: 0x040000BF RID: 191
		private Encrypt sv_oEncrypt;

		// Token: 0x040000C0 RID: 192
		public AppEnum.AppName _AppName;

		// Token: 0x040000C1 RID: 193
		private object blnRaiseEvent;
	}
}
