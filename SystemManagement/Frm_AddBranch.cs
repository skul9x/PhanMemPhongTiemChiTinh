using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000014 RID: 20
	public partial class Frm_AddBranch : Form
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x000099D4 File Offset: 0x00007DD4
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = Frm_AddBranch.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = Frm_AddBranch.__ENCList.Count == Frm_AddBranch.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = Frm_AddBranch.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = Frm_AddBranch.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									Frm_AddBranch.__ENCList[num] = Frm_AddBranch.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						Frm_AddBranch.__ENCList.RemoveRange(num, Frm_AddBranch.__ENCList.Count - num);
						Frm_AddBranch.__ENCList.Capacity = Frm_AddBranch.__ENCList.Count;
					}
					Frm_AddBranch.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x060000B7 RID: 183 RVA: 0x00009AE4 File Offset: 0x00007EE4
		public Frm_AddBranch()
		{
			base.Load += this.Frm_AddBranch_Load;
			base.KeyDown += this.Frm_AddBranch_KeyDown;
			Frm_AddBranch.__ENCAddToList(this);
			this.mv_bInsert = true;
			this.InitializeComponent();
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00009B74 File Offset: 0x00007F74
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00009B8C File Offset: 0x00007F8C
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00009BEC File Offset: 0x00007FEC
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00009C04 File Offset: 0x00008004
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00009C10 File Offset: 0x00008010
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00009C28 File Offset: 0x00008028
		internal virtual TextBox txtBankCode
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtBankCode;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtBankCode = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00009C34 File Offset: 0x00008034
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00009C4C File Offset: 0x0000804C
		internal virtual TextBox txtPosition
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtPosition;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtPosition = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00009C58 File Offset: 0x00008058
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00009C70 File Offset: 0x00008070
		internal virtual TextBox txtProxyNumber
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtProxyNumber;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtProxyNumber = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00009C7C File Offset: 0x0000807C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00009C94 File Offset: 0x00008094
		internal virtual TextBox txtRepresentative
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtRepresentative;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtRepresentative = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00009CA0 File Offset: 0x000080A0
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00009CB8 File Offset: 0x000080B8
		internal virtual TextBox txtAccountCode
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtAccountCode;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtAccountCode = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00009CC4 File Offset: 0x000080C4
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00009CDC File Offset: 0x000080DC
		internal virtual TextBox txtTaxCode
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtTaxCode;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtTaxCode = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00009CE8 File Offset: 0x000080E8
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00009D00 File Offset: 0x00008100
		internal virtual TextBox txtEmail
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtEmail;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtEmail = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00009D0C File Offset: 0x0000810C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00009D24 File Offset: 0x00008124
		internal virtual TextBox txtFax
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFax;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFax = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00009D30 File Offset: 0x00008130
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00009D48 File Offset: 0x00008148
		internal virtual TextBox txtPhone
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtPhone;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtPhone = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00009D54 File Offset: 0x00008154
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00009D6C File Offset: 0x0000816C
		internal virtual TextBox txtAddress
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtAddress;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtAddress = value;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00009D78 File Offset: 0x00008178
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00009D90 File Offset: 0x00008190
		internal virtual TextBox txtUnitName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtUnitName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtUnitName = value;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00009D9C File Offset: 0x0000819C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x00009DB4 File Offset: 0x000081B4
		internal virtual TextBox txtUnitCode
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtUnitCode;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtUnitCode = value;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00009DC0 File Offset: 0x000081C0
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x00009DD8 File Offset: 0x000081D8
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

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00009DE4 File Offset: 0x000081E4
		// (set) Token: 0x060000D8 RID: 216 RVA: 0x00009DFC File Offset: 0x000081FC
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

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00009E08 File Offset: 0x00008208
		// (set) Token: 0x060000DA RID: 218 RVA: 0x00009E20 File Offset: 0x00008220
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

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00009E2C File Offset: 0x0000822C
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00009E44 File Offset: 0x00008244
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

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00009E50 File Offset: 0x00008250
		// (set) Token: 0x060000DE RID: 222 RVA: 0x00009E68 File Offset: 0x00008268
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

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00009E74 File Offset: 0x00008274
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00009E8C File Offset: 0x0000828C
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

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00009E98 File Offset: 0x00008298
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00009EB0 File Offset: 0x000082B0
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

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00009EBC File Offset: 0x000082BC
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x00009ED4 File Offset: 0x000082D4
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

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00009EE0 File Offset: 0x000082E0
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00009EF8 File Offset: 0x000082F8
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

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00009F04 File Offset: 0x00008304
		// (set) Token: 0x060000E8 RID: 232 RVA: 0x00009F1C File Offset: 0x0000831C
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00009F28 File Offset: 0x00008328
		// (set) Token: 0x060000EA RID: 234 RVA: 0x00009F40 File Offset: 0x00008340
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

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00009F4C File Offset: 0x0000834C
		// (set) Token: 0x060000EC RID: 236 RVA: 0x00009F64 File Offset: 0x00008364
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

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00009F70 File Offset: 0x00008370
		// (set) Token: 0x060000EE RID: 238 RVA: 0x00009F88 File Offset: 0x00008388
		internal virtual TextBox txtHotPhone
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtHotPhone;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtHotPhone = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00009F94 File Offset: 0x00008394
		// (set) Token: 0x060000F0 RID: 240 RVA: 0x00009FAC File Offset: 0x000083AC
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00009FB8 File Offset: 0x000083B8
		// (set) Token: 0x060000F2 RID: 242 RVA: 0x00009FD0 File Offset: 0x000083D0
		internal virtual TextBox txtSupportPhone
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtSupportPhone;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtSupportPhone = value;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00009FDC File Offset: 0x000083DC
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x00009FF4 File Offset: 0x000083F4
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

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x0000A000 File Offset: 0x00008400
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x0000A018 File Offset: 0x00008418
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

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000A078 File Offset: 0x00008478
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x0000A090 File Offset: 0x00008490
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x0000A09C File Offset: 0x0000849C
		// (set) Token: 0x060000FA RID: 250 RVA: 0x0000A0B4 File Offset: 0x000084B4
		internal virtual TextBox txtwebsite
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtwebsite;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtwebsite = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000FB RID: 251 RVA: 0x0000A0C0 File Offset: 0x000084C0
		// (set) Token: 0x060000FC RID: 252 RVA: 0x0000A0D8 File Offset: 0x000084D8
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

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000FD RID: 253 RVA: 0x0000A0E4 File Offset: 0x000084E4
		// (set) Token: 0x060000FE RID: 254 RVA: 0x0000A0FC File Offset: 0x000084FC
		internal virtual PictureBox picIcon
		{
			[DebuggerNonUserCode]
			get
			{
				return this._picIcon;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.picIcon_Click);
				bool flag = this._picIcon != null;
				if (flag)
				{
					this._picIcon.Click -= value2;
				}
				this._picIcon = value;
				flag = (this._picIcon != null);
				if (flag)
				{
					this._picIcon.Click += value2;
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000FF RID: 255 RVA: 0x0000A15C File Offset: 0x0000855C
		// (set) Token: 0x06000100 RID: 256 RVA: 0x0000A174 File Offset: 0x00008574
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

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000101 RID: 257 RVA: 0x0000A1D4 File Offset: 0x000085D4
		// (set) Token: 0x06000102 RID: 258 RVA: 0x0000A1EC File Offset: 0x000085EC
		internal virtual TextBox txtParentBranchName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtParentBranchName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtParentBranchName = value;
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x0000BB94 File Offset: 0x00009F94
		private void cmdSave_Click(object sender, EventArgs e)
		{
			bool flag = this.txtUnitCode.Text.Trim().Equals(string.Empty);
			if (flag)
			{
				MessageBox.Show("Bạn phải nhập mã chi nhánh", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				this.txtUnitCode.Focus();
			}
			else
			{
				flag = this.txtUnitName.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Bạn phải nhập tên chi nhánh", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.txtUnitName.Focus();
				}
				else
				{
					flag = this.txtParentBranchName.Text.Trim().Equals(string.Empty);
					if (flag)
					{
						MessageBox.Show("Bạn phải nhập tên chi nhánh cấp trên", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.txtParentBranchName.Focus();
					}
					else
					{
						byte[] arrLogo = new byte[1];
						PictureBox picIcon = this.picIcon;
						Image image = picIcon.Image;
						this.Image2Byte(ref image, ref arrLogo);
						picIcon.Image = image;
						SqlCommand sv_oCmd = new SqlCommand();
						flag = this.mv_bInsert;
						string sv_ssql;
						if (flag)
						{
							sv_ssql = "INSERT INTO Sys_MANAGEMENTUNIT(PK_sBranchID,sName,sParentBranchName,sAddress,sPhone,sHotPhone,sDutyPhone,sFAX,sEMAIL,sTaxCode,sAccountID,sRepresentative,sPosition,sProxyNumber,sBankCode,website,logo) ";
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								" VALUES(N'",
								globalModule.ValidData(this.txtUnitCode.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtUnitName.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtParentBranchName.Text.Trim()),
								"',"
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"N'",
								globalModule.ValidData(this.txtAddress.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtPhone.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtHotPhone.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtSupportPhone.Text.Trim()),
								"',"
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"N'",
								globalModule.ValidData(this.txtFax.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtEmail.Text.Trim()),
								"',"
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"N'",
								globalModule.ValidData(this.txtTaxCode.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtAccountCode.Text.Trim()),
								"',"
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"N'",
								globalModule.ValidData(this.txtRepresentative.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtPosition.Text.Trim()),
								"',"
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"N'",
								globalModule.ValidData(this.txtProxyNumber.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtBankCode.Text.Trim()),
								"',N'",
								globalModule.ValidData(this.txtwebsite.Text.Trim()),
								"')"
							});
						}
						else
						{
							sv_ssql = "UPDATE Sys_MANAGEMENTUNIT SET sName=N'" + globalModule.ValidData(this.txtUnitName.Text.Trim()) + "',sAddress=N'" + globalModule.ValidData(this.txtAddress.Text.Trim());
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"',sPhone=N'",
								globalModule.ValidData(this.txtPhone.Text.Trim()),
								"',sFAX=N'",
								globalModule.ValidData(this.txtFax.Text.Trim()),
								"',sParentBranchName=N'",
								globalModule.ValidData(this.txtParentBranchName.Text.Trim())
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"',sEMAIL=N'",
								globalModule.ValidData(this.txtEmail.Text.Trim()),
								"',sTaxCode=N'",
								globalModule.ValidData(this.txtTaxCode.Text.Trim())
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"',sAccountID=N'",
								globalModule.ValidData(this.txtAccountCode.Text.Trim()),
								"',sRepresentative=N'",
								globalModule.ValidData(this.txtRepresentative.Text.Trim())
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"',sPosition=N'",
								globalModule.ValidData(this.txtPosition.Text.Trim()),
								"',sProxyNumber=N'",
								globalModule.ValidData(this.txtProxyNumber.Text.Trim())
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"',sHotPhone=N'",
								globalModule.ValidData(this.txtHotPhone.Text.Trim()),
								"',sDutyPhone=N'",
								globalModule.ValidData(this.txtSupportPhone.Text.Trim())
							});
							sv_ssql = string.Concat(new string[]
							{
								sv_ssql,
								"',sBankCode=N'",
								globalModule.ValidData(this.txtBankCode.Text.Trim()),
								"',website=N'",
								globalModule.ValidData(this.txtwebsite.Text.Trim()),
								"' WHERE PK_sBranchID=N'",
								globalModule.gv_sBranchID,
								"'"
							});
						}
						try
						{
							SqlCommand sqlCommand = sv_oCmd;
							sqlCommand.Connection = globalVariables.SqlConn;
							sqlCommand.CommandType = CommandType.Text;
							sqlCommand.CommandText = sv_ssql;
							sqlCommand.ExecuteNonQuery();
							flag = globalModule.IsNothingOrDBNull(arrLogo);
							if (flag)
							{
								sv_ssql = "UPDATE Sys_MANAGEMENTUNIT set logo=null WHERE PK_sBranchID=N'" + globalModule.gv_sBranchID + "'";
							}
							else
							{
								sv_ssql = "UPDATE Sys_MANAGEMENTUNIT set logo=@_objData WHERE PK_sBranchID=N'" + globalModule.gv_sBranchID + "'";
							}
							SqlCommand cmd = new SqlCommand(sv_ssql, globalVariables.SqlConn);
							flag = !globalModule.IsNothingOrDBNull(arrLogo);
							if (flag)
							{
								cmd.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = arrLogo;
							}
							cmd.ExecuteNonQuery();
							globalModule.gv_sBranchID = this.txtUnitCode.Text.Trim();
							globalModule.gv_sBranchName = this.txtUnitName.Text.Trim();
							flag = this.mv_bInsert;
							if (flag)
							{
								MessageBox.Show("Đã thêm đơn vị làm việc thành công. Bạn có thể phải Config lại file cấu hình cho lần chạy kế tiếp!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.Close();
							}
							else
							{
								MessageBox.Show("Cập nhật thông tin đơn vị làm việc thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								this.Close();
							}
						}
						catch (Exception ex)
						{
						}
					}
				}
			}
		}

		// Token: 0x06000105 RID: 261 RVA: 0x0000C3BC File Offset: 0x0000A7BC
		private void Frm_AddBranch_Load(object sender, EventArgs e)
		{
			bool flag = this.mv_bInsert;
			if (!flag)
			{
				this.txtUnitCode.Enabled = false;
				this.txtUnitCode.BackColor = Color.WhiteSmoke;
				this.LoadBranchInfo();
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x0000C400 File Offset: 0x0000A800
		private void LoadBranchInfo()
		{
			SqlDataAdapter da = new SqlDataAdapter("SELECT * from Sys_MANAGEMENTUNIT WHERE PK_sBranchID=N'" + globalModule.gv_sBranchID + "'", globalVariables.SqlConn);
			DataTable dt = new DataTable();
			try
			{
				da.Fill(dt);
				bool flag = dt.Rows.Count > 0;
				if (flag)
				{
					DataRow dataRow = dt.Rows[0];
					this.txtAccountCode.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sAccountID"]));
					this.txtAddress.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sAddress"]));
					this.txtParentBranchName.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sParentBranchName"]));
					this.txtBankCode.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sBankCode"]));
					this.txtEmail.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sEMAIL"]));
					this.txtFax.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sFAX"]));
					this.txtHotPhone.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sHotPhone"]));
					this.txtPhone.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sPhone"]));
					this.txtPosition.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sPosition"]));
					this.txtProxyNumber.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sProxyNumber"]));
					this.txtRepresentative.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sRepresentative"]));
					this.txtSupportPhone.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sDutyPhone"]));
					this.txtTaxCode.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sTaxCode"]));
					this.txtUnitCode.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["PK_sBranchID"]));
					this.txtUnitName.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["sName"]));
					this.txtwebsite.Text = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dt.Rows[0]["website"]));
					flag = (dt.Rows[0]["logo"] != null);
					if (flag)
					{
						byte[] imageData = (byte[])dt.Rows[0]["logo"];
						Image newImage;
						this.Byte2Image(ref newImage, imageData);
						this.picIcon.Image = newImage;
					}
					else
					{
						this.picIcon.Image = null;
					}
				}
				this.txtUnitName.Focus();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x0000C7C8 File Offset: 0x0000ABC8
		public void Byte2Image(ref Image NewImage, byte[] ByteArr)
		{
			try
			{
				bool flag = ByteArr.GetUpperBound(0) > 0;
				if (flag)
				{
					MemoryStream ImageStream = new MemoryStream(ByteArr);
					NewImage = Image.FromStream(ImageStream);
				}
				else
				{
					NewImage = null;
				}
			}
			catch (Exception ex)
			{
				NewImage = null;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000C824 File Offset: 0x0000AC24
		public void Image2Byte(ref Image NewImage, ref byte[] ByteArr)
		{
			checked
			{
				try
				{
					ByteArr = new byte[1];
					bool flag = NewImage != null;
					if (flag)
					{
						MemoryStream ImageStream = new MemoryStream();
						NewImage.Save(ImageStream, ImageFormat.Jpeg);
						ByteArr = new byte[(int)(ImageStream.Length - 1L) + 1];
						ImageStream.Position = 0L;
						ImageStream.Read(ByteArr, 0, (int)ImageStream.Length);
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x0000C8AC File Offset: 0x0000ACAC
		private void Frm_AddBranch_KeyDown(object sender, KeyEventArgs e)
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
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000C8E8 File Offset: 0x0000ACE8
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000C8F4 File Offset: 0x0000ACF4
		private void picIcon_Click(object sender, EventArgs e)
		{
			try
			{
				OpenFileDialog openDiag = new OpenFileDialog();
				openDiag.Title = "Chọn biểu tượng cho Menu";
				openDiag.Filter = "Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
				bool flag = openDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					this.picIcon.Image = Image.FromFile(openDiag.FileName);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Icon bạn vừa chọn không sử dụng được. Mời bạn chọn lại!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000C97C File Offset: 0x0000AD7C
		private void cmdDel_Click(object sender, EventArgs e)
		{
			this.picIcon.Image = null;
		}

		// Token: 0x0400003F RID: 63
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000040 RID: 64
		public bool mv_bInsert;

		// Token: 0x04000042 RID: 66
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x04000043 RID: 67
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000044 RID: 68
		[AccessedThroughProperty("txtBankCode")]
		private TextBox _txtBankCode;

		// Token: 0x04000045 RID: 69
		[AccessedThroughProperty("txtPosition")]
		private TextBox _txtPosition;

		// Token: 0x04000046 RID: 70
		[AccessedThroughProperty("txtProxyNumber")]
		private TextBox _txtProxyNumber;

		// Token: 0x04000047 RID: 71
		[AccessedThroughProperty("txtRepresentative")]
		private TextBox _txtRepresentative;

		// Token: 0x04000048 RID: 72
		[AccessedThroughProperty("txtAccountCode")]
		private TextBox _txtAccountCode;

		// Token: 0x04000049 RID: 73
		[AccessedThroughProperty("txtTaxCode")]
		private TextBox _txtTaxCode;

		// Token: 0x0400004A RID: 74
		[AccessedThroughProperty("txtEmail")]
		private TextBox _txtEmail;

		// Token: 0x0400004B RID: 75
		[AccessedThroughProperty("txtFax")]
		private TextBox _txtFax;

		// Token: 0x0400004C RID: 76
		[AccessedThroughProperty("txtPhone")]
		private TextBox _txtPhone;

		// Token: 0x0400004D RID: 77
		[AccessedThroughProperty("txtAddress")]
		private TextBox _txtAddress;

		// Token: 0x0400004E RID: 78
		[AccessedThroughProperty("txtUnitName")]
		private TextBox _txtUnitName;

		// Token: 0x0400004F RID: 79
		[AccessedThroughProperty("txtUnitCode")]
		private TextBox _txtUnitCode;

		// Token: 0x04000050 RID: 80
		[AccessedThroughProperty("Label12")]
		private Label _Label12;

		// Token: 0x04000051 RID: 81
		[AccessedThroughProperty("Label11")]
		private Label _Label11;

		// Token: 0x04000052 RID: 82
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x04000053 RID: 83
		[AccessedThroughProperty("Label9")]
		private Label _Label9;

		// Token: 0x04000054 RID: 84
		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		// Token: 0x04000055 RID: 85
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x04000056 RID: 86
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x04000057 RID: 87
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x04000058 RID: 88
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000059 RID: 89
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400005A RID: 90
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400005B RID: 91
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x0400005C RID: 92
		[AccessedThroughProperty("txtHotPhone")]
		private TextBox _txtHotPhone;

		// Token: 0x0400005D RID: 93
		[AccessedThroughProperty("Label14")]
		private Label _Label14;

		// Token: 0x0400005E RID: 94
		[AccessedThroughProperty("txtSupportPhone")]
		private TextBox _txtSupportPhone;

		// Token: 0x0400005F RID: 95
		[AccessedThroughProperty("Label15")]
		private Label _Label15;

		// Token: 0x04000060 RID: 96
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000061 RID: 97
		[AccessedThroughProperty("Label13")]
		private Label _Label13;

		// Token: 0x04000062 RID: 98
		[AccessedThroughProperty("txtwebsite")]
		private TextBox _txtwebsite;

		// Token: 0x04000063 RID: 99
		[AccessedThroughProperty("Label16")]
		private Label _Label16;

		// Token: 0x04000064 RID: 100
		[AccessedThroughProperty("picIcon")]
		private PictureBox _picIcon;

		// Token: 0x04000065 RID: 101
		[AccessedThroughProperty("cmdDel")]
		private Button _cmdDel;

		// Token: 0x04000066 RID: 102
		[AccessedThroughProperty("txtParentBranchName")]
		private TextBox _txtParentBranchName;
	}
}
