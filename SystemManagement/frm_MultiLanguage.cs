using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001E RID: 30
	public partial class frm_MultiLanguage : Form
	{
		// Token: 0x0600033F RID: 831 RVA: 0x00021AA0 File Offset: 0x0001FEA0
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_MultiLanguage.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_MultiLanguage.__ENCList.Count == frm_MultiLanguage.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_MultiLanguage.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_MultiLanguage.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_MultiLanguage.__ENCList[num] = frm_MultiLanguage.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_MultiLanguage.__ENCList.RemoveRange(num, frm_MultiLanguage.__ENCList.Count - num);
						frm_MultiLanguage.__ENCList.Capacity = frm_MultiLanguage.__ENCList.Count;
					}
					frm_MultiLanguage.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000340 RID: 832 RVA: 0x00021BB0 File Offset: 0x0001FFB0
		public frm_MultiLanguage()
		{
			frm_MultiLanguage.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000342 RID: 834 RVA: 0x00021C08 File Offset: 0x00020008
		// (set) Token: 0x06000343 RID: 835 RVA: 0x00021C20 File Offset: 0x00020020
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
				this._cmdPath_file = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000344 RID: 836 RVA: 0x00021C2C File Offset: 0x0002002C
		// (set) Token: 0x06000345 RID: 837 RVA: 0x00021C44 File Offset: 0x00020044
		internal virtual TextBox txtFilePath
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFilePath;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFilePath = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000346 RID: 838 RVA: 0x00021C50 File Offset: 0x00020050
		// (set) Token: 0x06000347 RID: 839 RVA: 0x00021C68 File Offset: 0x00020068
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

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00021C74 File Offset: 0x00020074
		// (set) Token: 0x06000349 RID: 841 RVA: 0x00021C8C File Offset: 0x0002008C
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

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00021C98 File Offset: 0x00020098
		// (set) Token: 0x0600034B RID: 843 RVA: 0x00021CB0 File Offset: 0x000200B0
		internal virtual TreeView TreeView2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TreeView2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TreeView2 = value;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00021CBC File Offset: 0x000200BC
		// (set) Token: 0x0600034D RID: 845 RVA: 0x00021CD4 File Offset: 0x000200D4
		internal virtual ComboBox cboFormList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboFormList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._cboFormList = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600034E RID: 846 RVA: 0x00021CE0 File Offset: 0x000200E0
		// (set) Token: 0x0600034F RID: 847 RVA: 0x00021CF8 File Offset: 0x000200F8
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

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000350 RID: 848 RVA: 0x00021D04 File Offset: 0x00020104
		// (set) Token: 0x06000351 RID: 849 RVA: 0x00021D1C File Offset: 0x0002011C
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

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00021D28 File Offset: 0x00020128
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00021D40 File Offset: 0x00020140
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

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00021D4C File Offset: 0x0002014C
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00021D64 File Offset: 0x00020164
		internal virtual TextBox txtVn
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVn;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVn = value;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00021D70 File Offset: 0x00020170
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00021D88 File Offset: 0x00020188
		internal virtual TextBox txtEn
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtEn;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtEn = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00021D94 File Offset: 0x00020194
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00021DAC File Offset: 0x000201AC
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

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00021DB8 File Offset: 0x000201B8
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00021DD0 File Offset: 0x000201D0
		internal virtual Button cmdSave
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdSave;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._cmdSave = value;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00021DDC File Offset: 0x000201DC
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00021DF4 File Offset: 0x000201F4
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

		// Token: 0x0400015B RID: 347
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400015D RID: 349
		[AccessedThroughProperty("cmdPath_file")]
		private Button _cmdPath_file;

		// Token: 0x0400015E RID: 350
		[AccessedThroughProperty("txtFilePath")]
		private TextBox _txtFilePath;

		// Token: 0x0400015F RID: 351
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000160 RID: 352
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000161 RID: 353
		[AccessedThroughProperty("TreeView2")]
		private TreeView _TreeView2;

		// Token: 0x04000162 RID: 354
		[AccessedThroughProperty("cboFormList")]
		private ComboBox _cboFormList;

		// Token: 0x04000163 RID: 355
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000164 RID: 356
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000165 RID: 357
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000166 RID: 358
		[AccessedThroughProperty("txtVn")]
		private TextBox _txtVn;

		// Token: 0x04000167 RID: 359
		[AccessedThroughProperty("txtEn")]
		private TextBox _txtEn;

		// Token: 0x04000168 RID: 360
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000169 RID: 361
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x0400016A RID: 362
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;
	}
}
