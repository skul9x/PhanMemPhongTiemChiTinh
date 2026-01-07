using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace xvhrk
{
	// Token: 0x02000007 RID: 7
	[DesignerGenerated]
	public partial class Form1 : Form
	{
		// Token: 0x06000012 RID: 18 RVA: 0x00015294 File Offset: 0x00013694
		[DebuggerNonUserCode]
		public Form1()
		{
			Form1.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000152AC File Offset: 0x000136AC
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00015D34 File Offset: 0x00014134
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00015D4C File Offset: 0x0001414C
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00015D58 File Offset: 0x00014158
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00015D70 File Offset: 0x00014170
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00015D7C File Offset: 0x0001417C
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00015D94 File Offset: 0x00014194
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00015DA0 File Offset: 0x000141A0
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00015DB8 File Offset: 0x000141B8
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00015DC4 File Offset: 0x000141C4
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00015DDC File Offset: 0x000141DC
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

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00015DE8 File Offset: 0x000141E8
		// (set) Token: 0x06000021 RID: 33 RVA: 0x00015E00 File Offset: 0x00014200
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

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00015E0C File Offset: 0x0001420C
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00015E24 File Offset: 0x00014224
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

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00015E30 File Offset: 0x00014230
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00015E48 File Offset: 0x00014248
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00015E54 File Offset: 0x00014254
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00015E6C File Offset: 0x0001426C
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

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00015E78 File Offset: 0x00014278
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00015E90 File Offset: 0x00014290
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00015E9C File Offset: 0x0001429C
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00015EB4 File Offset: 0x000142B4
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00015EC0 File Offset: 0x000142C0
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00015ED8 File Offset: 0x000142D8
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00015EE4 File Offset: 0x000142E4
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00015EFC File Offset: 0x000142FC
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

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00015F5C File Offset: 0x0001435C
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00015F74 File Offset: 0x00014374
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

		// Token: 0x06000032 RID: 50 RVA: 0x00015F80 File Offset: 0x00014380
		private void lblMOCPath_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x04000006 RID: 6
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000008 RID: 8
		[AccessedThroughProperty("lbldbpwd")]
		private Label _lbldbpwd;

		// Token: 0x04000009 RID: 9
		[AccessedThroughProperty("lblSum")]
		private Label _lblSum;

		// Token: 0x0400000A RID: 10
		[AccessedThroughProperty("lblpSum")]
		private Label _lblpSum;

		// Token: 0x0400000B RID: 11
		[AccessedThroughProperty("lblAlgorithsm")]
		private Label _lblAlgorithsm;

		// Token: 0x0400000C RID: 12
		[AccessedThroughProperty("lblAllowSum")]
		private Label _lblAllowSum;

		// Token: 0x0400000D RID: 13
		[AccessedThroughProperty("lblAllowpSum")]
		private Label _lblAllowpSum;

		// Token: 0x0400000E RID: 14
		[AccessedThroughProperty("lblCropAndMark")]
		private Label _lblCropAndMark;

		// Token: 0x0400000F RID: 15
		[AccessedThroughProperty("lblWYSIWYG")]
		private Label _lblWYSIWYG;

		// Token: 0x04000010 RID: 16
		[AccessedThroughProperty("lblZap")]
		private Label _lblZap;

		// Token: 0x04000011 RID: 17
		[AccessedThroughProperty("lblCam")]
		private Label _lblCam;

		// Token: 0x04000012 RID: 18
		[AccessedThroughProperty("lblFreeMemoryOnCell")]
		private Label _lblFreeMemoryOnCell;

		// Token: 0x04000013 RID: 19
		[AccessedThroughProperty("lblFMOC")]
		private Label _lblFMOC;

		// Token: 0x04000014 RID: 20
		[AccessedThroughProperty("lblBurnPath")]
		private Label _lblBurnPath;

		// Token: 0x04000015 RID: 21
		[AccessedThroughProperty("lblAllowBurn")]
		private Label _lblAllowBurn;
	}
}
