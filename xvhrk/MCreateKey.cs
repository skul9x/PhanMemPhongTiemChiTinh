using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Management;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using xvect;

namespace xvhrk
{
	// Token: 0x0200000C RID: 12
	[DesignerGenerated]
	internal partial class MCreateKey : Form
	{
		// Token: 0x06000052 RID: 82 RVA: 0x0001699C File Offset: 0x00014D9C
		public MCreateKey()
		{
			base.Load += this.Form1_Load;
			base.KeyDown += this.MCreateKey_KeyDown;
			MCreateKey.__ENCAddToList(this);
			this.ChuoiGoc = "";
			this.DROC = "";
			this.MIPACS = "";
			this.DicomViewer = "";
			this.RISLINK = "";
			this.LABLINK = "";
			this.HISLINK = "";
			this.pwd = "";
			this._loopNum = 1;
			this._raiseEvent = true;
			this.InitializeComponent();
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00016A50 File Offset: 0x00014E50
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = MCreateKey.__ENCList;
			checked
			{
				lock (_ENCList)
				{
					bool flag = MCreateKey.__ENCList.Count == MCreateKey.__ENCList.Capacity;
					if (flag)
					{
						int num = 0;
						int num2 = 0;
						int num3 = MCreateKey.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = MCreateKey.__ENCList[num4];
							flag = weakReference.IsAlive;
							if (flag)
							{
								bool flag2 = num4 != num;
								if (flag2)
								{
									MCreateKey.__ENCList[num] = MCreateKey.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						MCreateKey.__ENCList.RemoveRange(num, MCreateKey.__ENCList.Count - num);
						MCreateKey.__ENCList.Capacity = MCreateKey.__ENCList.Count;
					}
					MCreateKey.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000056 RID: 86 RVA: 0x000184D4 File Offset: 0x000168D4
		// (set) Token: 0x06000057 RID: 87 RVA: 0x000184EC File Offset: 0x000168EC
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

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000058 RID: 88 RVA: 0x000184F8 File Offset: 0x000168F8
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00018510 File Offset: 0x00016910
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0001851C File Offset: 0x0001691C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00018534 File Offset: 0x00016934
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

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00018540 File Offset: 0x00016940
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00018558 File Offset: 0x00016958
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

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00018564 File Offset: 0x00016964
		// (set) Token: 0x0600005F RID: 95 RVA: 0x0001857C File Offset: 0x0001697C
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

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000060 RID: 96 RVA: 0x00018588 File Offset: 0x00016988
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000185A0 File Offset: 0x000169A0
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000062 RID: 98 RVA: 0x000185AC File Offset: 0x000169AC
		// (set) Token: 0x06000063 RID: 99 RVA: 0x000185C4 File Offset: 0x000169C4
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00018624 File Offset: 0x00016A24
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0001863C File Offset: 0x00016A3C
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
				EventHandler value2 = new EventHandler(this.cmdDel_Click);
				bool flag = this._cmdDel != null;
				if (flag)
				{
					this._cmdDel.Click -= value2;
				}
				this._cmdDel = value;
				flag = (this._cmdDel != null);
				if (flag)
				{
					this._cmdDel.Click += value2;
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000066 RID: 102 RVA: 0x0001869C File Offset: 0x00016A9C
		// (set) Token: 0x06000067 RID: 103 RVA: 0x000186B4 File Offset: 0x00016AB4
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00018714 File Offset: 0x00016B14
		// (set) Token: 0x06000069 RID: 105 RVA: 0x0001872C File Offset: 0x00016B2C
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00018738 File Offset: 0x00016B38
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00018750 File Offset: 0x00016B50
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
				EventHandler value2 = new EventHandler(this.txtValue_TextChanged);
				bool flag = this._txtValue != null;
				if (flag)
				{
					this._txtValue.TextChanged -= value2;
				}
				this._txtValue = value;
				flag = (this._txtValue != null);
				if (flag)
				{
					this._txtValue.TextChanged += value2;
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000187B0 File Offset: 0x00016BB0
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000187C8 File Offset: 0x00016BC8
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
				EventHandler value2 = new EventHandler(this.optLis_CheckedChanged);
				EventHandler value3 = new EventHandler(this.RadioButton2_CheckedChanged);
				bool flag = this._optLis != null;
				if (flag)
				{
					this._optLis.CheckedChanged -= value2;
					this._optLis.CheckedChanged -= value3;
				}
				this._optLis = value;
				flag = (this._optLis != null);
				if (flag)
				{
					this._optLis.CheckedChanged += value2;
					this._optLis.CheckedChanged += value3;
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00018850 File Offset: 0x00016C50
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00018868 File Offset: 0x00016C68
		internal virtual RadioButton optDcmViewer
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optDcmViewer;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.RadioButton2_CheckedChanged);
				bool flag = this._optDcmViewer != null;
				if (flag)
				{
					this._optDcmViewer.CheckedChanged -= value2;
				}
				this._optDcmViewer = value;
				flag = (this._optDcmViewer != null);
				if (flag)
				{
					this._optDcmViewer.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000070 RID: 112 RVA: 0x000188C8 File Offset: 0x00016CC8
		// (set) Token: 0x06000071 RID: 113 RVA: 0x000188E0 File Offset: 0x00016CE0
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
				EventHandler value2 = new EventHandler(this.RadioButton2_CheckedChanged);
				bool flag = this._optRISlink != null;
				if (flag)
				{
					this._optRISlink.CheckedChanged -= value2;
				}
				this._optRISlink = value;
				flag = (this._optRISlink != null);
				if (flag)
				{
					this._optRISlink.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00018940 File Offset: 0x00016D40
		// (set) Token: 0x06000073 RID: 115 RVA: 0x00018958 File Offset: 0x00016D58
		internal virtual RadioButton optDROC
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optDROC;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.optDROC_CheckedChanged);
				bool flag = this._optDROC != null;
				if (flag)
				{
					this._optDROC.CheckedChanged -= value2;
				}
				this._optDROC = value;
				flag = (this._optDROC != null);
				if (flag)
				{
					this._optDROC.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000189B8 File Offset: 0x00016DB8
		// (set) Token: 0x06000075 RID: 117 RVA: 0x000189D0 File Offset: 0x00016DD0
		internal virtual TextBox txtpwd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtpwd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TextBox1_TextChanged);
				bool flag = this._txtpwd != null;
				if (flag)
				{
					this._txtpwd.TextChanged -= value2;
				}
				this._txtpwd = value;
				flag = (this._txtpwd != null);
				if (flag)
				{
					this._txtpwd.TextChanged += value2;
				}
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00018A30 File Offset: 0x00016E30
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00018A48 File Offset: 0x00016E48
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00018A54 File Offset: 0x00016E54
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00018A6C File Offset: 0x00016E6C
		internal virtual DateTimePicker dtpExpd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._dtpExpd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.dtpExpd_ValueChanged);
				bool flag = this._dtpExpd != null;
				if (flag)
				{
					this._dtpExpd.ValueChanged -= value2;
				}
				this._dtpExpd = value;
				flag = (this._dtpExpd != null);
				if (flag)
				{
					this._dtpExpd.ValueChanged += value2;
				}
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00018ACC File Offset: 0x00016ECC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00018AE4 File Offset: 0x00016EE4
		internal virtual Label lblExpr
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblExpr;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblExpr = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00018AF0 File Offset: 0x00016EF0
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00018B08 File Offset: 0x00016F08
		internal virtual Button cmdSaveMemory
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdSaveMemory;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdSaveMemory_Click);
				bool flag = this._cmdSaveMemory != null;
				if (flag)
				{
					this._cmdSaveMemory.Click -= value2;
				}
				this._cmdSaveMemory = value;
				flag = (this._cmdSaveMemory != null);
				if (flag)
				{
					this._cmdSaveMemory.Click += value2;
				}
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00018B68 File Offset: 0x00016F68
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00018B80 File Offset: 0x00016F80
		internal virtual Button cmdPrintMemorySaver
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdPrintMemorySaver;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdPrintMemorySaver_Click);
				bool flag = this._cmdPrintMemorySaver != null;
				if (flag)
				{
					this._cmdPrintMemorySaver.Click -= value2;
				}
				this._cmdPrintMemorySaver = value;
				flag = (this._cmdPrintMemorySaver != null);
				if (flag)
				{
					this._cmdPrintMemorySaver.Click += value2;
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00018BE0 File Offset: 0x00016FE0
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00018BF8 File Offset: 0x00016FF8
		internal virtual Button cmdZAP
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdZAP;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdZAP_Click);
				bool flag = this._cmdZAP != null;
				if (flag)
				{
					this._cmdZAP.Click -= value2;
				}
				this._cmdZAP = value;
				flag = (this._cmdZAP != null);
				if (flag)
				{
					this._cmdZAP.Click += value2;
				}
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00018C58 File Offset: 0x00017058
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00018C70 File Offset: 0x00017070
		internal virtual Button cmdCAM
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdCAM;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdCAM_Click);
				bool flag = this._cmdCAM != null;
				if (flag)
				{
					this._cmdCAM.Click -= value2;
				}
				this._cmdCAM = value;
				flag = (this._cmdCAM != null);
				if (flag)
				{
					this._cmdCAM.Click += value2;
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00018CD0 File Offset: 0x000170D0
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00018CE8 File Offset: 0x000170E8
		internal virtual Button cmdFreeMOC
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdFreeMOC;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdFreeMOC_Click);
				bool flag = this._cmdFreeMOC != null;
				if (flag)
				{
					this._cmdFreeMOC.Click -= value2;
				}
				this._cmdFreeMOC = value;
				flag = (this._cmdFreeMOC != null);
				if (flag)
				{
					this._cmdFreeMOC.Click += value2;
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00018D48 File Offset: 0x00017148
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00018D60 File Offset: 0x00017160
		internal virtual Button cmdB16
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdB16;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdB16_Click);
				bool flag = this._cmdB16 != null;
				if (flag)
				{
					this._cmdB16.Click -= value2;
				}
				this._cmdB16 = value;
				flag = (this._cmdB16 != null);
				if (flag)
				{
					this._cmdB16.Click += value2;
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00018DC0 File Offset: 0x000171C0
		// (set) Token: 0x06000089 RID: 137 RVA: 0x00018DD8 File Offset: 0x000171D8
		internal virtual Button cmdCopy2Clipboard
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdCopy2Clipboard;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdCopy2Clipboard_Click);
				bool flag = this._cmdCopy2Clipboard != null;
				if (flag)
				{
					this._cmdCopy2Clipboard.Click -= value2;
				}
				this._cmdCopy2Clipboard = value;
				flag = (this._cmdCopy2Clipboard != null);
				if (flag)
				{
					this._cmdCopy2Clipboard.Click += value2;
				}
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00018E38 File Offset: 0x00017238
		// (set) Token: 0x0600008B RID: 139 RVA: 0x00018E50 File Offset: 0x00017250
		internal virtual Button cmdCreateLeadtoolsRuntimeLicense_0
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdCreateLeadtoolsRuntimeLicense_0;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdCreateLeadtoolsRuntimeLicense_Click);
				bool flag = this._cmdCreateLeadtoolsRuntimeLicense_0 != null;
				if (flag)
				{
					this._cmdCreateLeadtoolsRuntimeLicense_0.Click -= value2;
				}
				this._cmdCreateLeadtoolsRuntimeLicense_0 = value;
				flag = (this._cmdCreateLeadtoolsRuntimeLicense_0 != null);
				if (flag)
				{
					this._cmdCreateLeadtoolsRuntimeLicense_0.Click += value2;
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00018EB0 File Offset: 0x000172B0
		// (set) Token: 0x0600008D RID: 141 RVA: 0x00018EC8 File Offset: 0x000172C8
		internal virtual Button cmdCreateLeadtoolsRuntimeLicense
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdCreateLeadtoolsRuntimeLicense;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdCreateLeadtoolsRuntimeLicense_Click_1);
				bool flag = this._cmdCreateLeadtoolsRuntimeLicense != null;
				if (flag)
				{
					this._cmdCreateLeadtoolsRuntimeLicense.Click -= value2;
				}
				this._cmdCreateLeadtoolsRuntimeLicense = value;
				flag = (this._cmdCreateLeadtoolsRuntimeLicense != null);
				if (flag)
				{
					this._cmdCreateLeadtoolsRuntimeLicense.Click += value2;
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00018F28 File Offset: 0x00017328
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00018F40 File Offset: 0x00017340
		internal virtual RadioButton optMiPacs
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optMiPacs;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.RadioButton2_CheckedChanged);
				bool flag = this._optMiPacs != null;
				if (flag)
				{
					this._optMiPacs.CheckedChanged -= value2;
				}
				this._optMiPacs = value;
				flag = (this._optMiPacs != null);
				if (flag)
				{
					this._optMiPacs.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00018FA0 File Offset: 0x000173A0
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00018FB8 File Offset: 0x000173B8
		internal virtual Panel pnlpublic
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlpublic;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlpublic = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00018FC4 File Offset: 0x000173C4
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00018FDC File Offset: 0x000173DC
		internal virtual Panel pnlPrivate
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlPrivate;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlPrivate = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00018FE8 File Offset: 0x000173E8
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00019000 File Offset: 0x00017400
		internal virtual Button cmdGo
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGo;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGo_Click);
				bool flag = this._cmdGo != null;
				if (flag)
				{
					this._cmdGo.Click -= value2;
				}
				this._cmdGo = value;
				flag = (this._cmdGo != null);
				if (flag)
				{
					this._cmdGo.Click += value2;
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00019060 File Offset: 0x00017460
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00019078 File Offset: 0x00017478
		internal virtual TextBox txtpwd2open
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtpwd2open;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtpwd2open = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00019084 File Offset: 0x00017484
		// (set) Token: 0x06000099 RID: 153 RVA: 0x0001909C File Offset: 0x0001749C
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

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600009A RID: 154 RVA: 0x000190A8 File Offset: 0x000174A8
		// (set) Token: 0x0600009B RID: 155 RVA: 0x000190C0 File Offset: 0x000174C0
		internal virtual Button cmdSaveto
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdSaveto;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdSaveto_Click);
				bool flag = this._cmdSaveto != null;
				if (flag)
				{
					this._cmdSaveto.Click -= value2;
				}
				this._cmdSaveto = value;
				flag = (this._cmdSaveto != null);
				if (flag)
				{
					this._cmdSaveto.Click += value2;
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00019120 File Offset: 0x00017520
		private void MCreateKey_KeyDown(object sender, KeyEventArgs e)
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
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0001915C File Offset: 0x0001755C
		private void Form1_Load(object sender, EventArgs e)
		{
			this.LoadKey();
			this.txtKey.ReadOnly = true;
			bool flag = this.optLis.Checked;
			if (flag)
			{
				bool flag2 = Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0;
				if (flag2)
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
				bool flag2 = this.optRISlink.Checked;
				if (flag2)
				{
					flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0);
					if (flag)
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
					flag2 = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0);
					if (flag2)
					{
						this.cmdDel.Enabled = false;
					}
					else
					{
						this.cmdDel.Enabled = true;
					}
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00019284 File Offset: 0x00017684
		private void LoadKey()
		{
			string text = "";
			Encrypt encrypt = new Encrypt("Rijndael");
			this.pwd = "";
			try
			{
				ManagementClass managementClass = new ManagementClass("win32_processor");
				bool flag;
				try
				{
					ManagementObjectCollection instances = managementClass.GetInstances();
					try
					{
						foreach (ManagementBaseObject managementBaseObject in instances)
						{
							ManagementObject managementObject = (ManagementObject)managementBaseObject;
							flag = (Operators.CompareString(text, "", false) == 0);
							if (flag)
							{
								text += managementObject.Properties["processorID"].Value.ToString();
								text += managementObject.Properties["DeviceID"].Value.ToString();
								this.pwd = this.pwd + "-pid-" + managementObject.Properties["processorID"].Value.ToString();
								this.pwd = this.pwd + "-did-" + managementObject.Properties["DeviceID"].Value.ToString();
							}
						}
					}
					finally
					{
						ManagementObjectCollection.ManagementObjectEnumerator enumerator;
						flag = (enumerator != null);
						if (flag)
						{
							((IDisposable)enumerator).Dispose();
						}
					}
				}
				finally
				{
					flag = (managementClass != null);
					if (flag)
					{
						((IDisposable)managementClass).Dispose();
					}
				}
				ManagementObject managementObject2 = new ManagementObject("Win32_LogicalDisk.DeviceID=\"C:\"");
				try
				{
					managementObject2.Get();
					text += managementObject2["VolumeSerialNumber"].ToString();
					text += managementObject2["DeviceID"].ToString();
					this.pwd = this.pwd + "-vsn-" + managementObject2["VolumeSerialNumber"].ToString();
					this.pwd = this.pwd + "-did-" + managementObject2["DeviceID"].ToString();
				}
				finally
				{
					flag = (managementObject2 != null);
					if (flag)
					{
						((IDisposable)managementObject2).Dispose();
					}
				}
				flag = (text != null & !Information.IsDBNull(text));
				bool flag2;
				if (flag)
				{
					flag2 = (text.Length > 150);
					if (flag2)
					{
						text = text.Substring(0, 150);
					}
				}
				encrypt.sPwd = Utils.MFS.NewPwd4Hrk + this.pwd;
				this.pwd = encrypt.Mahoa(this.pwd);
				encrypt.sPwd = this.pwd;
				this.txtpwd.Text = this.pwd;
				this.LABLINK = text;
				this.HISLINK = encrypt.Mahoa(this.LABLINK).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				this.RISLINK = encrypt.Mahoa(this.HISLINK).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				this.DicomViewer = encrypt.Mahoa(this.RISLINK).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				this.DROC = encrypt.Mahoa(this.DicomViewer).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				this.MIPACS = encrypt.Mahoa(this.DROC).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
				flag2 = (this.DicomViewer.Length > 150);
				if (flag2)
				{
					this.DicomViewer = this.DicomViewer.Substring(0, 150);
				}
				flag2 = (this.RISLINK.Length > 150);
				if (flag2)
				{
					this.RISLINK = this.RISLINK.Substring(0, 150);
				}
				flag2 = (this.HISLINK.Length > 150);
				if (flag2)
				{
					this.HISLINK = this.HISLINK.Substring(0, 150);
				}
				flag2 = (this.DROC.Length > 150);
				if (flag2)
				{
					this.DROC = this.DROC.Substring(0, 150);
				}
				flag2 = (this.MIPACS.Length > 150);
				if (flag2)
				{
					this.MIPACS = this.MIPACS.Substring(0, 150);
				}
				flag2 = this.optLis.Checked;
				if (flag2)
				{
					this.txtValue.Text = text;
				}
				else
				{
					flag2 = this.optRISlink.Checked;
					if (flag2)
					{
						this.txtValue.Text = this.RISLINK;
					}
					else
					{
						flag2 = this.optDcmViewer.Checked;
						if (flag2)
						{
							this.txtValue.Text = this.DicomViewer;
						}
						else
						{
							flag2 = this.optMiPacs.Checked;
							if (flag2)
							{
								this.txtValue.Text = this.MIPACS;
							}
							else
							{
								flag2 = this.optDROC.Checked;
								if (flag2)
								{
									this.txtValue.Text = this.DROC;
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.txtValue.Text = "150181KKyBB011183";
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00019944 File Offset: 0x00017D44
		private void cmdRegister_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.optLis.Checked;
				if (flag)
				{
					Interaction.SaveSetting("VietBaJSC", "LABLINK", "REGKEY", this.txtKey.Text.Trim());
					flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0);
					if (flag)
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
					flag = this.optRISlink.Checked;
					if (flag)
					{
						Interaction.SaveSetting("VietBaJSC", "RISLINK", "REGKEY", this.txtKey.Text.Trim());
						flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0);
						if (flag)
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
						flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0);
						if (flag)
						{
							this.cmdDel.Enabled = false;
						}
						else
						{
							this.cmdDel.Enabled = true;
						}
					}
				}
				MessageBox.Show("Đã tạo khóa thành công cho ứng dụng của bạn", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00019B08 File Offset: 0x00017F08
		private void cmdDel_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.optLis.Checked;
				if (flag)
				{
					Interaction.DeleteSetting("VietBaJSC", "LABLINK", "REGKEY");
					flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0);
					if (flag)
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
					flag = this.optRISlink.Checked;
					if (flag)
					{
						Interaction.DeleteSetting("VietBaJSC", "RISLINK", "REGKEY");
						flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0);
						if (flag)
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
						flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0);
						if (flag)
						{
							this.cmdDel.Enabled = false;
						}
						else
						{
							this.cmdDel.Enabled = true;
						}
					}
				}
				flag = File.Exists(Application.StartupPath + "\\RegKey.dat");
				if (flag)
				{
					File.Delete(Application.StartupPath + "\\RegKey.dat");
				}
				MessageBox.Show("Đã xóa khóa của ứng dụng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00019D0C File Offset: 0x0001810C
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00019D18 File Offset: 0x00018118
		private void txtValue_TextChanged(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					bool flag = !this._raiseEvent;
					if (!flag)
					{
						flag = this.txtValue.Text.Contains("-");
						if (flag)
						{
							this._raiseEvent = false;
							string text = this.txtValue.Text.Trim();
							this.txtValue.Text = text.Split(new char[]
							{
								'-'
							})[0];
							this._raiseEvent = true;
							this.txtpwd.Text = text.Split(new char[]
							{
								'-'
							})[1];
						}
						Encrypt encrypt = new Encrypt("Rijndael");
						encrypt.sPwd = this.txtpwd.Text.Trim();
						string text2 = this.txtValue.Text.Trim();
						int num = 1;
						int loopNum = this._loopNum;
						int num2 = num;
						for (;;)
						{
							int num3 = num2;
							int num4 = loopNum;
							if (num3 > num4)
							{
								break;
							}
							text2 = encrypt.Mahoa(text2).Replace("\\", "").Replace("+", "").Replace("-", "").Replace("*", "").Replace("/", "").ToUpper();
							num2++;
						}
						this.txtKey.Text = text2;
						flag = (this.txtKey.Text != null & !Information.IsDBNull(this.txtKey.Text));
						if (flag)
						{
							bool flag2 = this.txtKey.Text.Length > 150;
							if (flag2)
							{
								this.txtKey.Text = this.txtKey.Text.Substring(0, 150);
							}
						}
						encrypt.sPwd = this.txtKey.Text.ToUpper();
						this.txtKey.Text = this.txtKey.Text.ToUpper() + "-" + encrypt.Mahoa(this.getYYYYMMDD(this.dtpExpd.Value));
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00019F60 File Offset: 0x00018360
		public string getYYYYMMDD(DateTime dtm)
		{
			string result;
			try
			{
				result = dtm.Year.ToString() + Strings.Right("00" + dtm.Month.ToString(), 2) + Strings.Right("00" + dtm.Day.ToString(), 2);
			}
			catch (Exception ex)
			{
				result = "20121231";
			}
			return result;
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00019FF8 File Offset: 0x000183F8
		private void RadioButton2_CheckedChanged(object sender, EventArgs e)
		{
			bool flag = this.optLis.Checked;
			if (flag)
			{
				this._loopNum = 0;
				this.txtValue.Text = this.LABLINK;
			}
			else
			{
				flag = this.optDcmViewer.Checked;
				if (flag)
				{
					this._loopNum = 3;
					this.txtValue.Text = this.DicomViewer;
				}
				else
				{
					flag = this.optRISlink.Checked;
					if (flag)
					{
						this._loopNum = 2;
						this.txtValue.Text = this.RISLINK;
					}
					else
					{
						flag = this.optMiPacs.Checked;
						if (flag)
						{
							this._loopNum = 5;
							this.txtValue.Text = this.MIPACS;
						}
						else
						{
							this._loopNum = 4;
							this.txtValue.Text = this.DROC;
						}
					}
				}
			}
			this.txtKey.ReadOnly = true;
			flag = this.optLis.Checked;
			if (flag)
			{
				bool flag2 = Operators.CompareString(Interaction.GetSetting("VietBaJSC", "LABLINK", "REGKEY", ""), "", false) == 0;
				if (flag2)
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
				bool flag2 = this.optRISlink.Checked;
				if (flag2)
				{
					flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "RISLINK", "REGKEY", ""), "", false) == 0);
					if (flag)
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
					flag2 = this.optDcmViewer.Checked;
					if (flag2)
					{
						flag = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DICOM", "REGKEY", ""), "", false) == 0);
						if (flag)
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
						flag2 = (Operators.CompareString(Interaction.GetSetting("VietBaJSC", "DROC", "REGKEY", ""), "", false) == 0);
						if (flag2)
						{
							this.cmdDel.Enabled = false;
						}
						else
						{
							this.cmdDel.Enabled = true;
						}
					}
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0001A23C File Offset: 0x0001863C
		private void optLis_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0001A240 File Offset: 0x00018640
		private void optDROC_CheckedChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x0001A244 File Offset: 0x00018644
		private void TextBox1_TextChanged(object sender, EventArgs e)
		{
			this.txtValue_TextChanged(this.txtValue, e);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0001A258 File Offset: 0x00018658
		private void dtpExpd_ValueChanged(object sender, EventArgs e)
		{
			this.txtValue_TextChanged(this.txtValue, e);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0001A26C File Offset: 0x0001866C
		private void cmdSaveMemory_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = this.cmdSaveMemory.Tag.ToString();
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string path = Application.StartupPath + "\\" + encrypt.Sum;
				encrypt.sPwd = Conversions.ToString(Operators.AddObject(this.txtKey.Text.Split(new char[]
				{
					'-'
				})[0], obj));
				string value = encrypt.Mahoa(Conversions.ToString(obj));
				StreamWriter streamWriter = new StreamWriter(path);
				try
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					bool flag = streamWriter != null;
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0001A364 File Offset: 0x00018764
		private void cmdPrintMemorySaver_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = this.cmdPrintMemorySaver.Tag.ToString();
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string path = Application.StartupPath + "\\" + encrypt.pSum;
				encrypt.sPwd = Conversions.ToString(Operators.AddObject(this.txtKey.Text.Split(new char[]
				{
					'-'
				})[0], obj));
				string value = encrypt.Mahoa(Conversions.ToString(obj));
				StreamWriter streamWriter = new StreamWriter(path);
				try
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					bool flag = streamWriter != null;
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0001A45C File Offset: 0x0001885C
		private void cmdZAP_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = this.cmdZAP.Tag.ToString();
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string path = Application.StartupPath + "\\" + encrypt.ZapPath;
				encrypt.sPwd = Conversions.ToString(Operators.AddObject(this.txtKey.Text.Split(new char[]
				{
					'-'
				})[0], obj));
				string value = encrypt.Mahoa(Conversions.ToString(obj));
				StreamWriter streamWriter = new StreamWriter(path);
				try
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					bool flag = streamWriter != null;
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0001A554 File Offset: 0x00018954
		private void cmdCAM_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = this.cmdCAM.Tag.ToString();
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string path = Application.StartupPath + "\\" + encrypt.CamPath;
				encrypt.sPwd = Conversions.ToString(Operators.AddObject(this.txtKey.Text.Split(new char[]
				{
					'-'
				})[0], obj));
				string value = encrypt.Mahoa(Conversions.ToString(obj));
				StreamWriter streamWriter = new StreamWriter(path);
				try
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					bool flag = streamWriter != null;
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0001A64C File Offset: 0x00018A4C
		private void cmdFreeMOC_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = this.cmdFreeMOC.Tag.ToString();
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string path = Application.StartupPath + "\\" + encrypt.MOCPath;
				encrypt.sPwd = Conversions.ToString(Operators.AddObject(this.txtKey.Text.Split(new char[]
				{
					'-'
				})[0], obj));
				string value = encrypt.Mahoa(Conversions.ToString(obj));
				StreamWriter streamWriter = new StreamWriter(path);
				try
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					bool flag = streamWriter != null;
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0001A744 File Offset: 0x00018B44
		private void cmdB16_Click(object sender, EventArgs e)
		{
			try
			{
				object obj = this.cmdB16.Tag.ToString();
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				string path = Application.StartupPath + "\\" + encrypt.BPath;
				encrypt.sPwd = Conversions.ToString(Operators.AddObject(this.txtKey.Text.Split(new char[]
				{
					'-'
				})[0], obj));
				string value = encrypt.Mahoa(Conversions.ToString(obj));
				StreamWriter streamWriter = new StreamWriter(path);
				try
				{
					streamWriter.WriteLine(value);
					streamWriter.Flush();
					streamWriter.Close();
				}
				finally
				{
					bool flag = streamWriter != null;
					if (flag)
					{
						((IDisposable)streamWriter).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0001A83C File Offset: 0x00018C3C
		private void cmdCopy2Clipboard_Click(object sender, EventArgs e)
		{
			Clipboard.SetData("A".GetType().ToString(), this.txtKey.Text.Trim());
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0001A868 File Offset: 0x00018C68
		private void cmdCreateLeadtoolsRuntimeLicense_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			List<string> list = new List<string>();
			openFileDialog.Multiselect = false;
			bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				StreamReader streamReader = new StreamReader(openFileDialog.FileName);
				try
				{
					while (streamReader.Peek() > 0)
					{
						string text = streamReader.ReadLine();
						flag = (text != null);
						if (flag)
						{
							string[] array = text.Split(new char[]
							{
								','
							});
							flag = (array.Length == 2);
							if (flag)
							{
								encrypt.sPwd = encrypt.Fam_PWD;
								list.Add(array[0] + "," + encrypt.Mahoa(array[1]));
							}
						}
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
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "FEN files|*.fen";
				saveFileDialog.FileName = "ltlruntimelic.fen";
				flag = (saveFileDialog.ShowDialog() == DialogResult.OK);
				if (flag)
				{
					StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
					try
					{
						try
						{
							foreach (string value in list)
							{
								streamWriter.WriteLine(value);
							}
						}
						finally
						{
							List<string>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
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
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0001AA28 File Offset: 0x00018E28
		private void cmdCreateLeadtoolsRuntimeLicense_Click_1(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			List<string> list = new List<string>();
			openFileDialog.Filter = "FEN files|*.fen";
			openFileDialog.Multiselect = false;
			bool flag = openFileDialog.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				Encrypt encrypt = new Encrypt();
				encrypt.UpdateAlgName(encrypt.AlgName);
				StreamReader streamReader = new StreamReader(openFileDialog.FileName);
				try
				{
					while (streamReader.Peek() > 0)
					{
						string text = streamReader.ReadLine();
						flag = (text != null);
						if (flag)
						{
							string[] array = text.Split(new char[]
							{
								','
							});
							flag = (array.Length == 2);
							if (flag)
							{
								encrypt.sPwd = this.txtKey.Text.Trim().Split(new char[]
								{
									'-'
								})[0];
								list.Add(array[0] + "," + encrypt.Mahoa(array[1]));
							}
						}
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
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "rtm files|*.rtm";
				saveFileDialog.FileName = "ltlrtlic.rtm";
				flag = (saveFileDialog.ShowDialog() == DialogResult.OK);
				if (flag)
				{
					StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
					try
					{
						try
						{
							foreach (string value in list)
							{
								streamWriter.WriteLine(value);
							}
						}
						finally
						{
							List<string>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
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
			}
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0001AC1C File Offset: 0x0001901C
		private void cmdGo_Click(object sender, EventArgs e)
		{
			string text = this.getYYYYMMDD(DateTime.Now) + "@@@" + this.txtpwd2open.Tag.ToString();
			bool flag = Operators.CompareString(text.Trim().ToUpper(), this.txtpwd2open.Text.Trim().ToUpper(), false) == 0;
			if (flag)
			{
				this.pnlPrivate.Visible = false;
				this.pnlpublic.Visible = true;
			}
			else
			{
				this.txtpwd2open.Focus();
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0001ACA8 File Offset: 0x000190A8
		private void cmdSaveto_Click(object sender, EventArgs e)
		{
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "License file|*.lic";
			saveFileDialog.FileName = "License.lic";
			bool flag = saveFileDialog.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				StreamWriter streamWriter = new StreamWriter(saveFileDialog.FileName);
				try
				{
					streamWriter.WriteLine(this.txtKey.Text.Trim());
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
		}

		// Token: 0x04000020 RID: 32
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000022 RID: 34
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000023 RID: 35
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000024 RID: 36
		[AccessedThroughProperty("txtKey")]
		private TextBox _txtKey;

		// Token: 0x04000025 RID: 37
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x04000026 RID: 38
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x04000027 RID: 39
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000028 RID: 40
		[AccessedThroughProperty("cmdRegister")]
		private Button _cmdRegister;

		// Token: 0x04000029 RID: 41
		[AccessedThroughProperty("cmdDel")]
		private Button _cmdDel;

		// Token: 0x0400002A RID: 42
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x0400002B RID: 43
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400002C RID: 44
		[AccessedThroughProperty("txtValue")]
		private TextBox _txtValue;

		// Token: 0x0400002D RID: 45
		[AccessedThroughProperty("optLis")]
		private RadioButton _optLis;

		// Token: 0x0400002E RID: 46
		[AccessedThroughProperty("optDcmViewer")]
		private RadioButton _optDcmViewer;

		// Token: 0x0400002F RID: 47
		[AccessedThroughProperty("optRISlink")]
		private RadioButton _optRISlink;

		// Token: 0x04000030 RID: 48
		[AccessedThroughProperty("optDROC")]
		private RadioButton _optDROC;

		// Token: 0x04000031 RID: 49
		[AccessedThroughProperty("txtpwd")]
		private TextBox _txtpwd;

		// Token: 0x04000032 RID: 50
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000033 RID: 51
		[AccessedThroughProperty("dtpExpd")]
		private DateTimePicker _dtpExpd;

		// Token: 0x04000034 RID: 52
		[AccessedThroughProperty("lblExpr")]
		private Label _lblExpr;

		// Token: 0x04000035 RID: 53
		[AccessedThroughProperty("cmdSaveMemory")]
		private Button _cmdSaveMemory;

		// Token: 0x04000036 RID: 54
		[AccessedThroughProperty("cmdPrintMemorySaver")]
		private Button _cmdPrintMemorySaver;

		// Token: 0x04000037 RID: 55
		[AccessedThroughProperty("cmdZAP")]
		private Button _cmdZAP;

		// Token: 0x04000038 RID: 56
		[AccessedThroughProperty("cmdCAM")]
		private Button _cmdCAM;

		// Token: 0x04000039 RID: 57
		[AccessedThroughProperty("cmdFreeMOC")]
		private Button _cmdFreeMOC;

		// Token: 0x0400003A RID: 58
		[AccessedThroughProperty("cmdB16")]
		private Button _cmdB16;

		// Token: 0x0400003B RID: 59
		[AccessedThroughProperty("cmdCopy2Clipboard")]
		private Button _cmdCopy2Clipboard;

		// Token: 0x0400003C RID: 60
		[AccessedThroughProperty("cmdCreateLeadtoolsRuntimeLicense_0")]
		private Button _cmdCreateLeadtoolsRuntimeLicense_0;

		// Token: 0x0400003D RID: 61
		[AccessedThroughProperty("cmdCreateLeadtoolsRuntimeLicense")]
		private Button _cmdCreateLeadtoolsRuntimeLicense;

		// Token: 0x0400003E RID: 62
		[AccessedThroughProperty("optMiPacs")]
		private RadioButton _optMiPacs;

		// Token: 0x0400003F RID: 63
		[AccessedThroughProperty("pnlpublic")]
		private Panel _pnlpublic;

		// Token: 0x04000040 RID: 64
		[AccessedThroughProperty("pnlPrivate")]
		private Panel _pnlPrivate;

		// Token: 0x04000041 RID: 65
		[AccessedThroughProperty("cmdGo")]
		private Button _cmdGo;

		// Token: 0x04000042 RID: 66
		[AccessedThroughProperty("txtpwd2open")]
		private TextBox _txtpwd2open;

		// Token: 0x04000043 RID: 67
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000044 RID: 68
		[AccessedThroughProperty("cmdSaveto")]
		private Button _cmdSaveto;

		// Token: 0x04000045 RID: 69
		private string ChuoiGoc;

		// Token: 0x04000046 RID: 70
		private string DROC;

		// Token: 0x04000047 RID: 71
		private string MIPACS;

		// Token: 0x04000048 RID: 72
		private string DicomViewer;

		// Token: 0x04000049 RID: 73
		private string RISLINK;

		// Token: 0x0400004A RID: 74
		private string LABLINK;

		// Token: 0x0400004B RID: 75
		private string HISLINK;

		// Token: 0x0400004C RID: 76
		private string pwd;

		// Token: 0x0400004D RID: 77
		private int _loopNum;

		// Token: 0x0400004E RID: 78
		private bool _raiseEvent;
	}
}
