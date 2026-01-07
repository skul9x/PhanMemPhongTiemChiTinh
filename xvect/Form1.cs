using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace xvect
{
	// Token: 0x02000008 RID: 8
	[DesignerGenerated]
	public partial class Form1 : Form
	{
		// Token: 0x0600001F RID: 31 RVA: 0x00002B64 File Offset: 0x00000F64
		[DebuggerNonUserCode]
		public Form1()
		{
			Form1.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002B7C File Offset: 0x00000F7C
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = Form1.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = Form1.__ENCList.Count == Form1.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = Form1.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = Form1.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									Form1.__ENCList[num] = Form1.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						Form1.__ENCList.RemoveRange(num, Form1.__ENCList.Count - num);
						Form1.__ENCList.Capacity = Form1.__ENCList.Count;
					}
					Form1.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00003604 File Offset: 0x00001A04
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000361C File Offset: 0x00001A1C
		internal virtual Label lbldbpwd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lbldbpwd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lbldbpwd = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00003628 File Offset: 0x00001A28
		// (set) Token: 0x06000026 RID: 38 RVA: 0x00003640 File Offset: 0x00001A40
		internal virtual Label lblSum
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblSum;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblSum = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000027 RID: 39 RVA: 0x0000364C File Offset: 0x00001A4C
		// (set) Token: 0x06000028 RID: 40 RVA: 0x00003664 File Offset: 0x00001A64
		internal virtual Label lblpSum
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblpSum;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblpSum = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00003670 File Offset: 0x00001A70
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00003688 File Offset: 0x00001A88
		internal virtual Label lblAlgorithsm
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblAlgorithsm;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblAlgorithsm = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00003694 File Offset: 0x00001A94
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000036AC File Offset: 0x00001AAC
		internal virtual Label lblAllowSum
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblAllowSum;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblAllowSum = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000036B8 File Offset: 0x00001AB8
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000036D0 File Offset: 0x00001AD0
		internal virtual Label lblAllowpSum
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblAllowpSum;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblAllowpSum = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000036DC File Offset: 0x00001ADC
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000036F4 File Offset: 0x00001AF4
		internal virtual Label lblCropAndMark
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblCropAndMark;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblCropAndMark = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00003700 File Offset: 0x00001B00
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00003718 File Offset: 0x00001B18
		internal virtual Label lblWYSIWYG
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblWYSIWYG;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblWYSIWYG = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00003724 File Offset: 0x00001B24
		// (set) Token: 0x06000034 RID: 52 RVA: 0x0000373C File Offset: 0x00001B3C
		internal virtual Label lblZap
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblZap;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblZap = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00003748 File Offset: 0x00001B48
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00003760 File Offset: 0x00001B60
		internal virtual Label lblCam
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblCam;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblCam = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000376C File Offset: 0x00001B6C
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00003784 File Offset: 0x00001B84
		internal virtual Label lblFreeMemoryOnCell
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblFreeMemoryOnCell;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblFreeMemoryOnCell = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003790 File Offset: 0x00001B90
		// (set) Token: 0x0600003A RID: 58 RVA: 0x000037A8 File Offset: 0x00001BA8
		internal virtual Label lblFMOC
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblFMOC;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblFMOC = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000037B4 File Offset: 0x00001BB4
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000037CC File Offset: 0x00001BCC
		internal virtual Label lblBurnPath
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblBurnPath;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblMOCPath_Click);
				bool flag = this._lblBurnPath != null;
				if (flag)
				{
					this._lblBurnPath.Click -= value2;
				}
				this._lblBurnPath = value;
				flag = (this._lblBurnPath != null);
				if (flag)
				{
					this._lblBurnPath.Click += value2;
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000382C File Offset: 0x00001C2C
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003844 File Offset: 0x00001C44
		internal virtual Label lblAllowBurn
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblAllowBurn;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblAllowBurn = value;
			}
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003850 File Offset: 0x00001C50
		private void lblMOCPath_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0400001E RID: 30
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000020 RID: 32
		[AccessedThroughProperty("lbldbpwd")]
		private Label _lbldbpwd;

		// Token: 0x04000021 RID: 33
		[AccessedThroughProperty("lblSum")]
		private Label _lblSum;

		// Token: 0x04000022 RID: 34
		[AccessedThroughProperty("lblpSum")]
		private Label _lblpSum;

		// Token: 0x04000023 RID: 35
		[AccessedThroughProperty("lblAlgorithsm")]
		private Label _lblAlgorithsm;

		// Token: 0x04000024 RID: 36
		[AccessedThroughProperty("lblAllowSum")]
		private Label _lblAllowSum;

		// Token: 0x04000025 RID: 37
		[AccessedThroughProperty("lblAllowpSum")]
		private Label _lblAllowpSum;

		// Token: 0x04000026 RID: 38
		[AccessedThroughProperty("lblCropAndMark")]
		private Label _lblCropAndMark;

		// Token: 0x04000027 RID: 39
		[AccessedThroughProperty("lblWYSIWYG")]
		private Label _lblWYSIWYG;

		// Token: 0x04000028 RID: 40
		[AccessedThroughProperty("lblZap")]
		private Label _lblZap;

		// Token: 0x04000029 RID: 41
		[AccessedThroughProperty("lblCam")]
		private Label _lblCam;

		// Token: 0x0400002A RID: 42
		[AccessedThroughProperty("lblFreeMemoryOnCell")]
		private Label _lblFreeMemoryOnCell;

		// Token: 0x0400002B RID: 43
		[AccessedThroughProperty("lblFMOC")]
		private Label _lblFMOC;

		// Token: 0x0400002C RID: 44
		[AccessedThroughProperty("lblBurnPath")]
		private Label _lblBurnPath;

		// Token: 0x0400002D RID: 45
		[AccessedThroughProperty("lblAllowBurn")]
		private Label _lblAllowBurn;
	}
}
