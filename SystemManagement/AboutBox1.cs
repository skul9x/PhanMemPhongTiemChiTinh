using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000013 RID: 19
	[DesignerGenerated]
	public sealed partial class AboutBox1 : Form
	{
		// Token: 0x06000098 RID: 152 RVA: 0x00074B78 File Offset: 0x00072F78
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = AboutBox1.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = AboutBox1.__ENCList.Count == AboutBox1.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = AboutBox1.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = AboutBox1.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									AboutBox1.__ENCList[num] = AboutBox1.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						AboutBox1.__ENCList.RemoveRange(num, AboutBox1.__ENCList.Count - num);
						AboutBox1.__ENCList.Capacity = AboutBox1.__ENCList.Count;
					}
					AboutBox1.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600009B RID: 155 RVA: 0x000754A0 File Offset: 0x000738A0
		// (set) Token: 0x0600009C RID: 156 RVA: 0x000754B8 File Offset: 0x000738B8
		internal GroupBox GroupBox1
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600009D RID: 157 RVA: 0x000754C4 File Offset: 0x000738C4
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000754DC File Offset: 0x000738DC
		internal Label labelCopyright
		{
			[DebuggerNonUserCode]
			get
			{
				return this._labelCopyright;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._labelCopyright = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600009F RID: 159 RVA: 0x000754E8 File Offset: 0x000738E8
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00075500 File Offset: 0x00073900
		internal Button Button2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Button2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button2_Click);
				bool flag = this._Button2 != null;
				if (flag)
				{
					this._Button2.Click -= value2;
				}
				this._Button2 = value;
				flag = (this._Button2 != null);
				if (flag)
				{
					this._Button2.Click += value2;
				}
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00075560 File Offset: 0x00073960
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00075578 File Offset: 0x00073978
		internal Label labelCompanyName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._labelCompanyName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._labelCompanyName = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00075584 File Offset: 0x00073984
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x0007559C File Offset: 0x0007399C
		internal Label labelVersion
		{
			[DebuggerNonUserCode]
			get
			{
				return this._labelVersion;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._labelVersion = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000755A8 File Offset: 0x000739A8
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x000755C0 File Offset: 0x000739C0
		internal Label labelProductName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._labelProductName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._labelProductName = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000755CC File Offset: 0x000739CC
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000755E4 File Offset: 0x000739E4
		internal Label Label1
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x000755F0 File Offset: 0x000739F0
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00075608 File Offset: 0x00073A08
		internal Button cmdPrint
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdPrint;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.Button1_Click);
				bool flag = this._cmdPrint != null;
				if (flag)
				{
					this._cmdPrint.Click -= value2;
				}
				this._cmdPrint = value;
				flag = (this._cmdPrint != null);
				if (flag)
				{
					this._cmdPrint.Click += value2;
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00075668 File Offset: 0x00073A68
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00075680 File Offset: 0x00073A80
		internal PictureBox LogoPictureBox
		{
			[DebuggerNonUserCode]
			get
			{
				return this._LogoPictureBox;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._LogoPictureBox = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0007568C File Offset: 0x00073A8C
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000756A4 File Offset: 0x00073AA4
		internal TextBox textBoxDescription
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

		// Token: 0x060000AF RID: 175 RVA: 0x000756B0 File Offset: 0x00073AB0
		private void AboutBox1_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				this.Close();
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000756D4 File Offset: 0x00073AD4
		private void AboutBox1_Load(object sender, EventArgs e)
		{
			this.textBoxDescription.Text = "Văn phòng Hà Nội\r\nSố nhà 3/197, Phố Nam Dư, Phường Lĩnh Nam, Quận Hoàng Mai, Hà Nội\r\nĐT: 84 4 6434705 / 21 Fax: 84 4 6442376 \r\nE-mail: yourfriend20030@gmail.com \r\nVăn phòng TP. Hồ Chí Minh \r\nSố nhà 29/127 Ngõ Thông Phong\r\nĐT/Fax: 0904 648006 \r\nE-mail: yourfriend20030@yahoo.com";
			TextBox textBoxDescription = this.textBoxDescription;
			textBoxDescription.Text += "\r\nAuthor:\r\n   Đào Văn Cường(090 4648006).";
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00075714 File Offset: 0x00073B14
		private void OKButton_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00075720 File Offset: 0x00073B20
		public AboutBox1()
		{
			base.KeyDown += this.AboutBox1_KeyDown;
			base.Load += this.AboutBox1_Load;
			AboutBox1.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0007576C File Offset: 0x00073B6C
		private void Button2_Click(object sender, EventArgs e)
		{
			try
			{
				new Process
				{
					StartInfo = new ProcessStartInfo("MSInfo32.exe")
				}.Start();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x000757BC File Offset: 0x00073BBC
		private void Button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x04000033 RID: 51
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000035 RID: 53
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000036 RID: 54
		[AccessedThroughProperty("labelCopyright")]
		private Label _labelCopyright;

		// Token: 0x04000037 RID: 55
		[AccessedThroughProperty("Button2")]
		private Button _Button2;

		// Token: 0x04000038 RID: 56
		[AccessedThroughProperty("labelCompanyName")]
		private Label _labelCompanyName;

		// Token: 0x04000039 RID: 57
		[AccessedThroughProperty("labelVersion")]
		private Label _labelVersion;

		// Token: 0x0400003A RID: 58
		[AccessedThroughProperty("labelProductName")]
		private Label _labelProductName;

		// Token: 0x0400003B RID: 59
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400003C RID: 60
		[AccessedThroughProperty("cmdPrint")]
		private Button _cmdPrint;

		// Token: 0x0400003D RID: 61
		[AccessedThroughProperty("LogoPictureBox")]
		private PictureBox _LogoPictureBox;

		// Token: 0x0400003E RID: 62
		[AccessedThroughProperty("textBoxDescription")]
		private TextBox _textBoxDescription;
	}
}
