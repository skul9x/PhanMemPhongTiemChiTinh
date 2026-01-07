using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000020 RID: 32
	public partial class frm_TbrProperty : Form
	{
		// Token: 0x0600042C RID: 1068 RVA: 0x00028950 File Offset: 0x00026D50
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_TbrProperty.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_TbrProperty.__ENCList.Count == frm_TbrProperty.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_TbrProperty.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_TbrProperty.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_TbrProperty.__ENCList[num] = frm_TbrProperty.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_TbrProperty.__ENCList.RemoveRange(num, frm_TbrProperty.__ENCList.Count - num);
						frm_TbrProperty.__ENCList.Capacity = frm_TbrProperty.__ENCList.Count;
					}
					frm_TbrProperty.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x0600042D RID: 1069 RVA: 0x00028A60 File Offset: 0x00026E60
		public frm_TbrProperty()
		{
			base.KeyPress += this._KeyPress;
			base.Load += this.frm_TbrProperty_Load;
			base.KeyDown += this.frm_TbrProperty_KeyDown;
			frm_TbrProperty.__ENCAddToList(this);
			this.mv_DV = new DataView();
			this.mv_bUpdating = false;
			this.InitializeComponent();
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00028B10 File Offset: 0x00026F10
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x00028B28 File Offset: 0x00026F28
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

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00028B34 File Offset: 0x00026F34
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x00028B4C File Offset: 0x00026F4C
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

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00028B58 File Offset: 0x00026F58
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x00028B70 File Offset: 0x00026F70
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

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00028B7C File Offset: 0x00026F7C
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00028B94 File Offset: 0x00026F94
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

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00028BA0 File Offset: 0x00026FA0
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00028BB8 File Offset: 0x00026FB8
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

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00028BC4 File Offset: 0x00026FC4
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00028BDC File Offset: 0x00026FDC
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

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00028BE8 File Offset: 0x00026FE8
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x00028C00 File Offset: 0x00027000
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

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00028C0C File Offset: 0x0002700C
		// (set) Token: 0x0600043E RID: 1086 RVA: 0x00028C24 File Offset: 0x00027024
		internal virtual Button cmdDown
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdDown;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdDown_Click);
				bool flag = this._cmdDown != null;
				if (flag)
				{
					this._cmdDown.Click -= value2;
				}
				this._cmdDown = value;
				flag = (this._cmdDown != null);
				if (flag)
				{
					this._cmdDown.Click += value2;
				}
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00028C84 File Offset: 0x00027084
		// (set) Token: 0x06000440 RID: 1088 RVA: 0x00028C9C File Offset: 0x0002709C
		internal virtual Button cmdUp
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdUp;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdUp_Click);
				bool flag = this._cmdUp != null;
				if (flag)
				{
					this._cmdUp.Click -= value2;
				}
				this._cmdUp = value;
				flag = (this._cmdUp != null);
				if (flag)
				{
					this._cmdUp.Click += value2;
				}
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000441 RID: 1089 RVA: 0x00028CFC File Offset: 0x000270FC
		// (set) Token: 0x06000442 RID: 1090 RVA: 0x00028D14 File Offset: 0x00027114
		internal virtual Button cmdAdd
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdAdd;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdAdd_Click);
				bool flag = this._cmdAdd != null;
				if (flag)
				{
					this._cmdAdd.Click -= value2;
				}
				this._cmdAdd = value;
				flag = (this._cmdAdd != null);
				if (flag)
				{
					this._cmdAdd.Click += value2;
				}
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000443 RID: 1091 RVA: 0x00028D74 File Offset: 0x00027174
		// (set) Token: 0x06000444 RID: 1092 RVA: 0x00028D8C File Offset: 0x0002718C
		internal virtual Button cmdRemove
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRemove;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdRemove_Click);
				bool flag = this._cmdRemove != null;
				if (flag)
				{
					this._cmdRemove.Click -= value2;
				}
				this._cmdRemove = value;
				flag = (this._cmdRemove != null);
				if (flag)
				{
					this._cmdRemove.Click += value2;
				}
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00028DEC File Offset: 0x000271EC
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00028E04 File Offset: 0x00027204
		internal virtual Button cmdOK
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdOK;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdOK_Click);
				bool flag = this._cmdOK != null;
				if (flag)
				{
					this._cmdOK.Click -= value2;
				}
				this._cmdOK = value;
				flag = (this._cmdOK != null);
				if (flag)
				{
					this._cmdOK.Click += value2;
				}
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000447 RID: 1095 RVA: 0x00028E64 File Offset: 0x00027264
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x00028E7C File Offset: 0x0002727C
		internal virtual TextBox txtText
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtText;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.txtText_KeyDown);
				EventHandler value3 = new EventHandler(this.txtText_TextChanged);
				bool flag = this._txtText != null;
				if (flag)
				{
					this._txtText.KeyDown -= value2;
					this._txtText.TextChanged -= value3;
				}
				this._txtText = value;
				flag = (this._txtText != null);
				if (flag)
				{
					this._txtText.KeyDown += value2;
					this._txtText.TextChanged += value3;
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x00028F04 File Offset: 0x00027304
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x00028F1C File Offset: 0x0002731C
		internal virtual TextBox txtFuntion
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFuntion;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtFuntion_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.txtFuntion_KeyDown);
				bool flag = this._txtFuntion != null;
				if (flag)
				{
					this._txtFuntion.TextChanged -= value2;
					this._txtFuntion.KeyDown -= value3;
				}
				this._txtFuntion = value;
				flag = (this._txtFuntion != null);
				if (flag)
				{
					this._txtFuntion.TextChanged += value2;
					this._txtFuntion.KeyDown += value3;
				}
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00028FA4 File Offset: 0x000273A4
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00028FBC File Offset: 0x000273BC
		internal virtual TextBox txtImgPath
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtImgPath;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtImgPath_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.txtImgPath_KeyDown);
				bool flag = this._txtImgPath != null;
				if (flag)
				{
					this._txtImgPath.TextChanged -= value2;
					this._txtImgPath.KeyDown -= value3;
				}
				this._txtImgPath = value;
				flag = (this._txtImgPath != null);
				if (flag)
				{
					this._txtImgPath.TextChanged += value2;
					this._txtImgPath.KeyDown += value3;
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00029044 File Offset: 0x00027444
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x0002905C File Offset: 0x0002745C
		internal virtual TextBox txtTTT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtTTT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtTTT_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.txtTTT_KeyDown);
				bool flag = this._txtTTT != null;
				if (flag)
				{
					this._txtTTT.TextChanged -= value2;
					this._txtTTT.KeyDown -= value3;
				}
				this._txtTTT = value;
				flag = (this._txtTTT != null);
				if (flag)
				{
					this._txtTTT.TextChanged += value2;
					this._txtTTT.KeyDown += value3;
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x000290E4 File Offset: 0x000274E4
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x000290FC File Offset: 0x000274FC
		internal virtual ComboBox cboStyle
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cboStyle;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.cboStyle_KeyDown);
				bool flag = this._cboStyle != null;
				if (flag)
				{
					this._cboStyle.KeyDown -= value2;
				}
				this._cboStyle = value;
				flag = (this._cboStyle != null);
				if (flag)
				{
					this._cboStyle.KeyDown += value2;
				}
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x0002915C File Offset: 0x0002755C
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00029174 File Offset: 0x00027574
		internal virtual Button cmdGetFuntion
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetFuntion;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetFuntion_Click);
				bool flag = this._cmdGetFuntion != null;
				if (flag)
				{
					this._cmdGetFuntion.Click -= value2;
				}
				this._cmdGetFuntion = value;
				flag = (this._cmdGetFuntion != null);
				if (flag)
				{
					this._cmdGetFuntion.Click += value2;
				}
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x000291D4 File Offset: 0x000275D4
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x000291EC File Offset: 0x000275EC
		internal virtual Button cmdGetImg
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetImg;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetImg_Click);
				bool flag = this._cmdGetImg != null;
				if (flag)
				{
					this._cmdGetImg.Click -= value2;
				}
				this._cmdGetImg = value;
				flag = (this._cmdGetImg != null);
				if (flag)
				{
					this._cmdGetImg.Click += value2;
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x0002924C File Offset: 0x0002764C
		// (set) Token: 0x06000456 RID: 1110 RVA: 0x00029264 File Offset: 0x00027664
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

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00029270 File Offset: 0x00027670
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x00029288 File Offset: 0x00027688
		internal virtual TextBox txtDesc
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtDesc;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.txtDesc_KeyDown);
				bool flag = this._txtDesc != null;
				if (flag)
				{
					this._txtDesc.KeyDown -= value2;
				}
				this._txtDesc = value;
				flag = (this._txtDesc != null);
				if (flag)
				{
					this._txtDesc.KeyDown += value2;
				}
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x000292E8 File Offset: 0x000276E8
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00029300 File Offset: 0x00027700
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

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x0002930C File Offset: 0x0002770C
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00029324 File Offset: 0x00027724
		internal virtual TextBox txtName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.txtName_TextChanged);
				KeyEventHandler value3 = new KeyEventHandler(this.txtName_KeyDown);
				bool flag = this._txtName != null;
				if (flag)
				{
					this._txtName.TextChanged -= value2;
					this._txtName.KeyDown -= value3;
				}
				this._txtName = value;
				flag = (this._txtName != null);
				if (flag)
				{
					this._txtName.TextChanged += value2;
					this._txtName.KeyDown += value3;
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x000293AC File Offset: 0x000277AC
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x000293C4 File Offset: 0x000277C4
		internal virtual CheckBox chkDisplayText
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkDisplayText;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkDisplayText_CheckedChanged);
				bool flag = this._chkDisplayText != null;
				if (flag)
				{
					this._chkDisplayText.CheckedChanged -= value2;
				}
				this._chkDisplayText = value;
				flag = (this._chkDisplayText != null);
				if (flag)
				{
					this._chkDisplayText.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x00029424 File Offset: 0x00027824
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x0002943C File Offset: 0x0002783C
		internal virtual ListBox lstButton
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lstButton;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.lstButton_KeyDown);
				EventHandler value3 = new EventHandler(this.lstButton_SelectedIndexChanged);
				bool flag = this._lstButton != null;
				if (flag)
				{
					this._lstButton.KeyDown -= value2;
					this._lstButton.SelectedIndexChanged -= value3;
				}
				this._lstButton = value;
				flag = (this._lstButton != null);
				if (flag)
				{
					this._lstButton.KeyDown += value2;
					this._lstButton.SelectedIndexChanged += value3;
				}
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x000294C4 File Offset: 0x000278C4
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x000294DC File Offset: 0x000278DC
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

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x000294E8 File Offset: 0x000278E8
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00029500 File Offset: 0x00027900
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

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0002950C File Offset: 0x0002790C
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x00029524 File Offset: 0x00027924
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
				EventHandler value2 = new EventHandler(this.cmdCancel_Click);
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

		// Token: 0x06000468 RID: 1128 RVA: 0x0002A9A0 File Offset: 0x00028DA0
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000469 RID: 1129 RVA: 0x0002A9AC File Offset: 0x00028DAC
		private void LoadButton()
		{
			checked
			{
				try
				{
					clsTbrButton cls_TbrBtn = new clsTbrButton();
					globalModule.gv_dsTbrBtn = cls_TbrBtn.dsGetButton(false);
					this.mv_DV = globalModule.gv_dsTbrBtn.Tables[0].DefaultView;
					this.mv_DV.Sort = "intOrder ASC ";
					bool flag = this.mv_DV.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = this.mv_DV.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							this.lstButton.Items.Add(Operators.ConcatenateObject(i.ToString() + "-", this.mv_DV[i]["sName"]));
							i++;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600046A RID: 1130 RVA: 0x0002AA90 File Offset: 0x00028E90
		private void frm_TbrProperty_Load(object sender, EventArgs e)
		{
			globalModule.gv_oTTT.SetToolTip(this.cmdGetImg, "Click vào đây để chọn Icon cho nút");
			this.Text = "ToolBar - " + globalModule.gv_sSubSysName;
			this.LoadButton();
			this.cboStyle.SelectedIndex = 0;
			bool flag = this.lstButton.Items.Count <= 0;
			if (flag)
			{
				this.cmdUp.Enabled = false;
				this.cmdDown.Enabled = false;
				this.cmdRemove.Enabled = false;
				this.cmdAdd.Focus();
				this.cmdGetFuntion.Enabled = false;
				this.cmdGetImg.Enabled = false;
			}
			else
			{
				this.lstButton.SelectedIndex = 0;
			}
			this.mv_bUpdating = false;
			this.txtFuntion.BackColor = Color.WhiteSmoke;
			this.txtImgPath.BackColor = Color.WhiteSmoke;
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x0002AB80 File Offset: 0x00028F80
		private void frm_TbrProperty_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return;
			if (flag)
			{
				this.ProcessTabKey(true);
			}
			flag = (e.KeyCode == Keys.Escape);
			if (flag)
			{
				this.Close();
			}
			flag = (e.KeyCode == Keys.F);
			bool flag2;
			if (flag)
			{
				flag2 = (e.Modifiers == Keys.Control);
				if (flag2)
				{
					this.cmdGetFuntion.PerformClick();
				}
			}
			flag2 = (e.KeyCode == Keys.C);
			if (flag2)
			{
				this.cmdGetFuntion.PerformClick();
			}
			flag2 = (e.KeyCode == Keys.I);
			if (flag2)
			{
				this.cmdGetImg.PerformClick();
			}
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x0002AC20 File Offset: 0x00029020
		private void cmdGetFuntion_Click(object sender, EventArgs e)
		{
			Frm_XuatMenuExcel sv_oForm = new Frm_XuatMenuExcel();
			sv_oForm.Text = "Chọn chức năng cho từng Nút của ToolBar";
			sv_oForm.mv_bToolBar = true;
			sv_oForm.mv_oNode = globalModule.gv_oNode;
			sv_oForm.ShowDialog();
			bool flag = !sv_oForm.mv_bCancel;
			checked
			{
				if (flag)
				{
					this.mv_bUpdating = true;
					this.txtFuntion.Text = sv_oForm.mv_sRoleName;
					this.txtTTT.Text = this.txtFuntion.Text;
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "sTTT", this.txtTTT.Text.Trim(), false, false, "");
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "sRoleName", this.txtFuntion.Text.Trim(), false, false, "");
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "intRolePerformed", Conversions.ToString(globalModule.gv_intRolePerformed), true, true, this.txtFuntion.Text.Trim());
					this.mv_bUpdating = false;
				}
			}
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x0002ADA4 File Offset: 0x000291A4
		private void cmdGetImg_Click(object sender, EventArgs e)
		{
			OpenFileDialog fileDiag = new OpenFileDialog();
			try
			{
				fileDiag.Title = "Chọn Icon cho các nút trên ToolBar";
				fileDiag.Filter = "Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
				bool flag = fileDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					this.txtImgPath.Text = fileDiag.FileName;
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "sIconPath", this.txtImgPath.Text.Trim(), false, false, "");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0002AE68 File Offset: 0x00029268
		private void cmdAdd_Click(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					bool flag = this.lstButton.Items.Count - 1 <= 50;
					if (flag)
					{
						DataRow DR = globalModule.gv_dsTbrBtn.Tables[0].NewRow();
						DataRow dataRow = DR;
						dataRow["FP_intRoleID"] = globalModule.gv_intSubSysID;
						dataRow["FP_sBranchID"] = globalModule.gv_sBranchID;
						dataRow["sText"] = "Button" + Conversions.ToString(this.intGetMax());
						dataRow["sIconPath"] = "";
						dataRow["sName"] = "Button" + Conversions.ToString(this.intGetMax());
						dataRow["sDesc"] = "";
						dataRow["sTTT"] = "";
						dataRow["intStyle"] = 0;
						dataRow["intDisplayText"] = 0;
						dataRow["sRoleName"] = "Chưa gán";
						dataRow["intRolePerformed"] = -10;
						dataRow["intOrder"] = this.lstButton.Items.Count;
						globalModule.gv_dsTbrBtn.Tables[0].Rows.Add(DR);
						globalModule.gv_dsTbrBtn.Tables[0].AcceptChanges();
						clsTbrButton clsTbrBtn = new clsTbrButton();
						flag = clsTbrBtn.InsertButton(globalModule.gv_intSubSysID, globalModule.gv_sBranchID, "Button" + this.intGetMax().ToString(), "", "", "", -10, this.lstButton.Items.Count, "Button" + this.intGetMax().ToString(), this.cboStyle.SelectedIndex, "Chưa gán", Conversions.ToInteger(Interaction.IIf(this.chkDisplayText.Checked, 1, 0)));
						if (flag)
						{
						}
						this.lstButton.Items.Add(Conversions.ToString(this.lstButton.Items.Count) + "-Button" + Conversions.ToString(this.intGetMax()));
						this.lstButton.SelectedIndex = this.lstButton.Items.Count - 1;
						this.txtName.Focus();
					}
					else
					{
						MessageBox.Show("Chương trình khuyến cáo bạn không nên dùng quá số Nút là 50", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					flag = (this.lstButton.Items.Count > 0);
					if (flag)
					{
						this.cmdRemove.Enabled = true;
						this.cmdGetFuntion.Enabled = true;
						this.cmdGetImg.Enabled = true;
					}
					else
					{
						this.cmdGetFuntion.Enabled = false;
						this.cmdGetImg.Enabled = false;
					}
					globalModule.gv_bChangeToolBar = true;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0002B19C File Offset: 0x0002959C
		private void cmdRemove_Click(object sender, EventArgs e)
		{
			int i = 0;
			checked
			{
				try
				{
					bool flag = MessageBox.Show("Bạn có thực sự muốn xóa nút này không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (flag)
					{
						int _index = this.lstButton.SelectedIndex;
						flag = (this.lstButton.Items.Count > 0);
						bool flag2;
						if (flag)
						{
							clsTbrButton clsTbrBtn = new clsTbrButton();
							flag = clsTbrBtn.bDelete(this.lstButton.SelectedItem.ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1));
							if (flag)
							{
								try
								{
									foreach (object obj in globalModule.gv_dsTbrBtn.Tables[0].Rows)
									{
										DataRow dr = (DataRow)obj;
										flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(Operators.ConcatenateObject(Conversions.ToString(this.lstButton.SelectedIndex) + "-", dr["sName"]), this.lstButton.SelectedItem, false), Operators.CompareObjectEqual(dr["FP_intRoleID"], globalModule.gv_intSubSysID, false)));
										if (flag2)
										{
											globalModule.gv_dsTbrBtn.Tables[0].Rows.Remove(dr);
											break;
										}
									}
								}
								finally
								{
									IEnumerator enumerator;
									flag2 = (enumerator is IDisposable);
									if (flag2)
									{
										(enumerator as IDisposable).Dispose();
									}
								}
								try
								{
									foreach (object obj2 in globalModule.gv_dsTbrBtn.Tables[0].Rows)
									{
										DataRow dr2 = (DataRow)obj2;
										flag2 = Conversions.ToBoolean(Operators.AndObject(Conversions.ToInteger(dr2["intOrder"]) > _index, Operators.CompareObjectEqual(dr2["FP_intRoleID"], globalModule.gv_intSubSysID, false)));
										if (flag2)
										{
											flag = clsTbrBtn.UpdateButton(Conversions.ToString(dr2["sName"]), "intOrder", Conversions.ToString(Operators.SubtractObject(dr2["intOrder"], 1)), true, false, "");
											if (flag)
											{
												i++;
												dr2["intOrder"] = Operators.SubtractObject(dr2["intOrder"], 1);
												int num = 0;
												int num2 = this.lstButton.Items.Count - 1;
												int j = num;
												for (;;)
												{
													int num3 = j;
													int num4 = num2;
													if (num3 > num4)
													{
														break;
													}
													flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(this.lstButton.Items[j].ToString(), Operators.ConcatenateObject(Conversions.ToString(j) + "-", dr2["sName"]), false), j != _index));
													if (flag2)
													{
														this.lstButton.Items[j] = Operators.ConcatenateObject(Operators.ConcatenateObject(dr2["intOrder"], "-"), this.lstButton.Items[j].ToString().Substring(this.lstButton.Items[j].ToString().IndexOf("-") + 1));
													}
													j++;
												}
											}
										}
									}
								}
								finally
								{
									IEnumerator enumerator2;
									flag2 = (enumerator2 is IDisposable);
									if (flag2)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
								globalModule.gv_dsTbrBtn.Tables[0].AcceptChanges();
								this.lstButton.Items.RemoveAt(this.lstButton.SelectedIndex);
								flag2 = (this.lstButton.Items.Count > 0);
								if (flag2)
								{
									flag = (_index <= this.lstButton.Items.Count - 1);
									if (flag)
									{
										this.lstButton.SelectedIndex = _index;
									}
									else
									{
										this.lstButton.SelectedIndex = _index - 1;
									}
								}
							}
						}
						flag2 = (this.lstButton.Items.Count == 0);
						if (flag2)
						{
							this.cmdRemove.Enabled = false;
							this.cmdGetFuntion.Enabled = false;
							this.cmdGetImg.Enabled = false;
						}
						globalModule.gv_bChangeToolBar = true;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0002B674 File Offset: 0x00029A74
		private void _KeyPress(object sender, KeyPressEventArgs e)
		{
			try
			{
				bool flag = Strings.Asc(e.KeyChar) == 13;
				if (flag)
				{
					e.Handled = true;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0002B6C4 File Offset: 0x00029AC4
		private void txtText_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0002B6C8 File Offset: 0x00029AC8
		private void UpdateDataRow(string pv_sName, string pv_sFieldName, string pv_sValue, bool pv_bIntValue = false, bool pv_bUpdatesRoleName = false, string pv_sRoleName = "")
		{
			try
			{
				clsTbrButton clsTbrBtn = new clsTbrButton();
				bool flag = clsTbrBtn.UpdateButton(pv_sName, pv_sFieldName, pv_sValue, pv_bIntValue, pv_bUpdatesRoleName, pv_sRoleName);
				if (flag)
				{
					try
					{
						foreach (object obj in globalModule.gv_dsTbrBtn.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							bool flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(Operators.ConcatenateObject(Conversions.ToString(this.lstButton.SelectedIndex) + "-", dr["sName"]), Conversions.ToString(this.lstButton.SelectedIndex) + "-" + pv_sName, false), Operators.CompareObjectEqual(dr["FP_intRoleID"], globalModule.gv_intSubSysID, false)));
							if (flag2)
							{
								if (pv_bUpdatesRoleName)
								{
									dr["sRoleName"] = pv_sRoleName;
									dr["intRolePerformed"] = Conversions.ToInteger(pv_sValue);
								}
								else if (pv_bIntValue)
								{
									dr[pv_sFieldName] = Conversions.ToInteger(pv_sValue);
								}
								else
								{
									dr[pv_sFieldName] = pv_sValue;
								}
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag3 = enumerator is IDisposable;
						if (flag3)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					globalModule.gv_dsTbrBtn.Tables[0].AcceptChanges();
					this.lstButton.Items[this.lstButton.SelectedIndex] = Conversions.ToString(this.lstButton.SelectedIndex) + "-" + this.txtName.Text.Trim();
				}
				else
				{
					this.txtName.Focus();
				}
				globalModule.gv_bChangeToolBar = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0002B8E4 File Offset: 0x00029CE4
		private void txtName_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					bool flag2 = !this.txtName.Text.Trim().Equals(string.Empty);
					if (flag2)
					{
						this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "sName", this.txtName.Text.Trim(), false, false, "");
					}
					else
					{
						MessageBox.Show("Tên không thể bỏ trống", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtName.Focus();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0002B9C0 File Offset: 0x00029DC0
		private void lstButton_SelectedIndexChanged(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					bool flag = !this.mv_bUpdating;
					if (flag)
					{
						bool flag2;
						try
						{
							foreach (object obj in globalModule.gv_dsTbrBtn.Tables[0].Rows)
							{
								DataRow dr = (DataRow)obj;
								flag2 = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(Operators.ConcatenateObject(Conversions.ToString(this.lstButton.SelectedIndex) + "-", dr["sName"]), this.lstButton.SelectedItem, false), Operators.CompareObjectEqual(dr["FP_intRoleID"], globalModule.gv_intSubSysID, false)));
								if (flag2)
								{
									this.txtName.Text = Conversions.ToString(dr["sName"]);
									this.txtFuntion.Text = Conversions.ToString(dr["sRoleName"]);
									this.txtText.Text = Conversions.ToString(dr["sText"]);
									this.cboStyle.SelectedIndex = Conversions.ToInteger(dr["intStyle"]);
									this.txtImgPath.Text = Conversions.ToString(dr["sIconPath"]);
									this.txtTTT.Text = Conversions.ToString(dr["sTTT"]);
									this.txtDesc.Text = Conversions.ToString(dr["sDesc"]);
									this.chkDisplayText.Checked = Conversions.ToBoolean(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr["intDisplayText"], 0, false), false, true));
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator;
							flag2 = (enumerator is IDisposable);
							if (flag2)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						flag2 = (this.lstButton.Items.Count <= 1);
						if (flag2)
						{
							this.cmdUp.Enabled = false;
							this.cmdDown.Enabled = false;
						}
						else
						{
							flag2 = (this.lstButton.SelectedIndex == 0);
							if (flag2)
							{
								this.cmdUp.Enabled = false;
								this.cmdDown.Enabled = true;
							}
							else
							{
								flag2 = (this.lstButton.SelectedIndex == this.lstButton.Items.Count - 1);
								if (flag2)
								{
									this.cmdUp.Enabled = true;
									this.cmdDown.Enabled = false;
								}
								else
								{
									flag2 = (this.lstButton.SelectedIndex > 0 & this.lstButton.SelectedIndex < this.lstButton.Items.Count - 1);
									if (flag2)
									{
										this.cmdUp.Enabled = true;
										this.cmdDown.Enabled = true;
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
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0002BCF8 File Offset: 0x0002A0F8
		private void chkDisplayText_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "intDisplayText", Conversions.ToString(Interaction.IIf(this.chkDisplayText.Checked, 1, 0)), true, false, "");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0002BD90 File Offset: 0x0002A190
		private void cboStyle_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "intStyle", Conversions.ToString(this.cboStyle.SelectedIndex), true, false, "");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x0002BE28 File Offset: 0x0002A228
		private void txtText_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "sText", this.txtText.Text.Trim(), false, false, "");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0002BEC0 File Offset: 0x0002A2C0
		private void txtFuntion_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "intRolePerformed", Conversions.ToString(globalModule.gv_intRolePerformed), true, true, this.txtFuntion.Text.Trim());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000479 RID: 1145 RVA: 0x0002BF5C File Offset: 0x0002A35C
		private void txtImgPath_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "sIconPath", this.txtImgPath.Text.Trim(), false, false, "");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x0002BFF4 File Offset: 0x0002A3F4
		private void txtTTT_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Return;
			if (flag)
			{
				try
				{
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "sTTT", this.txtTTT.Text.Trim(), false, false, "");
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x0002C08C File Offset: 0x0002A48C
		private void txtDesc_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = e.KeyCode == Keys.Return;
				if (flag)
				{
					this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(checked(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1)), "sDesc", this.txtDesc.Text.Trim(), false, false, "");
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x0002C124 File Offset: 0x0002A524
		private int intGetMax()
		{
			string s = "$";
			int num = 0;
			checked
			{
				int num2 = this.lstButton.Items.Count - 1;
				int i = num;
				for (;;)
				{
					int num3 = i;
					int num4 = num2;
					if (num3 > num4)
					{
						break;
					}
					s = s + this.lstButton.Items[i].ToString() + "$";
					i++;
				}
				int j = 0;
				int intGetMax;
				for (;;)
				{
					bool flag = Strings.InStr(s.ToUpper(), "BUTTON" + Conversions.ToString(j), CompareMethod.Text) > 0;
					if (!flag)
					{
						break;
					}
					j++;
					int num5 = j;
					int num4 = 1000;
					if (num5 > num4)
					{
						return intGetMax;
					}
				}
				intGetMax = j;
				return intGetMax;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0002C1C4 File Offset: 0x0002A5C4
		private void txtName_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0002C1C8 File Offset: 0x0002A5C8
		private void txtFuntion_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0002C1CC File Offset: 0x0002A5CC
		private void lstButton_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Keys keyCode = e.KeyCode;
				bool flag = keyCode == Keys.Delete;
				if (flag)
				{
					this.cmdRemove.PerformClick();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0002C220 File Offset: 0x0002A620
		private void cmdOK_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0002C22C File Offset: 0x0002A62C
		private void cmdUp_Click(object sender, EventArgs e)
		{
			int _Index = this.lstButton.SelectedIndex;
			string s = Conversions.ToString(this.lstButton.Items[_Index]);
			checked
			{
				this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "intOrder", Conversions.ToString(_Index - 1), true, false, "");
				this.UpdateDataRow(this.lstButton.Items[_Index - 1].ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "intOrder", Conversions.ToString(_Index), true, false, "");
				this.lstButton.Items[_Index] = Conversions.ToString(_Index) + "-" + this.lstButton.Items[_Index - 1].ToString().Substring(this.lstButton.Items[_Index - 1].ToString().IndexOf("-") + 1);
				this.lstButton.Items[_Index - 1] = (_Index - 1).ToString() + "-" + s.Substring(s.IndexOf("-") + 1);
				this.lstButton.SelectedIndex = _Index - 1;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0002C3AC File Offset: 0x0002A7AC
		private void cmdDown_Click(object sender, EventArgs e)
		{
			int _Index = this.lstButton.SelectedIndex;
			string s = Conversions.ToString(this.lstButton.Items[_Index]);
			checked
			{
				this.UpdateDataRow(this.lstButton.SelectedItem.ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "intOrder", Conversions.ToString(_Index + 1), true, false, "");
				this.UpdateDataRow(this.lstButton.Items[_Index + 1].ToString().Substring(this.lstButton.SelectedItem.ToString().IndexOf("-") + 1), "intOrder", Conversions.ToString(_Index), true, false, "");
				this.lstButton.Items[_Index] = _Index.ToString() + "-" + this.lstButton.Items[_Index + 1].ToString().Substring(this.lstButton.Items[_Index + 1].ToString().IndexOf("-") + 1);
				this.lstButton.Items[_Index + 1] = (_Index + 1).ToString() + "-" + s.Substring(s.IndexOf("-") + 1);
				this.lstButton.SelectedIndex = _Index + 1;
			}
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0002C52C File Offset: 0x0002A92C
		private void txtImgPath_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0002C530 File Offset: 0x0002A930
		private void Saveall()
		{
			clsTbrButton clsTbrBtn = new clsTbrButton();
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0002C568 File Offset: 0x0002A968
		private void txtTTT_TextChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x040001CC RID: 460
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x040001CD RID: 461
		public int mv_intParentID;

		// Token: 0x040001CE RID: 462
		public DataTable mv_DT;

		// Token: 0x040001CF RID: 463
		public DataView mv_DV;

		// Token: 0x040001D0 RID: 464
		public bool mv_bUpdating;

		// Token: 0x040001D2 RID: 466
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x040001D3 RID: 467
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x040001D4 RID: 468
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x040001D5 RID: 469
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x040001D6 RID: 470
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x040001D7 RID: 471
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x040001D8 RID: 472
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x040001D9 RID: 473
		[AccessedThroughProperty("cmdDown")]
		private Button _cmdDown;

		// Token: 0x040001DA RID: 474
		[AccessedThroughProperty("cmdUp")]
		private Button _cmdUp;

		// Token: 0x040001DB RID: 475
		[AccessedThroughProperty("cmdAdd")]
		private Button _cmdAdd;

		// Token: 0x040001DC RID: 476
		[AccessedThroughProperty("cmdRemove")]
		private Button _cmdRemove;

		// Token: 0x040001DD RID: 477
		[AccessedThroughProperty("cmdOK")]
		private Button _cmdOK;

		// Token: 0x040001DE RID: 478
		[AccessedThroughProperty("txtText")]
		private TextBox _txtText;

		// Token: 0x040001DF RID: 479
		[AccessedThroughProperty("txtFuntion")]
		private TextBox _txtFuntion;

		// Token: 0x040001E0 RID: 480
		[AccessedThroughProperty("txtImgPath")]
		private TextBox _txtImgPath;

		// Token: 0x040001E1 RID: 481
		[AccessedThroughProperty("txtTTT")]
		private TextBox _txtTTT;

		// Token: 0x040001E2 RID: 482
		[AccessedThroughProperty("cboStyle")]
		private ComboBox _cboStyle;

		// Token: 0x040001E3 RID: 483
		[AccessedThroughProperty("cmdGetFuntion")]
		private Button _cmdGetFuntion;

		// Token: 0x040001E4 RID: 484
		[AccessedThroughProperty("cmdGetImg")]
		private Button _cmdGetImg;

		// Token: 0x040001E5 RID: 485
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x040001E6 RID: 486
		[AccessedThroughProperty("txtDesc")]
		private TextBox _txtDesc;

		// Token: 0x040001E7 RID: 487
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x040001E8 RID: 488
		[AccessedThroughProperty("txtName")]
		private TextBox _txtName;

		// Token: 0x040001E9 RID: 489
		[AccessedThroughProperty("chkDisplayText")]
		private CheckBox _chkDisplayText;

		// Token: 0x040001EA RID: 490
		[AccessedThroughProperty("lstButton")]
		private ListBox _lstButton;

		// Token: 0x040001EB RID: 491
		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		// Token: 0x040001EC RID: 492
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x040001ED RID: 493
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;
	}
}
