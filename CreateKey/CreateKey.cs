using System;
using System.Collections;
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
	// Token: 0x02000007 RID: 7
	[DesignerGenerated]
	internal partial class CreateKey : Form
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002B30 File Offset: 0x00001B30
		public CreateKey()
		{
			base.KeyDown += this.CreateKey_KeyDown;
			base.Load += this.Form1_Load;
			this.ChuoiGoc = "";
			this.pwd = "";
			this.InitializeComponent();
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000034E8 File Offset: 0x000024E8
		// (set) Token: 0x06000015 RID: 21 RVA: 0x000034FC File Offset: 0x000024FC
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00003508 File Offset: 0x00002508
		// (set) Token: 0x06000017 RID: 23 RVA: 0x0000351C File Offset: 0x0000251C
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00003528 File Offset: 0x00002528
		// (set) Token: 0x06000019 RID: 25 RVA: 0x0000353C File Offset: 0x0000253C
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
				this._txtKey = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00003548 File Offset: 0x00002548
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000355C File Offset: 0x0000255C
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00003568 File Offset: 0x00002568
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000357C File Offset: 0x0000257C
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00003588 File Offset: 0x00002588
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000359C File Offset: 0x0000259C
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000035A8 File Offset: 0x000025A8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000035BC File Offset: 0x000025BC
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00003610 File Offset: 0x00002610
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00003624 File Offset: 0x00002624
		internal virtual Button cmdDel
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdDel;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._cmdDel != null)
				{
					this._cmdDel.Click -= this.cmdDel_Click;
				}
				this._cmdDel = value;
				if (this._cmdDel != null)
				{
					this._cmdDel.Click += this.cmdDel_Click;
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00003678 File Offset: 0x00002678
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000368C File Offset: 0x0000268C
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000036E0 File Offset: 0x000026E0
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000036F4 File Offset: 0x000026F4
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00003700 File Offset: 0x00002700
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00003714 File Offset: 0x00002714
		internal virtual TextBox txtValue
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtValue;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._txtValue != null)
				{
					this._txtValue.TextChanged -= this.txtValue_TextChanged;
				}
				this._txtValue = value;
				if (this._txtValue != null)
				{
					this._txtValue.TextChanged += this.txtValue_TextChanged;
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00003768 File Offset: 0x00002768
		// (set) Token: 0x0600002B RID: 43 RVA: 0x0000377C File Offset: 0x0000277C
		internal virtual RadioButton optLis
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optLis;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._optLis != null)
				{
					this._optLis.CheckedChanged -= this.optLis_CheckedChanged;
					this._optLis.CheckedChanged -= this.RadioButton2_CheckedChanged;
				}
				this._optLis = value;
				if (this._optLis != null)
				{
					this._optLis.CheckedChanged += this.optLis_CheckedChanged;
					this._optLis.CheckedChanged += this.RadioButton2_CheckedChanged;
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00003800 File Offset: 0x00002800
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00003814 File Offset: 0x00002814
		internal virtual RadioButton RadioButton2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._RadioButton2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._RadioButton2 != null)
				{
					this._RadioButton2.CheckedChanged -= this.RadioButton2_CheckedChanged;
				}
				this._RadioButton2 = value;
				if (this._RadioButton2 != null)
				{
					this._RadioButton2.CheckedChanged += this.RadioButton2_CheckedChanged;
				}
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00003868 File Offset: 0x00002868
		// (set) Token: 0x0600002F RID: 47 RVA: 0x0000387C File Offset: 0x0000287C
		internal virtual RadioButton optRISlink
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optRISlink;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (this._optRISlink != null)
				{
					this._optRISlink.CheckedChanged -= this.RadioButton2_CheckedChanged;
				}
				this._optRISlink = value;
				if (this._optRISlink != null)
				{
					this._optRISlink.CheckedChanged += this.RadioButton2_CheckedChanged;
				}
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000038D0 File Offset: 0x000028D0
		private void CreateKey_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				this.Close();
			}
			if (e.KeyCode == Keys.Return)
			{
				this.ProcessTabKey(true);
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000038F4 File Offset: 0x000028F4
		private void Form1_Load(object sender, EventArgs e)
		{
			this.LoadKey();
			this.txtKey.ReadOnly = true;
			clsRegistry clsRegistry = new clsRegistry();
			if (this.optLis.Checked)
			{
				if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0)
				{
					this.cmdDel.Enabled = false;
				}
				else
				{
					this.cmdDel.Enabled = true;
				}
			}
			else if (this.optRISlink.Checked)
			{
				if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0)
				{
					this.cmdDel.Enabled = false;
				}
				else
				{
					this.cmdDel.Enabled = true;
				}
			}
			else if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0)
			{
				this.cmdDel.Enabled = false;
			}
			else
			{
				this.cmdDel.Enabled = true;
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003A00 File Offset: 0x00002A00
		private void LoadKey()
		{
			string text = "";
			Encrypt encrypt = new Encrypt("Rijndael");
			try
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(Interaction.GetObject("Winmgmts:{impersonationLevel=impersonate}", null), null, "InstancesOf", new object[]
				{
					"Win32_Processor"
				}, null, null, null));
				try
				{
					foreach (object obj in ((IEnumerable)objectValue))
					{
						object objectValue2 = RuntimeHelpers.GetObjectValue(obj);
						if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null))) & !Information.IsNothing(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null)))) && Operators.CompareString(Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null))), "", false) != 0)
						{
							text = Conversions.ToString(Operators.ConcatenateObject(text, NewLateBinding.LateGet(objectValue2, null, "ProcessorID", new object[0], null, null, null)));
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(Interaction.GetObject("Winmgmts:{impersonationLevel=impersonate}", null), null, "InstancesOf", new object[]
				{
					"Win32_PhysicalMedia"
				}, null, null, null));
				try
				{
					foreach (object obj2 in ((IEnumerable)objectValue))
					{
						object objectValue2 = RuntimeHelpers.GetObjectValue(obj2);
						if ((!Information.IsDBNull(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null))) & !Information.IsNothing(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null)))) && Operators.CompareString(Strings.Trim(Conversions.ToString(NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null))), "", false) != 0)
						{
							text = Conversions.ToString(Operators.ConcatenateObject(text, NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null)));
							this.pwd = Conversions.ToString(Operators.ConcatenateObject(this.pwd, NewLateBinding.LateGet(objectValue2, null, "SerialNumber", new object[0], null, null, null)));
						}
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				if ((text != null & !Information.IsDBNull(text)) && text.Length > 20)
				{
					text = text.Substring(0, 20);
				}
				encrypt.sPwd = this.pwd;
				this.LABLINK = text;
				this.DicomViewer = encrypt.Mahoa(text).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				this.RISLINK = encrypt.Mahoa(this.DicomViewer).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				if (this.DicomViewer.Length > 20)
				{
					this.DicomViewer = this.DicomViewer.Substring(0, 20);
				}
				if (this.RISLINK.Length > 20)
				{
					this.RISLINK = this.RISLINK.Substring(0, 20);
				}
				if (this.optLis.Checked)
				{
					this.txtValue.Text = text;
				}
				else if (this.optRISlink.Checked)
				{
					this.txtValue.Text = this.RISLINK;
				}
				else
				{
					this.txtValue.Text = this.DicomViewer;
				}
			}
			catch (Exception ex)
			{
				this.txtValue.Text = "150181KKyBB011183";
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00003E68 File Offset: 0x00002E68
		private void cmdRegister_Click(object sender, EventArgs e)
		{
			try
			{
				clsRegistry clsRegistry = new clsRegistry();
				if (this.optLis.Checked)
				{
					Interaction.SaveSetting("VietBaJSC", "LABLINK", "REGKEY", this.txtKey.Text.Trim());
					if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
				else if (this.optRISlink.Checked)
				{
					Interaction.SaveSetting("VietBaJSC", "RISLINK", "REGKEY", this.txtKey.Text.Trim());
					if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
				else
				{
					Interaction.SaveSetting("VietBaJSC", "DICOM", "REGKEY", this.txtKey.Text.Trim());
					if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
				MessageBox.Show("Đã tạo khóa thành công cho ứng dụng của bạn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00004010 File Offset: 0x00003010
		private void cmdDel_Click(object sender, EventArgs e)
		{
			try
			{
				clsRegistry clsRegistry = new clsRegistry();
				if (this.optLis.Checked)
				{
					Interaction.DeleteSetting("VietBaJSC", "LABLINK", "REGKEY");
					if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
				else if (this.optRISlink.Checked)
				{
					Interaction.DeleteSetting("VietBaJSC", "RISLINK", "REGKEY");
					if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
				else
				{
					try
					{
						Interaction.DeleteSetting("VBITJSC", "DICOM", "FIRSTIME");
					}
					catch (Exception ex)
					{
					}
					Interaction.DeleteSetting("VietBaJSC", "DICOM", "REGKEY");
					if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
				MessageBox.Show("Đã xóa khóa của ứng dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000041C4 File Offset: 0x000031C4
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000036 RID: 54 RVA: 0x000041CC File Offset: 0x000031CC
		private void txtValue_TextChanged(object sender, EventArgs e)
		{
			Encrypt encrypt = new Encrypt("Rijndael");
			this.txtKey.Text = encrypt.Mahoa(this.txtValue.Text.Trim()).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "");
			if ((this.txtKey.Text != null & !Information.IsDBNull(this.txtKey.Text)) && this.txtKey.Text.Length > 20)
			{
				this.txtKey.Text = this.txtKey.Text.Substring(0, 20);
			}
			this.txtKey.Text = this.txtKey.Text.ToUpper();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x000042C4 File Offset: 0x000032C4
		private void RadioButton2_CheckedChanged(object sender, EventArgs e)
		{
			if (this.optLis.Checked)
			{
				this.txtValue.Text = this.LABLINK;
			}
			else if (this.optRISlink.Checked)
			{
				this.txtValue.Text = this.RISLINK;
			}
			else
			{
				this.txtValue.Text = this.DicomViewer;
			}
			if (this.RadioButton2.Checked)
			{
				this.txtValue.MaxLength = 30;
			}
			else
			{
				this.txtValue.MaxLength = 20;
			}
			this.txtKey.ReadOnly = true;
			clsRegistry clsRegistry = new clsRegistry();
			if (this.optLis.Checked)
			{
				if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0)
				{
					this.cmdDel.Enabled = false;
				}
				else
				{
					this.cmdDel.Enabled = true;
				}
			}
			else if (this.optRISlink.Checked)
			{
				if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0)
				{
					this.cmdDel.Enabled = false;
				}
				else
				{
					this.cmdDel.Enabled = true;
				}
			}
			else if (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0)
			{
				this.cmdDel.Enabled = false;
			}
			else
			{
				this.cmdDel.Enabled = true;
			}
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00004444 File Offset: 0x00003444
		private void optLis_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x04000007 RID: 7
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000008 RID: 8
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000009 RID: 9
		[AccessedThroughProperty("txtKey")]
		private TextBox _txtKey;

		// Token: 0x0400000A RID: 10
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x0400000B RID: 11
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x0400000C RID: 12
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400000D RID: 13
		[AccessedThroughProperty("cmdRegister")]
		private Button _cmdRegister;

		// Token: 0x0400000E RID: 14
		[AccessedThroughProperty("cmdDel")]
		private Button _cmdDel;

		// Token: 0x0400000F RID: 15
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000010 RID: 16
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000011 RID: 17
		[AccessedThroughProperty("txtValue")]
		private TextBox _txtValue;

		// Token: 0x04000012 RID: 18
		[AccessedThroughProperty("optLis")]
		private RadioButton _optLis;

		// Token: 0x04000013 RID: 19
		[AccessedThroughProperty("RadioButton2")]
		private RadioButton _RadioButton2;

		// Token: 0x04000014 RID: 20
		[AccessedThroughProperty("optRISlink")]
		private RadioButton _optRISlink;

		// Token: 0x04000015 RID: 21
		private string ChuoiGoc;

		// Token: 0x04000016 RID: 22
		private string DicomViewer;

		// Token: 0x04000017 RID: 23
		private string RISLINK;

		// Token: 0x04000018 RID: 24
		private string LABLINK;

		// Token: 0x04000019 RID: 25
		private string pwd;
	}
}
