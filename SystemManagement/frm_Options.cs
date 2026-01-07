using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using clsRegistry;
using Microsoft.VisualBasic.CompilerServices;
using VBITJSC;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001F RID: 31
	public partial class frm_Options : Form
	{
		// Token: 0x06000360 RID: 864 RVA: 0x00022768 File Offset: 0x00020B68
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_Options.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_Options.__ENCList.Count == frm_Options.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_Options.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_Options.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_Options.__ENCList[num] = frm_Options.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_Options.__ENCList.RemoveRange(num, frm_Options.__ENCList.Count - num);
						frm_Options.__ENCList.Capacity = frm_Options.__ENCList.Count;
					}
					frm_Options.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x06000361 RID: 865 RVA: 0x00022878 File Offset: 0x00020C78
		public frm_Options()
		{
			base.Load += this.frm_Options_Load;
			base.KeyDown += this.frm_Options_KeyDown;
			frm_Options.__ENCAddToList(this);
			this.mv_ctx = new ContextMenu();
			this.mv_bLockFunctionColorHasChanged = false;
			this.mv_bLockParamColorHasChanged = false;
			this.InitializeComponent();
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0002291C File Offset: 0x00020D1C
		// (set) Token: 0x06000364 RID: 868 RVA: 0x00022934 File Offset: 0x00020D34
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

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000365 RID: 869 RVA: 0x00022940 File Offset: 0x00020D40
		// (set) Token: 0x06000366 RID: 870 RVA: 0x00022958 File Offset: 0x00020D58
		internal virtual Panel pnlUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlUser = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000367 RID: 871 RVA: 0x00022964 File Offset: 0x00020D64
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0002297C File Offset: 0x00020D7C
		internal virtual Panel pnlFunction
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlFunction;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlFunction = value;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00022988 File Offset: 0x00020D88
		// (set) Token: 0x0600036A RID: 874 RVA: 0x000229A0 File Offset: 0x00020DA0
		internal virtual Panel pnlRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlRole = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600036B RID: 875 RVA: 0x000229AC File Offset: 0x00020DAC
		// (set) Token: 0x0600036C RID: 876 RVA: 0x000229C4 File Offset: 0x00020DC4
		internal virtual Panel pnlParameter
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlParameter;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlParameter = value;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000229D0 File Offset: 0x00020DD0
		// (set) Token: 0x0600036E RID: 878 RVA: 0x000229E8 File Offset: 0x00020DE8
		internal virtual Panel pnlOption
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlOption;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlOption = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x0600036F RID: 879 RVA: 0x000229F4 File Offset: 0x00020DF4
		// (set) Token: 0x06000370 RID: 880 RVA: 0x00022A0C File Offset: 0x00020E0C
		internal virtual TreeView tvwOption
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwOption;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.tvwOption_MouseDown);
				TreeViewEventHandler value3 = new TreeViewEventHandler(this.tvwOption_AfterSelect);
				EventHandler value4 = new EventHandler(this.tvwOption_Click);
				bool flag = this._tvwOption != null;
				if (flag)
				{
					this._tvwOption.MouseDown -= value2;
					this._tvwOption.AfterSelect -= value3;
					this._tvwOption.Click -= value4;
				}
				this._tvwOption = value;
				flag = (this._tvwOption != null);
				if (flag)
				{
					this._tvwOption.MouseDown += value2;
					this._tvwOption.AfterSelect += value3;
					this._tvwOption.Click += value4;
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00022ABC File Offset: 0x00020EBC
		// (set) Token: 0x06000372 RID: 882 RVA: 0x00022AD4 File Offset: 0x00020ED4
		internal virtual ImageList imgAdminnistration
		{
			[DebuggerNonUserCode]
			get
			{
				return this._imgAdminnistration;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._imgAdminnistration = value;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00022AE0 File Offset: 0x00020EE0
		// (set) Token: 0x06000374 RID: 884 RVA: 0x00022AF8 File Offset: 0x00020EF8
		internal virtual Panel pnlOther
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlOther;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlOther = value;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000375 RID: 885 RVA: 0x00022B04 File Offset: 0x00020F04
		// (set) Token: 0x06000376 RID: 886 RVA: 0x00022B1C File Offset: 0x00020F1C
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

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00022B28 File Offset: 0x00020F28
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00022B40 File Offset: 0x00020F40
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

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00022B4C File Offset: 0x00020F4C
		// (set) Token: 0x0600037A RID: 890 RVA: 0x00022B64 File Offset: 0x00020F64
		internal virtual GroupBox GroupBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox3 = value;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600037B RID: 891 RVA: 0x00022B70 File Offset: 0x00020F70
		// (set) Token: 0x0600037C RID: 892 RVA: 0x00022B88 File Offset: 0x00020F88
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

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00022B94 File Offset: 0x00020F94
		// (set) Token: 0x0600037E RID: 894 RVA: 0x00022BAC File Offset: 0x00020FAC
		internal virtual GroupBox GroupBox4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox4 = value;
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00022BB8 File Offset: 0x00020FB8
		// (set) Token: 0x06000380 RID: 896 RVA: 0x00022BD0 File Offset: 0x00020FD0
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00022BDC File Offset: 0x00020FDC
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00022BF4 File Offset: 0x00020FF4
		internal virtual GroupBox GroupBox5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox5 = value;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00022C00 File Offset: 0x00021000
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00022C18 File Offset: 0x00021018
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00022C24 File Offset: 0x00021024
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00022C3C File Offset: 0x0002103C
		internal virtual GroupBox GroupBox6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox6 = value;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00022C48 File Offset: 0x00021048
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00022C60 File Offset: 0x00021060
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

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00022C6C File Offset: 0x0002106C
		// (set) Token: 0x0600038A RID: 906 RVA: 0x00022C84 File Offset: 0x00021084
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

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00022C90 File Offset: 0x00021090
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00022CA8 File Offset: 0x000210A8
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

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00022CB4 File Offset: 0x000210B4
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00022CCC File Offset: 0x000210CC
		internal virtual Label Label8
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label8;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label8 = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00022CD8 File Offset: 0x000210D8
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00022CF0 File Offset: 0x000210F0
		internal virtual Label Label9
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label9;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label9 = value;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00022CFC File Offset: 0x000210FC
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00022D14 File Offset: 0x00021114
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

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00022D20 File Offset: 0x00021120
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00022D38 File Offset: 0x00021138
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

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00022D44 File Offset: 0x00021144
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00022D5C File Offset: 0x0002115C
		internal virtual GroupBox GroupBox8
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox8;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox8 = value;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00022D68 File Offset: 0x00021168
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00022D80 File Offset: 0x00021180
		internal virtual CheckBox chkCannotDeleteUID
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCannotDeleteUID;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCannotDeleteUID = value;
			}
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00022D8C File Offset: 0x0002118C
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00022DA4 File Offset: 0x000211A4
		internal virtual CheckBox chkCannotDeletePWDOfUIDs
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCannotDeletePWDOfUIDs;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCannotDeletePWDOfUIDs = value;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00022DB0 File Offset: 0x000211B0
		// (set) Token: 0x0600039C RID: 924 RVA: 0x00022DC8 File Offset: 0x000211C8
		internal virtual CheckBox chkCannotDeletePWD
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCannotDeletePWD;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCannotDeletePWD = value;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00022DD4 File Offset: 0x000211D4
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00022DEC File Offset: 0x000211EC
		internal virtual RadioButton optDeleteBeforeMixed
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optDeleteBeforeMixed;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._optDeleteBeforeMixed = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600039F RID: 927 RVA: 0x00022DF8 File Offset: 0x000211F8
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00022E10 File Offset: 0x00021210
		internal virtual RadioButton optMixedRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optMixedRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._optMixedRole = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00022E1C File Offset: 0x0002121C
		// (set) Token: 0x060003A2 RID: 930 RVA: 0x00022E34 File Offset: 0x00021234
		internal virtual CheckBox chkCanDblClicktoGetRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCanDblClicktoGetRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCanDblClicktoGetRole = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00022E40 File Offset: 0x00021240
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x00022E58 File Offset: 0x00021258
		internal virtual ComboBox cboRoleLevel
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboRoleLevel;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._cboRoleLevel = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00022E64 File Offset: 0x00021264
		// (set) Token: 0x060003A6 RID: 934 RVA: 0x00022E7C File Offset: 0x0002127C
		internal virtual TextBox txtDefaultIconPathForRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDefaultIconPathForRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtDefaultIconPathForRole = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00022E88 File Offset: 0x00021288
		// (set) Token: 0x060003A8 RID: 936 RVA: 0x00022EA0 File Offset: 0x000212A0
		internal virtual TextBox txtDefaultIconPathForSubSystem
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDefaultIconPathForSubSystem;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtDefaultIconPathForSubSystem = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00022EAC File Offset: 0x000212AC
		// (set) Token: 0x060003AA RID: 938 RVA: 0x00022EC4 File Offset: 0x000212C4
		internal virtual TextBox txtDefaultImgPathForSubSystem
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDefaultImgPathForSubSystem;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtDefaultImgPathForSubSystem = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00022ED0 File Offset: 0x000212D0
		// (set) Token: 0x060003AC RID: 940 RVA: 0x00022EE8 File Offset: 0x000212E8
		internal virtual CheckBox chkAskingBeforeDeleting
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAskingBeforeDeleting;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAskingBeforeDeleting = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00022EF4 File Offset: 0x000212F4
		// (set) Token: 0x060003AE RID: 942 RVA: 0x00022F0C File Offset: 0x0002130C
		internal virtual CheckBox chkCloseFormAfterDML
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCloseFormAfterDML;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCloseFormAfterDML = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00022F18 File Offset: 0x00021318
		// (set) Token: 0x060003B0 RID: 944 RVA: 0x00022F30 File Offset: 0x00021330
		internal virtual CheckBox chkAnnounceAfterDeletingSuccessfully
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterDeletingSuccessfully;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterDeletingSuccessfully = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x00022F3C File Offset: 0x0002133C
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00022F54 File Offset: 0x00021354
		internal virtual CheckBox chkAnnounceAfterUpdatetingSuccessfully
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterUpdatetingSuccessfully;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterUpdatetingSuccessfully = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00022F60 File Offset: 0x00021360
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00022F78 File Offset: 0x00021378
		internal virtual CheckBox chkAnnounceAfterInsertingSuccessfully
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterInsertingSuccessfully;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterInsertingSuccessfully = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00022F84 File Offset: 0x00021384
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00022F9C File Offset: 0x0002139C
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
				EventHandler value2 = new EventHandler(this.cmdSave_Click);
				bool flag = this._cmdSave != null;
				if (flag)
				{
					this._cmdSave.Click -= value2;
				}
				this._cmdSave = value;
				flag = (this._cmdSave != null);
				if (flag)
				{
					this._cmdSave.Click += value2;
				}
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00022FFC File Offset: 0x000213FC
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00023014 File Offset: 0x00021414
		internal virtual Button cmdgetDefaultIcoForRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdgetDefaultIcoForRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdgetDefaultIcoForRole_Click);
				bool flag = this._cmdgetDefaultIcoForRole != null;
				if (flag)
				{
					this._cmdgetDefaultIcoForRole.Click -= value2;
				}
				this._cmdgetDefaultIcoForRole = value;
				flag = (this._cmdgetDefaultIcoForRole != null);
				if (flag)
				{
					this._cmdgetDefaultIcoForRole.Click += value2;
				}
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00023074 File Offset: 0x00021474
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0002308C File Offset: 0x0002148C
		internal virtual Button cmdGetDefaultIcon
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetDefaultIcon;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetDefaultIcon_Click);
				bool flag = this._cmdGetDefaultIcon != null;
				if (flag)
				{
					this._cmdGetDefaultIcon.Click -= value2;
				}
				this._cmdGetDefaultIcon = value;
				flag = (this._cmdGetDefaultIcon != null);
				if (flag)
				{
					this._cmdGetDefaultIcon.Click += value2;
				}
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060003BB RID: 955 RVA: 0x000230EC File Offset: 0x000214EC
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00023104 File Offset: 0x00021504
		internal virtual Button cmdGetDefaultImg
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetDefaultImg;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetDefaultImg_Click);
				bool flag = this._cmdGetDefaultImg != null;
				if (flag)
				{
					this._cmdGetDefaultImg.Click -= value2;
				}
				this._cmdGetDefaultImg = value;
				flag = (this._cmdGetDefaultImg != null);
				if (flag)
				{
					this._cmdGetDefaultImg.Click += value2;
				}
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060003BD RID: 957 RVA: 0x00023164 File Offset: 0x00021564
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0002317C File Offset: 0x0002157C
		internal virtual PictureBox picDefaultImg
		{
			[DebuggerNonUserCode]
			get
			{
				return this._picDefaultImg;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._picDefaultImg = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00023188 File Offset: 0x00021588
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x000231A0 File Offset: 0x000215A0
		internal virtual PictureBox picDefaultIco
		{
			[DebuggerNonUserCode]
			get
			{
				return this._picDefaultIco;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._picDefaultIco = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000231AC File Offset: 0x000215AC
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x000231C4 File Offset: 0x000215C4
		internal virtual PictureBox picDefaultIcoForRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._picDefaultIcoForRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._picDefaultIcoForRole = value;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000231D0 File Offset: 0x000215D0
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x000231E8 File Offset: 0x000215E8
		internal virtual Label Label11
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label11;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label11 = value;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x000231F4 File Offset: 0x000215F4
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0002320C File Offset: 0x0002160C
		internal virtual GroupBox GroupBox9
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox9;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox9 = value;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00023218 File Offset: 0x00021618
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x00023230 File Offset: 0x00021630
		internal virtual Label Label12
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label12;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label12 = value;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0002323C File Offset: 0x0002163C
		// (set) Token: 0x060003CA RID: 970 RVA: 0x00023254 File Offset: 0x00021654
		internal virtual GroupBox GroupBox11
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox11;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox11 = value;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00023260 File Offset: 0x00021660
		// (set) Token: 0x060003CC RID: 972 RVA: 0x00023278 File Offset: 0x00021678
		internal virtual Label Label15
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label15;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label15 = value;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00023284 File Offset: 0x00021684
		// (set) Token: 0x060003CE RID: 974 RVA: 0x0002329C File Offset: 0x0002169C
		internal virtual Label lblLockedParamColor
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblLockedParamColor;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblLockedParamColor_Click);
				bool flag = this._lblLockedParamColor != null;
				if (flag)
				{
					this._lblLockedParamColor.Click -= value2;
				}
				this._lblLockedParamColor = value;
				flag = (this._lblLockedParamColor != null);
				if (flag)
				{
					this._lblLockedParamColor.Click += value2;
				}
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060003CF RID: 975 RVA: 0x000232FC File Offset: 0x000216FC
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00023314 File Offset: 0x00021714
		internal virtual Label lbl1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lbl1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lbl1 = value;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00023320 File Offset: 0x00021720
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00023338 File Offset: 0x00021738
		internal virtual Label lblLockedFunctionColor
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblLockedFunctionColor;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblColorLockFunction_Click);
				bool flag = this._lblLockedFunctionColor != null;
				if (flag)
				{
					this._lblLockedFunctionColor.Click -= value2;
				}
				this._lblLockedFunctionColor = value;
				flag = (this._lblLockedFunctionColor != null);
				if (flag)
				{
					this._lblLockedFunctionColor.Click += value2;
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x00023398 File Offset: 0x00021798
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x000233B0 File Offset: 0x000217B0
		internal virtual GroupBox GroupBox10
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox10;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox10 = value;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060003D5 RID: 981 RVA: 0x000233BC File Offset: 0x000217BC
		// (set) Token: 0x060003D6 RID: 982 RVA: 0x000233D4 File Offset: 0x000217D4
		internal virtual Label Label13
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label13;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label13 = value;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x000233E0 File Offset: 0x000217E0
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x000233F8 File Offset: 0x000217F8
		internal virtual CheckBox chkAnnounceAfterActivatingFunction
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterActivatingFunction;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterActivatingFunction = value;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00023404 File Offset: 0x00021804
		// (set) Token: 0x060003DA RID: 986 RVA: 0x0002341C File Offset: 0x0002181C
		internal virtual CheckBox chkAnnounceAfterLockingFunction
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterLockingFunction;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterLockingFunction = value;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00023428 File Offset: 0x00021828
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00023440 File Offset: 0x00021840
		internal virtual GroupBox GroupBox12
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox12;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox12 = value;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0002344C File Offset: 0x0002184C
		// (set) Token: 0x060003DE RID: 990 RVA: 0x00023464 File Offset: 0x00021864
		internal virtual Label Label14
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label14;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label14 = value;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00023470 File Offset: 0x00021870
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x00023488 File Offset: 0x00021888
		internal virtual CheckBox chkAnnounceAfterLockingParam
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterLockingParam;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterLockingParam = value;
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00023494 File Offset: 0x00021894
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x000234AC File Offset: 0x000218AC
		internal virtual CheckBox chkAnnounceAfterActivatingParam
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceAfterActivatingParam;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceAfterActivatingParam = value;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x000234B8 File Offset: 0x000218B8
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x000234D0 File Offset: 0x000218D0
		internal virtual GroupBox GroupBox13
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox13;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox13 = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x000234DC File Offset: 0x000218DC
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x000234F4 File Offset: 0x000218F4
		internal virtual Label Label16
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label16;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label16 = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x00023500 File Offset: 0x00021900
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x00023518 File Offset: 0x00021918
		internal virtual CheckBox chkEnableDragAndDrop
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkEnableDragAndDrop;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkEnableDragAndDrop = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x00023524 File Offset: 0x00021924
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0002353C File Offset: 0x0002193C
		internal virtual CheckBox chkAnnounceBeforeDroppingRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAnnounceBeforeDroppingRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkAnnounceBeforeDroppingRole = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00023548 File Offset: 0x00021948
		// (set) Token: 0x060003EC RID: 1004 RVA: 0x00023560 File Offset: 0x00021960
		internal virtual Panel pnlOutIN
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlOutIN;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlOutIN = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0002356C File Offset: 0x0002196C
		// (set) Token: 0x060003EE RID: 1006 RVA: 0x00023584 File Offset: 0x00021984
		internal virtual GroupBox GroupBox14
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox14;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox14 = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x00023590 File Offset: 0x00021990
		// (set) Token: 0x060003F0 RID: 1008 RVA: 0x000235A8 File Offset: 0x000219A8
		internal virtual Label Label18
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label18;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label18 = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000235B4 File Offset: 0x000219B4
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x000235CC File Offset: 0x000219CC
		internal virtual Label Label22
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label22;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label22 = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x000235D8 File Offset: 0x000219D8
		// (set) Token: 0x060003F4 RID: 1012 RVA: 0x000235F0 File Offset: 0x000219F0
		internal virtual Button Button3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Button3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Button3 = value;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x000235FC File Offset: 0x000219FC
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x00023614 File Offset: 0x00021A14
		internal virtual GroupBox GroupBox15
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox15;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox15 = value;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00023620 File Offset: 0x00021A20
		// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00023638 File Offset: 0x00021A38
		internal virtual Label Label23
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label23;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label23 = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x00023644 File Offset: 0x00021A44
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0002365C File Offset: 0x00021A5C
		internal virtual TextBox TextBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TextBox3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TextBox3 = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x00023668 File Offset: 0x00021A68
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x00023680 File Offset: 0x00021A80
		internal virtual RadioButton RadioButton1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._RadioButton1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._RadioButton1 = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0002368C File Offset: 0x00021A8C
		// (set) Token: 0x060003FE RID: 1022 RVA: 0x000236A4 File Offset: 0x00021AA4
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
				this._RadioButton2 = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x000236B0 File Offset: 0x00021AB0
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x000236C8 File Offset: 0x00021AC8
		internal virtual Panel pnlUpdateVersion
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlUpdateVersion;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlUpdateVersion = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x000236D4 File Offset: 0x00021AD4
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x000236EC File Offset: 0x00021AEC
		internal virtual GroupBox GroupBox7
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox7;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox7 = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x000236F8 File Offset: 0x00021AF8
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x00023710 File Offset: 0x00021B10
		internal virtual Label Label17
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label17;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label17 = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0002371C File Offset: 0x00021B1C
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x00023734 File Offset: 0x00021B34
		internal virtual GroupBox GroupBox16
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupBox16;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupBox16 = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x00023740 File Offset: 0x00021B40
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x00023758 File Offset: 0x00021B58
		internal virtual Label Label20
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label20;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label20 = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00023764 File Offset: 0x00021B64
		// (set) Token: 0x0600040A RID: 1034 RVA: 0x0002377C File Offset: 0x00021B7C
		internal virtual CheckBox CheckBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CheckBox2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._CheckBox2 = value;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00023788 File Offset: 0x00021B88
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x000237A0 File Offset: 0x00021BA0
		internal virtual Label Label19
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label19;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label19 = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000237AC File Offset: 0x00021BAC
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x000237C4 File Offset: 0x00021BC4
		internal virtual NumericUpDown NumericUpDown1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._NumericUpDown1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._NumericUpDown1 = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000237D0 File Offset: 0x00021BD0
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x000237E8 File Offset: 0x00021BE8
		internal virtual Label Label21
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Label21;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Label21 = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x000237F4 File Offset: 0x00021BF4
		// (set) Token: 0x06000412 RID: 1042 RVA: 0x0002380C File Offset: 0x00021C0C
		internal virtual CheckBox CheckBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CheckBox3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._CheckBox3 = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00023818 File Offset: 0x00021C18
		// (set) Token: 0x06000414 RID: 1044 RVA: 0x00023830 File Offset: 0x00021C30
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0002383C File Offset: 0x00021C3C
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x00023854 File Offset: 0x00021C54
		internal virtual CheckBox chkCannotDeleteFunction
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCannotDeleteFunction;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCannotDeleteFunction = value;
			}
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x00027694 File Offset: 0x00025A94
		private void frm_Options_Load(object sender, EventArgs e)
		{
			this.LoadTreeView();
			this.pnlUser.Dock = DockStyle.Fill;
			this.pnlFunction.Dock = DockStyle.Fill;
			this.pnlRole.Dock = DockStyle.Fill;
			this.pnlOutIN.Dock = DockStyle.Fill;
			this.pnlParameter.Dock = DockStyle.Fill;
			this.pnlOther.Dock = DockStyle.Fill;
			this.pnlUser.BringToFront();
			this.cboRoleLevel.SelectedIndex = 4;
			this.tvwOption.SelectedNode = this.tvwOption.Nodes[0];
			this.mv_ctx.MenuItems.Add(new MenuItem("Xóa ảnh nền(Icon)", new EventHandler(this._DeleteImg)));
			this.picDefaultIco.ContextMenu = this.mv_ctx;
			this.picDefaultIcoForRole.ContextMenu = this.mv_ctx;
			this.picDefaultImg.ContextMenu = this.mv_ctx;
			this.GetValue();
			this.mv_bLockedFunctionColor = globalModule.gv_LockedFunctionColor;
			this.mv_bLockedParamColor = globalModule.gv_LockedParamColor;
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x000277AC File Offset: 0x00025BAC
		private void _DeleteImg(object sender, EventArgs e)
		{
			try
			{
				bool flag = Operators.CompareString(((PictureBox)((ContextMenu)((MenuItem)sender).Parent).SourceControl).Name, this.picDefaultIco.Name, false) == 0;
				if (flag)
				{
					this.picDefaultIco.Image = null;
					this.txtDefaultIconPathForSubSystem.Text = "";
				}
				else
				{
					flag = (Operators.CompareString(((PictureBox)((ContextMenu)((MenuItem)sender).Parent).SourceControl).Name, this.picDefaultIcoForRole.Name, false) == 0);
					if (flag)
					{
						this.picDefaultIcoForRole.Image = null;
						this.txtDefaultIconPathForRole.Text = "";
					}
					else
					{
						this.picDefaultImg.Image = null;
						this.txtDefaultImgPathForSubSystem.Text = "";
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x000278AC File Offset: 0x00025CAC
		private void LoadTreeView()
		{
			TreeNode _oNode = new TreeNode();
			TreeNode treeNode = _oNode;
			treeNode.Text = "Người dùng";
			treeNode.Tag = "USER";
			treeNode.SelectedImageIndex = 2;
			treeNode.ImageIndex = 2;
			treeNode.ForeColor = Color.DarkBlue;
			treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			_oNode = new TreeNode();
			TreeNode treeNode2 = _oNode;
			treeNode2.Text = "Chức năng";
			treeNode2.Tag = "FUNCTION";
			treeNode2.SelectedImageIndex = 4;
			treeNode2.ImageIndex = 4;
			treeNode2.ForeColor = Color.DarkBlue;
			treeNode2.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			_oNode = new TreeNode();
			TreeNode treeNode3 = _oNode;
			treeNode3.Text = "Roles";
			treeNode3.Tag = "ROLE";
			treeNode3.SelectedImageIndex = 7;
			treeNode3.ImageIndex = 7;
			treeNode3.ForeColor = Color.DarkBlue;
			treeNode3.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			_oNode = new TreeNode();
			TreeNode treeNode4 = _oNode;
			treeNode4.Text = "Tham số";
			treeNode4.Tag = "PARAM";
			treeNode4.SelectedImageIndex = 9;
			treeNode4.ImageIndex = 9;
			treeNode4.ForeColor = Color.DarkBlue;
			treeNode4.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			_oNode = new TreeNode();
			TreeNode treeNode5 = _oNode;
			treeNode5.Text = "Nhập xuất cấu hình";
			treeNode5.Tag = "OUTIN";
			treeNode5.SelectedImageIndex = 5;
			treeNode5.ImageIndex = 5;
			treeNode5.ForeColor = Color.DarkBlue;
			treeNode5.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			_oNode = new TreeNode();
			TreeNode treeNode6 = _oNode;
			treeNode6.Text = "Cập nhật phiên bản";
			treeNode6.Tag = "UPDATEVERSION";
			treeNode6.SelectedImageIndex = 5;
			treeNode6.ImageIndex = 5;
			treeNode6.ForeColor = Color.DarkBlue;
			treeNode6.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			_oNode = new TreeNode();
			TreeNode treeNode7 = _oNode;
			treeNode7.Text = "Tùy chọn khác";
			treeNode7.Tag = "OTHER";
			treeNode7.SelectedImageIndex = 5;
			treeNode7.ImageIndex = 5;
			treeNode7.ForeColor = Color.DarkBlue;
			treeNode7.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
			this.tvwOption.Nodes.Add(_oNode);
			this.tvwOption.ExpandAll();
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x00027BCC File Offset: 0x00025FCC
		private void tvwOption_Click(object sender, EventArgs e)
		{
			try
			{
				object tag = this.tvwOption.SelectedNode.Tag;
				bool flag = Operators.ConditionalCompareObjectEqual(tag, "USER", false);
				if (flag)
				{
					this.pnlUser.BringToFront();
				}
				else
				{
					flag = Operators.ConditionalCompareObjectEqual(tag, "FUNCTION", false);
					if (flag)
					{
						this.pnlFunction.BringToFront();
					}
					else
					{
						flag = Operators.ConditionalCompareObjectEqual(tag, "ROLE", false);
						if (flag)
						{
							this.pnlRole.BringToFront();
						}
						else
						{
							flag = Operators.ConditionalCompareObjectEqual(tag, "PARAM", false);
							if (flag)
							{
								this.pnlParameter.BringToFront();
							}
							else
							{
								flag = Operators.ConditionalCompareObjectEqual(tag, "OTHER", false);
								if (flag)
								{
									this.pnlOther.BringToFront();
								}
								else
								{
									flag = Operators.ConditionalCompareObjectEqual(tag, "UPDATEVERSION", false);
									if (flag)
									{
										this.pnlUpdateVersion.BringToFront();
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x00027CCC File Offset: 0x000260CC
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00027CD8 File Offset: 0x000260D8
		private void tvwOption_AfterSelect(object sender, TreeViewEventArgs e)
		{
			try
			{
				object tag = this.tvwOption.SelectedNode.Tag;
				bool flag = Operators.ConditionalCompareObjectEqual(tag, "USER", false);
				if (flag)
				{
					this.pnlUser.BringToFront();
				}
				else
				{
					flag = Operators.ConditionalCompareObjectEqual(tag, "FUNCTION", false);
					if (flag)
					{
						this.pnlFunction.BringToFront();
					}
					else
					{
						flag = Operators.ConditionalCompareObjectEqual(tag, "ROLE", false);
						if (flag)
						{
							this.pnlRole.BringToFront();
						}
						else
						{
							flag = Operators.ConditionalCompareObjectEqual(tag, "PARAM", false);
							if (flag)
							{
								this.pnlParameter.BringToFront();
							}
							else
							{
								flag = Operators.ConditionalCompareObjectEqual(tag, "OTHER", false);
								if (flag)
								{
									this.pnlOther.BringToFront();
								}
								else
								{
									flag = Operators.ConditionalCompareObjectEqual(tag, "OUTIN", false);
									if (flag)
									{
										this.pnlOutIN.BringToFront();
									}
									else
									{
										flag = Operators.ConditionalCompareObjectEqual(tag, "UPDATEVERSION", false);
										if (flag)
										{
											this.pnlUpdateVersion.BringToFront();
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00027DFC File Offset: 0x000261FC
		private void tvwOption_MouseDown(object sender, MouseEventArgs e)
		{
			bool flag = this.tvwOption.SelectedNode != this.tvwOption.GetNodeAt(e.X, e.Y);
			if (flag)
			{
				this.tvwOption.SelectedNode = this.tvwOption.GetNodeAt(e.X, e.Y);
			}
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x00027E5C File Offset: 0x0002625C
		private void GetValue()
		{
			try
			{
				this.txtDefaultIconPathForSubSystem.Text = globalModule.gv_sDefaultIconPathForSubSystem;
				this.txtDefaultImgPathForSubSystem.Text = globalModule.gv_sDefaultImgPathForSubSystem;
				this.txtDefaultIconPathForRole.Text = globalModule.gv_sDefaultIconPathForRole;
				this.cboRoleLevel.SelectedIndex = checked(globalModule.gv_intRoleLevel - 1);
				this.chkEnableDragAndDrop.Checked = globalModule.gv_bEnableDragAndDrop;
				this.chkAnnounceBeforeDroppingRole.Checked = globalModule.gv_bAnnouceBeforeDropRole;
				this.chkCannotDeletePWD.Checked = globalModule.gv_bCannotDeletePWDOfUID;
				this.chkCannotDeletePWDOfUIDs.Checked = globalModule.gv_bCannotDeletePWDOfAllUIDs;
				this.chkCannotDeleteUID.Checked = globalModule.gv_bCannotDeleteUID;
				this.optMixedRole.Checked = globalModule.gv_bMixedRolesOfUsers;
				this.optDeleteBeforeMixed.Checked = !this.optMixedRole.Checked;
				this.chkCanDblClicktoGetRole.Checked = globalModule.gv_bCanDblClickToGetRolesForUser;
				this.chkAnnounceAfterInsertingSuccessfully.Checked = globalModule.gv_bAnnounceAfterInsertingSuccessfully;
				this.chkAnnounceAfterUpdatetingSuccessfully.Checked = globalModule.gv_bAnnounceAfterUpdatingSuccessfully;
				this.chkAnnounceAfterDeletingSuccessfully.Checked = globalModule.gv_bAnnounceAfterDeletingSuccessfully;
				this.chkAskingBeforeDeleting.Checked = globalModule.gv_bAskingBeforeDeleting;
				this.chkCloseFormAfterDML.Checked = !globalModule.gv_bCloseFormAfterDML;
				this.chkCannotDeleteFunction.Checked = globalModule.gv_bCannotDeleteFunction;
				bool flag = File.Exists(globalModule.gv_sDefaultImgPathForSubSystem);
				if (flag)
				{
					this.picDefaultImg.Image = Image.FromFile(globalModule.gv_sDefaultImgPathForSubSystem);
				}
				flag = File.Exists(globalModule.gv_sDefaultIconPathForSubSystem);
				if (flag)
				{
					this.picDefaultIco.Image = Image.FromFile(globalModule.gv_sDefaultIconPathForSubSystem);
				}
				flag = File.Exists(globalModule.gv_sDefaultIconPathForRole);
				if (flag)
				{
					this.picDefaultIcoForRole.Image = Image.FromFile(globalModule.gv_sDefaultIconPathForRole);
				}
				this.lblLockedFunctionColor.BackColor = globalModule.gv_LockedFunctionColor;
				this.lblLockedParamColor.BackColor = globalModule.gv_LockedParamColor;
				this.chkAnnounceAfterActivatingFunction.Checked = globalModule.gv_bAnnouceAfterActivatingFunction;
				this.chkAnnounceAfterLockingFunction.Checked = globalModule.gv_bAnnouceAfterLockingFunction;
				this.chkAnnounceAfterActivatingParam.Checked = globalModule.gv_bAnnouceAfterActivatingParam;
				this.chkAnnounceAfterLockingParam.Checked = globalModule.gv_bAnnouceAfterLockingParam;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x000280B0 File Offset: 0x000264B0
		private void SetValue()
		{
			try
			{
				globalModule.gv_sDefaultIconPathForSubSystem = this.txtDefaultIconPathForSubSystem.Text;
				globalModule.gv_sDefaultImgPathForSubSystem = this.txtDefaultImgPathForSubSystem.Text;
				globalModule.gv_sDefaultIconPathForRole = this.txtDefaultIconPathForRole.Text;
				globalModule.gv_bEnableDragAndDrop = this.chkEnableDragAndDrop.Checked;
				globalModule.gv_bAnnouceBeforeDropRole = this.chkAnnounceBeforeDroppingRole.Checked;
				globalModule.gv_intRoleLevel = Conversions.ToInteger(this.cboRoleLevel.Text);
				globalModule.gv_bCannotDeletePWDOfUID = this.chkCannotDeletePWD.Checked;
				globalModule.gv_bCannotDeletePWDOfAllUIDs = this.chkCannotDeletePWDOfUIDs.Checked;
				globalModule.gv_bCannotDeleteUID = this.chkCannotDeleteUID.Checked;
				globalModule.gv_bMixedRolesOfUsers = this.optMixedRole.Checked;
				globalModule.gv_bCanDblClickToGetRolesForUser = this.chkCanDblClicktoGetRole.Checked;
				globalModule.gv_bAnnounceAfterInsertingSuccessfully = this.chkAnnounceAfterInsertingSuccessfully.Checked;
				globalModule.gv_bAnnounceAfterUpdatingSuccessfully = this.chkAnnounceAfterUpdatetingSuccessfully.Checked;
				globalModule.gv_bAnnounceAfterDeletingSuccessfully = this.chkAnnounceAfterDeletingSuccessfully.Checked;
				globalModule.gv_bAskingBeforeDeleting = this.chkAskingBeforeDeleting.Checked;
				globalModule.gv_bCloseFormAfterDML = !this.chkCloseFormAfterDML.Checked;
				globalModule.gv_LockedFunctionColor = this.lblLockedFunctionColor.BackColor;
				globalModule.gv_LockedParamColor = this.lblLockedParamColor.BackColor;
				globalModule.gv_bAnnouceAfterActivatingFunction = this.chkAnnounceAfterActivatingFunction.Checked;
				globalModule.gv_bAnnouceAfterLockingFunction = this.chkAnnounceAfterLockingFunction.Checked;
				globalModule.gv_bCannotDeleteFunction = this.chkCannotDeleteFunction.Checked;
				globalModule.gv_bAnnouceAfterActivatingParam = this.chkAnnounceAfterActivatingParam.Checked;
				globalModule.gv_bAnnouceAfterLockingParam = this.chkAnnounceAfterLockingParam.Checked;
				bool flag = this.mv_bLockedFunctionColor.Equals(globalModule.gv_LockedFunctionColor);
				if (!flag)
				{
					try
					{
						foreach (object obj in globalModule.gv_oMainForm.tvwAdminSystem.Nodes[0].Nodes[1].Nodes)
						{
							TreeNode _oNode = (TreeNode)obj;
							flag = _oNode.ForeColor.Equals(this.mv_bLockedFunctionColor);
							if (flag)
							{
								_oNode.ForeColor = globalModule.gv_LockedFunctionColor;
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
				}
				flag = this.mv_bLockedParamColor.Equals(globalModule.gv_LockedParamColor);
				if (!flag)
				{
					try
					{
						foreach (object obj2 in globalModule.gv_oMainForm.tvwAdminSystem.Nodes[0].Nodes[3].Nodes)
						{
							TreeNode _oNode2 = (TreeNode)obj2;
							flag = _oNode2.ForeColor.Equals(this.mv_bLockedParamColor);
							if (flag)
							{
								_oNode2.ForeColor = globalModule.gv_LockedParamColor;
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
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00028428 File Offset: 0x00026828
		private void WriteReg()
		{
			clsRegistry clsReg = new clsRegistry();
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "DefaultIconPathForSubSystem", globalModule.gv_sDefaultIconPathForSubSystem);
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "DefaultImgPathForSubSystem", globalModule.gv_sDefaultImgPathForSubSystem);
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "DefaultIconPathForSubRole", globalModule.gv_sDefaultIconPathForRole);
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "RoleLevel", Conversions.ToString(globalModule.gv_intRoleLevel));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "EnableDragAndDrop", this.ChangeBoolean(globalModule.gv_bEnableDragAndDrop));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceBeforeDropRole", this.ChangeBoolean(globalModule.gv_bAnnouceBeforeDropRole));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeletePWDOfUID", this.ChangeBoolean(globalModule.gv_bCannotDeletePWDOfUID));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeletePWDOfAllUIDs", this.ChangeBoolean(globalModule.gv_bCannotDeletePWDOfAllUIDs));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeleteUID", this.ChangeBoolean(globalModule.gv_bCannotDeleteUID));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "MixedRolesOfUsers", this.ChangeBoolean(globalModule.gv_bMixedRolesOfUsers));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "CanDblClickToGetRolesForUser", this.ChangeBoolean(globalModule.gv_bCanDblClickToGetRolesForUser));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnounceAfterInsertingSuccessfully", this.ChangeBoolean(globalModule.gv_bAnnounceAfterInsertingSuccessfully));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnounceAfterUpdatingSuccessfully", this.ChangeBoolean(globalModule.gv_bAnnounceAfterUpdatingSuccessfully));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnounceAfterDeletingSuccessfully", this.ChangeBoolean(globalModule.gv_bAnnounceAfterDeletingSuccessfully));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AskingBeforeDeleting", this.ChangeBoolean(globalModule.gv_bAskingBeforeDeleting));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "CloseFormAfterDML", this.ChangeBoolean(globalModule.gv_bCloseFormAfterDML));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "LockedFunctionColor", Conversions.ToString(globalModule.gv_LockedFunctionColor.ToArgb()));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "LockedParamColor", Conversions.ToString(globalModule.gv_LockedParamColor.ToArgb()));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "CannotDeleteFunction", Conversions.ToString(globalModule.gv_bCannotDeleteFunction));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterActivatingFunction", Conversions.ToString(globalModule.gv_bAnnouceAfterActivatingFunction));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterLockingFunction", Conversions.ToString(globalModule.gv_bAnnouceAfterLockingFunction));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterActivatingParam", Conversions.ToString(globalModule.gv_bAnnouceAfterActivatingParam));
			RegConfiguration.SaveSettings("DVC_COMPANY", "Sys_MAN_DVC", "AnnouceAfterLockingParam", Conversions.ToString(globalModule.gv_bAnnouceAfterLockingParam));
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00028710 File Offset: 0x00026B10
		private string ChangeBoolean(bool pv_bValue)
		{
			string ChangeBoolean;
			if (pv_bValue)
			{
				ChangeBoolean = "1";
			}
			else
			{
				ChangeBoolean = "0";
			}
			return ChangeBoolean;
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00028738 File Offset: 0x00026B38
		private void cmdSave_Click(object sender, EventArgs e)
		{
			this.SetValue();
			this.WriteReg();
			this.Close();
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00028754 File Offset: 0x00026B54
		private void cmdGetDefaultImg_Click(object sender, EventArgs e)
		{
			this.BrowseImg(this.txtDefaultImgPathForSubSystem, this.picDefaultImg, globalModule.gv_sDefaultImgPathForSubSystem, true);
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00028774 File Offset: 0x00026B74
		private void BrowseImg(TextBox pv_objText, PictureBox pv_objPic, object pv_objVar, bool pv_bImg = true)
		{
			OpenFileDialog fileDiag = new OpenFileDialog();
			try
			{
				if (pv_bImg)
				{
					fileDiag.Title = "Chọn Ảnh nền mặc định cho phân hệ";
					fileDiag.Filter = "All files|*.Gif;*.bmp;*.jpg|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
				}
				else
				{
					fileDiag.Title = "Chọn Icon cho Role";
					fileDiag.Filter = "Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
				}
				bool flag = fileDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					pv_objText.Text = fileDiag.FileName;
					pv_objVar = fileDiag.FileName;
					pv_objPic.Image = Image.FromFile(fileDiag.FileName);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0002881C File Offset: 0x00026C1C
		private void cmdGetDefaultIcon_Click(object sender, EventArgs e)
		{
			this.BrowseImg(this.txtDefaultIconPathForSubSystem, this.picDefaultIco, globalModule.gv_sDefaultIconPathForSubSystem, false);
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0002883C File Offset: 0x00026C3C
		private void cmdgetDefaultIcoForRole_Click(object sender, EventArgs e)
		{
			this.BrowseImg(this.txtDefaultIconPathForRole, this.picDefaultIcoForRole, globalModule.gv_sDefaultIconPathForRole, false);
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0002885C File Offset: 0x00026C5C
		private void lblColorLockFunction_Click(object sender, EventArgs e)
		{
			ColorDialog ClDiag = new ColorDialog();
			try
			{
				bool flag = ClDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					this.lblLockedFunctionColor.BackColor = ClDiag.Color;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x000288B4 File Offset: 0x00026CB4
		private void lblLockedParamColor_Click(object sender, EventArgs e)
		{
			ColorDialog ClDiag = new ColorDialog();
			try
			{
				ClDiag.AnyColor = false;
				bool flag = ClDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					this.lblLockedParamColor.BackColor = ClDiag.Color;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x00028914 File Offset: 0x00026D14
		private void frm_Options_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				this.cmdClose.PerformClick();
			}
		}

		// Token: 0x0400016B RID: 363
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400016C RID: 364
		public ContextMenu mv_ctx;

		// Token: 0x0400016D RID: 365
		private bool mv_bLockFunctionColorHasChanged;

		// Token: 0x0400016E RID: 366
		private bool mv_bLockParamColorHasChanged;

		// Token: 0x0400016F RID: 367
		private Color mv_bLockedFunctionColor;

		// Token: 0x04000170 RID: 368
		private Color mv_bLockedParamColor;

		// Token: 0x04000172 RID: 370
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000173 RID: 371
		[AccessedThroughProperty("pnlUser")]
		private Panel _pnlUser;

		// Token: 0x04000174 RID: 372
		[AccessedThroughProperty("pnlFunction")]
		private Panel _pnlFunction;

		// Token: 0x04000175 RID: 373
		[AccessedThroughProperty("pnlRole")]
		private Panel _pnlRole;

		// Token: 0x04000176 RID: 374
		[AccessedThroughProperty("pnlParameter")]
		private Panel _pnlParameter;

		// Token: 0x04000177 RID: 375
		[AccessedThroughProperty("pnlOption")]
		private Panel _pnlOption;

		// Token: 0x04000178 RID: 376
		[AccessedThroughProperty("tvwOption")]
		private TreeView _tvwOption;

		// Token: 0x04000179 RID: 377
		[AccessedThroughProperty("imgAdminnistration")]
		private ImageList _imgAdminnistration;

		// Token: 0x0400017A RID: 378
		[AccessedThroughProperty("pnlOther")]
		private Panel _pnlOther;

		// Token: 0x0400017B RID: 379
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400017C RID: 380
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x0400017D RID: 381
		[AccessedThroughProperty("GroupBox3")]
		private GroupBox _GroupBox3;

		// Token: 0x0400017E RID: 382
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400017F RID: 383
		[AccessedThroughProperty("GroupBox4")]
		private GroupBox _GroupBox4;

		// Token: 0x04000180 RID: 384
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000181 RID: 385
		[AccessedThroughProperty("GroupBox5")]
		private GroupBox _GroupBox5;

		// Token: 0x04000182 RID: 386
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000183 RID: 387
		[AccessedThroughProperty("GroupBox6")]
		private GroupBox _GroupBox6;

		// Token: 0x04000184 RID: 388
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x04000185 RID: 389
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x04000186 RID: 390
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x04000187 RID: 391
		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		// Token: 0x04000188 RID: 392
		[AccessedThroughProperty("Label9")]
		private Label _Label9;

		// Token: 0x04000189 RID: 393
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x0400018A RID: 394
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x0400018B RID: 395
		[AccessedThroughProperty("GroupBox8")]
		private GroupBox _GroupBox8;

		// Token: 0x0400018C RID: 396
		[AccessedThroughProperty("chkCannotDeleteUID")]
		private CheckBox _chkCannotDeleteUID;

		// Token: 0x0400018D RID: 397
		[AccessedThroughProperty("chkCannotDeletePWDOfUIDs")]
		private CheckBox _chkCannotDeletePWDOfUIDs;

		// Token: 0x0400018E RID: 398
		[AccessedThroughProperty("chkCannotDeletePWD")]
		private CheckBox _chkCannotDeletePWD;

		// Token: 0x0400018F RID: 399
		[AccessedThroughProperty("optDeleteBeforeMixed")]
		private RadioButton _optDeleteBeforeMixed;

		// Token: 0x04000190 RID: 400
		[AccessedThroughProperty("optMixedRole")]
		private RadioButton _optMixedRole;

		// Token: 0x04000191 RID: 401
		[AccessedThroughProperty("chkCanDblClicktoGetRole")]
		private CheckBox _chkCanDblClicktoGetRole;

		// Token: 0x04000192 RID: 402
		[AccessedThroughProperty("cboRoleLevel")]
		private ComboBox _cboRoleLevel;

		// Token: 0x04000193 RID: 403
		[AccessedThroughProperty("txtDefaultIconPathForRole")]
		private TextBox _txtDefaultIconPathForRole;

		// Token: 0x04000194 RID: 404
		[AccessedThroughProperty("txtDefaultIconPathForSubSystem")]
		private TextBox _txtDefaultIconPathForSubSystem;

		// Token: 0x04000195 RID: 405
		[AccessedThroughProperty("txtDefaultImgPathForSubSystem")]
		private TextBox _txtDefaultImgPathForSubSystem;

		// Token: 0x04000196 RID: 406
		[AccessedThroughProperty("chkAskingBeforeDeleting")]
		private CheckBox _chkAskingBeforeDeleting;

		// Token: 0x04000197 RID: 407
		[AccessedThroughProperty("chkCloseFormAfterDML")]
		private CheckBox _chkCloseFormAfterDML;

		// Token: 0x04000198 RID: 408
		[AccessedThroughProperty("chkAnnounceAfterDeletingSuccessfully")]
		private CheckBox _chkAnnounceAfterDeletingSuccessfully;

		// Token: 0x04000199 RID: 409
		[AccessedThroughProperty("chkAnnounceAfterUpdatetingSuccessfully")]
		private CheckBox _chkAnnounceAfterUpdatetingSuccessfully;

		// Token: 0x0400019A RID: 410
		[AccessedThroughProperty("chkAnnounceAfterInsertingSuccessfully")]
		private CheckBox _chkAnnounceAfterInsertingSuccessfully;

		// Token: 0x0400019B RID: 411
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x0400019C RID: 412
		[AccessedThroughProperty("cmdgetDefaultIcoForRole")]
		private Button _cmdgetDefaultIcoForRole;

		// Token: 0x0400019D RID: 413
		[AccessedThroughProperty("cmdGetDefaultIcon")]
		private Button _cmdGetDefaultIcon;

		// Token: 0x0400019E RID: 414
		[AccessedThroughProperty("cmdGetDefaultImg")]
		private Button _cmdGetDefaultImg;

		// Token: 0x0400019F RID: 415
		[AccessedThroughProperty("picDefaultImg")]
		private PictureBox _picDefaultImg;

		// Token: 0x040001A0 RID: 416
		[AccessedThroughProperty("picDefaultIco")]
		private PictureBox _picDefaultIco;

		// Token: 0x040001A1 RID: 417
		[AccessedThroughProperty("picDefaultIcoForRole")]
		private PictureBox _picDefaultIcoForRole;

		// Token: 0x040001A2 RID: 418
		[AccessedThroughProperty("Label11")]
		private Label _Label11;

		// Token: 0x040001A3 RID: 419
		[AccessedThroughProperty("GroupBox9")]
		private GroupBox _GroupBox9;

		// Token: 0x040001A4 RID: 420
		[AccessedThroughProperty("Label12")]
		private Label _Label12;

		// Token: 0x040001A5 RID: 421
		[AccessedThroughProperty("GroupBox11")]
		private GroupBox _GroupBox11;

		// Token: 0x040001A6 RID: 422
		[AccessedThroughProperty("Label15")]
		private Label _Label15;

		// Token: 0x040001A7 RID: 423
		[AccessedThroughProperty("lblLockedParamColor")]
		private Label _lblLockedParamColor;

		// Token: 0x040001A8 RID: 424
		[AccessedThroughProperty("lbl1")]
		private Label _lbl1;

		// Token: 0x040001A9 RID: 425
		[AccessedThroughProperty("lblLockedFunctionColor")]
		private Label _lblLockedFunctionColor;

		// Token: 0x040001AA RID: 426
		[AccessedThroughProperty("GroupBox10")]
		private GroupBox _GroupBox10;

		// Token: 0x040001AB RID: 427
		[AccessedThroughProperty("Label13")]
		private Label _Label13;

		// Token: 0x040001AC RID: 428
		[AccessedThroughProperty("chkAnnounceAfterActivatingFunction")]
		private CheckBox _chkAnnounceAfterActivatingFunction;

		// Token: 0x040001AD RID: 429
		[AccessedThroughProperty("chkAnnounceAfterLockingFunction")]
		private CheckBox _chkAnnounceAfterLockingFunction;

		// Token: 0x040001AE RID: 430
		[AccessedThroughProperty("GroupBox12")]
		private GroupBox _GroupBox12;

		// Token: 0x040001AF RID: 431
		[AccessedThroughProperty("Label14")]
		private Label _Label14;

		// Token: 0x040001B0 RID: 432
		[AccessedThroughProperty("chkAnnounceAfterLockingParam")]
		private CheckBox _chkAnnounceAfterLockingParam;

		// Token: 0x040001B1 RID: 433
		[AccessedThroughProperty("chkAnnounceAfterActivatingParam")]
		private CheckBox _chkAnnounceAfterActivatingParam;

		// Token: 0x040001B2 RID: 434
		[AccessedThroughProperty("GroupBox13")]
		private GroupBox _GroupBox13;

		// Token: 0x040001B3 RID: 435
		[AccessedThroughProperty("Label16")]
		private Label _Label16;

		// Token: 0x040001B4 RID: 436
		[AccessedThroughProperty("chkEnableDragAndDrop")]
		private CheckBox _chkEnableDragAndDrop;

		// Token: 0x040001B5 RID: 437
		[AccessedThroughProperty("chkAnnounceBeforeDroppingRole")]
		private CheckBox _chkAnnounceBeforeDroppingRole;

		// Token: 0x040001B6 RID: 438
		[AccessedThroughProperty("pnlOutIN")]
		private Panel _pnlOutIN;

		// Token: 0x040001B7 RID: 439
		[AccessedThroughProperty("GroupBox14")]
		private GroupBox _GroupBox14;

		// Token: 0x040001B8 RID: 440
		[AccessedThroughProperty("Label18")]
		private Label _Label18;

		// Token: 0x040001B9 RID: 441
		[AccessedThroughProperty("Label22")]
		private Label _Label22;

		// Token: 0x040001BA RID: 442
		[AccessedThroughProperty("Button3")]
		private Button _Button3;

		// Token: 0x040001BB RID: 443
		[AccessedThroughProperty("GroupBox15")]
		private GroupBox _GroupBox15;

		// Token: 0x040001BC RID: 444
		[AccessedThroughProperty("Label23")]
		private Label _Label23;

		// Token: 0x040001BD RID: 445
		[AccessedThroughProperty("TextBox3")]
		private TextBox _TextBox3;

		// Token: 0x040001BE RID: 446
		[AccessedThroughProperty("RadioButton1")]
		private RadioButton _RadioButton1;

		// Token: 0x040001BF RID: 447
		[AccessedThroughProperty("RadioButton2")]
		private RadioButton _RadioButton2;

		// Token: 0x040001C0 RID: 448
		[AccessedThroughProperty("pnlUpdateVersion")]
		private Panel _pnlUpdateVersion;

		// Token: 0x040001C1 RID: 449
		[AccessedThroughProperty("GroupBox7")]
		private GroupBox _GroupBox7;

		// Token: 0x040001C2 RID: 450
		[AccessedThroughProperty("Label17")]
		private Label _Label17;

		// Token: 0x040001C3 RID: 451
		[AccessedThroughProperty("GroupBox16")]
		private GroupBox _GroupBox16;

		// Token: 0x040001C4 RID: 452
		[AccessedThroughProperty("Label20")]
		private Label _Label20;

		// Token: 0x040001C5 RID: 453
		[AccessedThroughProperty("CheckBox2")]
		private CheckBox _CheckBox2;

		// Token: 0x040001C6 RID: 454
		[AccessedThroughProperty("Label19")]
		private Label _Label19;

		// Token: 0x040001C7 RID: 455
		[AccessedThroughProperty("NumericUpDown1")]
		private NumericUpDown _NumericUpDown1;

		// Token: 0x040001C8 RID: 456
		[AccessedThroughProperty("Label21")]
		private Label _Label21;

		// Token: 0x040001C9 RID: 457
		[AccessedThroughProperty("CheckBox3")]
		private CheckBox _CheckBox3;

		// Token: 0x040001CA RID: 458
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x040001CB RID: 459
		[AccessedThroughProperty("chkCannotDeleteFunction")]
		private CheckBox _chkCannotDeleteFunction;
	}
}
