using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000022 RID: 34
	public partial class frm_UpdateVersionBatch : Form
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x0002F3D0 File Offset: 0x0002D7D0
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_UpdateVersionBatch.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_UpdateVersionBatch.__ENCList.Count == frm_UpdateVersionBatch.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_UpdateVersionBatch.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_UpdateVersionBatch.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_UpdateVersionBatch.__ENCList[num] = frm_UpdateVersionBatch.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_UpdateVersionBatch.__ENCList.RemoveRange(num, frm_UpdateVersionBatch.__ENCList.Count - num);
						frm_UpdateVersionBatch.__ENCList.Capacity = frm_UpdateVersionBatch.__ENCList.Count;
					}
					frm_UpdateVersionBatch.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x060004C3 RID: 1219 RVA: 0x0002F4E0 File Offset: 0x0002D8E0
		public frm_UpdateVersionBatch()
		{
			base.Load += this.frm_UpdateVersionBatch_Load;
			frm_UpdateVersionBatch.__ENCAddToList(this);
			this.i = 1;
			this.InitializeComponent();
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0002F550 File Offset: 0x0002D950
		// (set) Token: 0x060004C6 RID: 1222 RVA: 0x0002F568 File Offset: 0x0002D968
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

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0002F574 File Offset: 0x0002D974
		// (set) Token: 0x060004C8 RID: 1224 RVA: 0x0002F58C File Offset: 0x0002D98C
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

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0002F598 File Offset: 0x0002D998
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x0002F5B0 File Offset: 0x0002D9B0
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

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x0002F5BC File Offset: 0x0002D9BC
		// (set) Token: 0x060004CC RID: 1228 RVA: 0x0002F5D4 File Offset: 0x0002D9D4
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

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x0002F634 File Offset: 0x0002DA34
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x0002F64C File Offset: 0x0002DA4C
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

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0002F658 File Offset: 0x0002DA58
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0002F670 File Offset: 0x0002DA70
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

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0002F67C File Offset: 0x0002DA7C
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x0002F694 File Offset: 0x0002DA94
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

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x0002F6A0 File Offset: 0x0002DAA0
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x0002F6B8 File Offset: 0x0002DAB8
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

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x0002F6C4 File Offset: 0x0002DAC4
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0002F6DC File Offset: 0x0002DADC
		internal virtual TextBox txtFile5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFile5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFile5 = value;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0002F6E8 File Offset: 0x0002DAE8
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x0002F700 File Offset: 0x0002DB00
		internal virtual TextBox txtFile4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFile4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFile4 = value;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0002F70C File Offset: 0x0002DB0C
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x0002F724 File Offset: 0x0002DB24
		internal virtual TextBox txtFile3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFile3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFile3 = value;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0002F730 File Offset: 0x0002DB30
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0002F748 File Offset: 0x0002DB48
		internal virtual TextBox txtFile2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFile2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFile2 = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0002F754 File Offset: 0x0002DB54
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0002F76C File Offset: 0x0002DB6C
		internal virtual TextBox txtFile1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFile1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFile1 = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0002F778 File Offset: 0x0002DB78
		// (set) Token: 0x060004E0 RID: 1248 RVA: 0x0002F790 File Offset: 0x0002DB90
		internal virtual CheckBox chkPatch1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkPatch1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkPatch1 = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x0002F79C File Offset: 0x0002DB9C
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x0002F7B4 File Offset: 0x0002DBB4
		internal virtual Button cmdFilePath5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdFilePath5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdFilePath1_Click);
				bool flag = this._cmdFilePath5 != null;
				if (flag)
				{
					this._cmdFilePath5.Click -= value2;
				}
				this._cmdFilePath5 = value;
				flag = (this._cmdFilePath5 != null);
				if (flag)
				{
					this._cmdFilePath5.Click += value2;
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0002F814 File Offset: 0x0002DC14
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x0002F82C File Offset: 0x0002DC2C
		internal virtual Button cmdFilePath4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdFilePath4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdFilePath1_Click);
				bool flag = this._cmdFilePath4 != null;
				if (flag)
				{
					this._cmdFilePath4.Click -= value2;
				}
				this._cmdFilePath4 = value;
				flag = (this._cmdFilePath4 != null);
				if (flag)
				{
					this._cmdFilePath4.Click += value2;
				}
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0002F88C File Offset: 0x0002DC8C
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0002F8A4 File Offset: 0x0002DCA4
		internal virtual Button cmdFilePath3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdFilePath3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdFilePath1_Click);
				bool flag = this._cmdFilePath3 != null;
				if (flag)
				{
					this._cmdFilePath3.Click -= value2;
				}
				this._cmdFilePath3 = value;
				flag = (this._cmdFilePath3 != null);
				if (flag)
				{
					this._cmdFilePath3.Click += value2;
				}
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0002F904 File Offset: 0x0002DD04
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0002F91C File Offset: 0x0002DD1C
		internal virtual Button cmdFilePath2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdFilePath2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdFilePath1_Click);
				bool flag = this._cmdFilePath2 != null;
				if (flag)
				{
					this._cmdFilePath2.Click -= value2;
				}
				this._cmdFilePath2 = value;
				flag = (this._cmdFilePath2 != null);
				if (flag)
				{
					this._cmdFilePath2.Click += value2;
				}
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0002F97C File Offset: 0x0002DD7C
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0002F994 File Offset: 0x0002DD94
		internal virtual Button cmdFilePath1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdFilePath1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdFilePath1_Click);
				bool flag = this._cmdFilePath1 != null;
				if (flag)
				{
					this._cmdFilePath1.Click -= value2;
				}
				this._cmdFilePath1 = value;
				flag = (this._cmdFilePath1 != null);
				if (flag)
				{
					this._cmdFilePath1.Click += value2;
				}
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0002F9F4 File Offset: 0x0002DDF4
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0002FA0C File Offset: 0x0002DE0C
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

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0002FA18 File Offset: 0x0002DE18
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0002FA30 File Offset: 0x0002DE30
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x0002FA3C File Offset: 0x0002DE3C
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x0002FA54 File Offset: 0x0002DE54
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0002FA60 File Offset: 0x0002DE60
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0002FA78 File Offset: 0x0002DE78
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

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x0002FA84 File Offset: 0x0002DE84
		// (set) Token: 0x060004F4 RID: 1268 RVA: 0x0002FA9C File Offset: 0x0002DE9C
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

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x0002FAA8 File Offset: 0x0002DEA8
		// (set) Token: 0x060004F6 RID: 1270 RVA: 0x0002FAC0 File Offset: 0x0002DEC0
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

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x0002FACC File Offset: 0x0002DECC
		// (set) Token: 0x060004F8 RID: 1272 RVA: 0x0002FAE4 File Offset: 0x0002DEE4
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

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x0002FAF0 File Offset: 0x0002DEF0
		// (set) Token: 0x060004FA RID: 1274 RVA: 0x0002FB08 File Offset: 0x0002DF08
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

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x0002FB14 File Offset: 0x0002DF14
		// (set) Token: 0x060004FC RID: 1276 RVA: 0x0002FB2C File Offset: 0x0002DF2C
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

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x0002FB38 File Offset: 0x0002DF38
		// (set) Token: 0x060004FE RID: 1278 RVA: 0x0002FB50 File Offset: 0x0002DF50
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

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x0002FB5C File Offset: 0x0002DF5C
		// (set) Token: 0x06000500 RID: 1280 RVA: 0x0002FB74 File Offset: 0x0002DF74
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

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x0002FB80 File Offset: 0x0002DF80
		// (set) Token: 0x06000502 RID: 1282 RVA: 0x0002FB98 File Offset: 0x0002DF98
		internal virtual TextBox txtVersion5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVersion5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVersion5 = value;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x0002FBA4 File Offset: 0x0002DFA4
		// (set) Token: 0x06000504 RID: 1284 RVA: 0x0002FBBC File Offset: 0x0002DFBC
		internal virtual TextBox txtCapacity5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtCapacity5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtCapacity5 = value;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0002FBC8 File Offset: 0x0002DFC8
		// (set) Token: 0x06000506 RID: 1286 RVA: 0x0002FBE0 File Offset: 0x0002DFE0
		internal virtual CheckBox chkPatch5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkPatch5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkPatch5 = value;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0002FBEC File Offset: 0x0002DFEC
		// (set) Token: 0x06000508 RID: 1288 RVA: 0x0002FC04 File Offset: 0x0002E004
		internal virtual CheckBox chkCompressFile5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCompressFile5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCompressFile5 = value;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0002FC10 File Offset: 0x0002E010
		// (set) Token: 0x0600050A RID: 1290 RVA: 0x0002FC28 File Offset: 0x0002E028
		internal virtual TextBox txtVersion4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVersion4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVersion4 = value;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0002FC34 File Offset: 0x0002E034
		// (set) Token: 0x0600050C RID: 1292 RVA: 0x0002FC4C File Offset: 0x0002E04C
		internal virtual TextBox txtCapacity4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtCapacity4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtCapacity4 = value;
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0002FC58 File Offset: 0x0002E058
		// (set) Token: 0x0600050E RID: 1294 RVA: 0x0002FC70 File Offset: 0x0002E070
		internal virtual CheckBox chkPatch4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkPatch4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkPatch4 = value;
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0002FC7C File Offset: 0x0002E07C
		// (set) Token: 0x06000510 RID: 1296 RVA: 0x0002FC94 File Offset: 0x0002E094
		internal virtual CheckBox chkCompressFile4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCompressFile4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCompressFile4 = value;
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0002FCA0 File Offset: 0x0002E0A0
		// (set) Token: 0x06000512 RID: 1298 RVA: 0x0002FCB8 File Offset: 0x0002E0B8
		internal virtual TextBox txtVersion3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVersion3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVersion3 = value;
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x0002FCC4 File Offset: 0x0002E0C4
		// (set) Token: 0x06000514 RID: 1300 RVA: 0x0002FCDC File Offset: 0x0002E0DC
		internal virtual TextBox txtCapacity3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtCapacity3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtCapacity3 = value;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x0002FCE8 File Offset: 0x0002E0E8
		// (set) Token: 0x06000516 RID: 1302 RVA: 0x0002FD00 File Offset: 0x0002E100
		internal virtual CheckBox chkPatch3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkPatch3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkPatch3 = value;
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0002FD0C File Offset: 0x0002E10C
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x0002FD24 File Offset: 0x0002E124
		internal virtual CheckBox chkCompressFile3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCompressFile3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCompressFile3 = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0002FD30 File Offset: 0x0002E130
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x0002FD48 File Offset: 0x0002E148
		internal virtual TextBox txtVersion2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVersion2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVersion2 = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x0002FD54 File Offset: 0x0002E154
		// (set) Token: 0x0600051C RID: 1308 RVA: 0x0002FD6C File Offset: 0x0002E16C
		internal virtual TextBox txtCapacity2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtCapacity2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtCapacity2 = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0002FD78 File Offset: 0x0002E178
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0002FD90 File Offset: 0x0002E190
		internal virtual CheckBox chkPatch2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkPatch2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkPatch2 = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0002FD9C File Offset: 0x0002E19C
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0002FDB4 File Offset: 0x0002E1B4
		internal virtual CheckBox chkCompressFile2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCompressFile2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCompressFile2 = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0002FDC0 File Offset: 0x0002E1C0
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0002FDD8 File Offset: 0x0002E1D8
		internal virtual TextBox txtVersion1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtVersion1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtVersion1 = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0002FDE4 File Offset: 0x0002E1E4
		// (set) Token: 0x06000524 RID: 1316 RVA: 0x0002FDFC File Offset: 0x0002E1FC
		internal virtual TextBox txtCapacity1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtCapacity1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtCapacity1 = value;
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0002FE08 File Offset: 0x0002E208
		// (set) Token: 0x06000526 RID: 1318 RVA: 0x0002FE20 File Offset: 0x0002E220
		internal virtual CheckBox chkCompressFile1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCompressFile1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._chkCompressFile1 = value;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0002FE2C File Offset: 0x0002E22C
		// (set) Token: 0x06000528 RID: 1320 RVA: 0x0002FE44 File Offset: 0x0002E244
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
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox1 != null;
				if (flag)
				{
					this._PictureBox1.Click -= value2;
				}
				this._PictureBox1 = value;
				flag = (this._PictureBox1 != null);
				if (flag)
				{
					this._PictureBox1.Click += value2;
				}
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0002FEA4 File Offset: 0x0002E2A4
		// (set) Token: 0x0600052A RID: 1322 RVA: 0x0002FEBC File Offset: 0x0002E2BC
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

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0002FEC8 File Offset: 0x0002E2C8
		// (set) Token: 0x0600052C RID: 1324 RVA: 0x0002FEE0 File Offset: 0x0002E2E0
		internal virtual PictureBox PictureBox2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox2 != null;
				if (flag)
				{
					this._PictureBox2.Click -= value2;
				}
				this._PictureBox2 = value;
				flag = (this._PictureBox2 != null);
				if (flag)
				{
					this._PictureBox2.Click += value2;
				}
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0002FF40 File Offset: 0x0002E340
		// (set) Token: 0x0600052E RID: 1326 RVA: 0x0002FF58 File Offset: 0x0002E358
		internal virtual PictureBox PictureBox3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox3 != null;
				if (flag)
				{
					this._PictureBox3.Click -= value2;
				}
				this._PictureBox3 = value;
				flag = (this._PictureBox3 != null);
				if (flag)
				{
					this._PictureBox3.Click += value2;
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0002FFB8 File Offset: 0x0002E3B8
		// (set) Token: 0x06000530 RID: 1328 RVA: 0x0002FFD0 File Offset: 0x0002E3D0
		internal virtual PictureBox PictureBox4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox4 != null;
				if (flag)
				{
					this._PictureBox4.Click -= value2;
				}
				this._PictureBox4 = value;
				flag = (this._PictureBox4 != null);
				if (flag)
				{
					this._PictureBox4.Click += value2;
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000531 RID: 1329 RVA: 0x00030030 File Offset: 0x0002E430
		// (set) Token: 0x06000532 RID: 1330 RVA: 0x00030048 File Offset: 0x0002E448
		internal virtual PictureBox PictureBox5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox5 != null;
				if (flag)
				{
					this._PictureBox5.Click -= value2;
				}
				this._PictureBox5 = value;
				flag = (this._PictureBox5 != null);
				if (flag)
				{
					this._PictureBox5.Click += value2;
				}
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000533 RID: 1331 RVA: 0x000300A8 File Offset: 0x0002E4A8
		// (set) Token: 0x06000534 RID: 1332 RVA: 0x000300C0 File Offset: 0x0002E4C0
		internal virtual PictureBox PictureBox6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PictureBox6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.PictureBox1_Click);
				bool flag = this._PictureBox6 != null;
				if (flag)
				{
					this._PictureBox6.Click -= value2;
				}
				this._PictureBox6 = value;
				flag = (this._PictureBox6 != null);
				if (flag)
				{
					this._PictureBox6.Click += value2;
				}
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00032CD8 File Offset: 0x000310D8
		private void frm_UpdateVersionBatch_Load(object sender, EventArgs e)
		{
			this.txtFile1.BackColor = Color.WhiteSmoke;
			this.txtFile2.BackColor = Color.WhiteSmoke;
			this.txtFile3.BackColor = Color.WhiteSmoke;
			this.txtFile4.BackColor = Color.WhiteSmoke;
			this.txtFile5.BackColor = Color.WhiteSmoke;
			this.PictureBox2.Location = this.PictureBox1.Location;
			this.PictureBox2.Size = this.PictureBox1.Size;
			this.PictureBox3.Location = this.PictureBox1.Location;
			this.PictureBox3.Size = this.PictureBox1.Size;
			this.PictureBox4.Location = this.PictureBox1.Location;
			this.PictureBox4.Size = this.PictureBox1.Size;
			this.PictureBox5.Location = this.PictureBox1.Location;
			this.PictureBox5.Size = this.PictureBox1.Size;
			this.PictureBox6.Location = this.PictureBox1.Location;
			this.PictureBox6.Size = this.PictureBox1.Size;
			this.PictureBox1.BringToFront();
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x00032E30 File Offset: 0x00031230
		private void cmdFilePath1_Click(object sender, EventArgs e)
		{
			object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
			bool flag = Operators.ConditionalCompareObjectEqual(left, this.cmdFilePath1.Name, false);
			if (flag)
			{
				this.OpenFileVersion(this.txtFile1, this.txtCapacity1, this.txtVersion1);
			}
			else
			{
				flag = Operators.ConditionalCompareObjectEqual(left, this.cmdFilePath2.Name, false);
				if (flag)
				{
					this.OpenFileVersion(this.txtFile2, this.txtCapacity2, this.txtVersion2);
				}
				else
				{
					flag = Operators.ConditionalCompareObjectEqual(left, this.cmdFilePath3.Name, false);
					if (flag)
					{
						this.OpenFileVersion(this.txtFile3, this.txtCapacity3, this.txtVersion3);
					}
					else
					{
						flag = Operators.ConditionalCompareObjectEqual(left, this.cmdFilePath4.Name, false);
						if (flag)
						{
							this.OpenFileVersion(this.txtFile4, this.txtCapacity4, this.txtVersion4);
						}
						else
						{
							flag = Operators.ConditionalCompareObjectEqual(left, this.cmdFilePath5.Name, false);
							if (flag)
							{
								this.OpenFileVersion(this.txtFile5, this.txtCapacity5, this.txtVersion5);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x00032F58 File Offset: 0x00031358
		public bool bIsLastestVersion1(string pv_sFileName, string pv_sVersion)
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			bool flag = this.g11 == null;
			if (flag)
			{
				this.g11 = new SqlConnection(globalModule.mv_sConnString);
				this.g11.Open();
			}
			else
			{
				flag = (this.g11.State == ConnectionState.Closed);
				if (flag)
				{
					this.g11.Open();
				}
			}
			bool bIsLastestVersion;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, this.g11);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				flag = (sv_ds.Tables[0].Rows.Count > 0);
				if (flag)
				{
					bIsLastestVersion = true;
				}
				else
				{
					bIsLastestVersion = false;
				}
			}
			catch (Exception ex)
			{
				bIsLastestVersion = false;
			}
			return bIsLastestVersion;
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x00033068 File Offset: 0x00031468
		public bool bIsLastestVersion2(string pv_sFileName, string pv_sVersion)
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			bool flag = this.g22 == null;
			if (flag)
			{
				this.g22 = new SqlConnection(globalModule.mv_sConnString);
				this.g22.Open();
			}
			else
			{
				flag = (this.g22.State == ConnectionState.Closed);
				if (flag)
				{
					this.g22.Open();
				}
			}
			bool bIsLastestVersion2;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, this.g22);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				flag = (sv_ds.Tables[0].Rows.Count > 0);
				if (flag)
				{
					bIsLastestVersion2 = true;
				}
				else
				{
					bIsLastestVersion2 = false;
				}
			}
			catch (Exception ex)
			{
				bIsLastestVersion2 = false;
			}
			return bIsLastestVersion2;
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00033178 File Offset: 0x00031578
		public bool bIsLastestVersion3(string pv_sFileName, string pv_sVersion)
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			bool flag = this.g33 == null;
			if (flag)
			{
				this.g33 = new SqlConnection(globalModule.mv_sConnString);
				this.g33.Open();
			}
			else
			{
				flag = (this.g33.State == ConnectionState.Closed);
				if (flag)
				{
					this.g33.Open();
				}
			}
			bool bIsLastestVersion3;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, this.g33);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				flag = (sv_ds.Tables[0].Rows.Count > 0);
				if (flag)
				{
					bIsLastestVersion3 = true;
				}
				else
				{
					bIsLastestVersion3 = false;
				}
			}
			catch (Exception ex)
			{
				bIsLastestVersion3 = false;
			}
			return bIsLastestVersion3;
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x000332C4 File Offset: 0x000316C4
		public bool bIsLastestVersion4(string pv_sFileName, string pv_sVersion)
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			bool flag = this.g44 == null;
			if (flag)
			{
				this.g44 = new SqlConnection(globalModule.mv_sConnString);
				this.g44.Open();
			}
			else
			{
				flag = (this.g44.State == ConnectionState.Closed);
				if (flag)
				{
					this.g44.Open();
				}
			}
			bool bIsLastestVersion4;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, this.g44);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				flag = (sv_ds.Tables[0].Rows.Count > 0);
				if (flag)
				{
					bIsLastestVersion4 = true;
				}
				else
				{
					bIsLastestVersion4 = false;
				}
			}
			catch (Exception ex)
			{
				bIsLastestVersion4 = false;
			}
			return bIsLastestVersion4;
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x000333D4 File Offset: 0x000317D4
		public bool bIsLastestVersion5(string pv_sFileName, string pv_sVersion)
		{
			DataSet sv_ds = new DataSet();
			string sv_sSql = string.Concat(new string[]
			{
				"SELECT * from Sys_VERSION WHERE  sFileName=N'",
				pv_sFileName,
				"' AND sVersion=N'",
				pv_sVersion,
				"'"
			});
			bool flag = this.g55 == null;
			if (flag)
			{
				this.g55 = new SqlConnection(globalModule.mv_sConnString);
				this.g55.Open();
			}
			else
			{
				flag = (this.g55.State == ConnectionState.Closed);
				if (flag)
				{
					this.g55.Open();
				}
			}
			bool bIsLastestVersion5;
			try
			{
				SqlDataAdapter sv_DA = new SqlDataAdapter(sv_sSql, this.g55);
				sv_DA.Fill(sv_ds, "Sys_VERSION");
				flag = (sv_ds.Tables[0].Rows.Count > 0);
				if (flag)
				{
					bIsLastestVersion5 = true;
				}
				else
				{
					bIsLastestVersion5 = false;
				}
			}
			catch (Exception ex)
			{
				bIsLastestVersion5 = false;
			}
			return bIsLastestVersion5;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000334E4 File Offset: 0x000318E4
		private void OpenFileVersion(TextBox pv_objTxtFilePath, TextBox pv_objTxtCapacity, TextBox pv_objTxtVersion)
		{
			OpenFileDialog sv_oDiag = new OpenFileDialog();
			sv_oDiag.Title = "Chọn file XML chứa cấu hình";
			sv_oDiag.Filter = "All files|*.*|DLL file|*.dll";
			bool flag = sv_oDiag.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				pv_objTxtFilePath.Text = sv_oDiag.FileName;
				this.ToolTip1.SetToolTip(pv_objTxtFilePath, sv_oDiag.FileName);
				pv_objTxtFilePath.Tag = sv_oDiag.FileName;
				FileVersionInfo _FileVersionInfo = FileVersionInfo.GetVersionInfo(pv_objTxtFilePath.Text);
				pv_objTxtVersion.Text = _FileVersionInfo.ProductVersion;
				FileInfo _FileProperty = new FileInfo(pv_objTxtFilePath.Text);
				pv_objTxtCapacity.Text = _FileProperty.Length.ToString() + " Bytes";
				this.cmdSave.Enabled = true;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000335A0 File Offset: 0x000319A0
		private void CheckRarExists()
		{
			try
			{
				bool flag = !File.Exists(Application.StartupPath + "\\WINRAR\\WINRAR.EXE");
				if (flag)
				{
					OpenFileDialog sv_oDlg = new OpenFileDialog();
					sv_oDlg.Title = "Chọn đến thư mục chứa ứng dụng Winrar";
					sv_oDlg.Filter = "Winrar|Winrar.exe";
					flag = (sv_oDlg.ShowDialog() == DialogResult.OK);
					if (flag)
					{
						bool flag2 = !Directory.Exists(Application.StartupPath + "\\WINRAR");
						if (flag2)
						{
							Directory.CreateDirectory(Application.StartupPath + "\\WINRAR");
						}
						File.Copy(sv_oDlg.FileName, Application.StartupPath + "\\WINRAR\\WINRAR.EXE", true);
						MessageBox.Show("Hãy nhấn lại nút Ghi để thực hiện cập nhật phiên bản", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00033680 File Offset: 0x00031A80
		private void UpdateFile1()
		{
			try
			{
				bool flag = Operators.CompareString(this.txtFile1.Text.Trim(), string.Empty, false) == 0 | Strings.InStr(this.txtFile1.Text.Trim(), "\\", CompareMethod.Binary) == 0 | Strings.InStr(this.txtFile1.Text.Trim(), ".", CompareMethod.Binary) == 0;
				if (!flag)
				{
					string sFileName = this.txtFile1.Text.Substring(checked(this.txtFile1.Text.LastIndexOf("\\") + 1));
					flag = this.bIsLastestVersion1(sFileName, this.txtVersion1.Text.Trim());
					if (flag)
					{
						this.txtFile1.Text = "Đã tồn tại phiên bản này trên Server. Đề nghị kiểm tra lại";
					}
					else
					{
						this.CompressFile(this.t1, this.txtFile1, this.chkCompressFile1, this.txtCapacity1, this.txtVersion1, this.chkPatch1);
						this.UpdateVersion1(this.txtFile1, this.chkCompressFile1, this.txtCapacity1, this.txtVersion1, this.chkPatch1);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000337CC File Offset: 0x00031BCC
		private void UpdateFile2()
		{
			try
			{
				bool flag = Operators.CompareString(this.txtFile2.Text.Trim(), string.Empty, false) == 0 | Strings.InStr(this.txtFile2.Text.Trim(), "\\", CompareMethod.Binary) == 0 | Strings.InStr(this.txtFile2.Text.Trim(), ".", CompareMethod.Binary) == 0;
				if (!flag)
				{
					string sFileName2 = this.txtFile2.Text.Substring(checked(this.txtFile2.Text.LastIndexOf("\\") + 1));
					flag = this.bIsLastestVersion2(sFileName2, this.txtVersion2.Text.Trim());
					if (flag)
					{
						this.txtFile2.Text = "Đã tồn tại phiên bản này trên Server. Đề nghị kiểm tra lại";
					}
					else
					{
						this.CompressFile(this.t2, this.txtFile2, this.chkCompressFile2, this.txtCapacity2, this.txtVersion2, this.chkPatch2);
						this.UpdateVersion2(this.txtFile2, this.chkCompressFile2, this.txtCapacity2, this.txtVersion2, this.chkPatch2);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00033918 File Offset: 0x00031D18
		private void UpdateFile3()
		{
			try
			{
				bool flag = Operators.CompareString(this.txtFile3.Text.Trim(), string.Empty, false) == 0 | Strings.InStr(this.txtFile3.Text.Trim(), "\\", CompareMethod.Binary) == 0 | Strings.InStr(this.txtFile3.Text.Trim(), ".", CompareMethod.Binary) == 0;
				if (!flag)
				{
					string sFileName3 = this.txtFile3.Text.Substring(checked(this.txtFile3.Text.LastIndexOf("\\") + 1));
					flag = this.bIsLastestVersion3(sFileName3, this.txtVersion3.Text.Trim());
					if (flag)
					{
						this.txtFile3.Text = "Đã tồn tại phiên bản này trên Server. Đề nghị kiểm tra lại";
					}
					else
					{
						this.CompressFile(this.t3, this.txtFile3, this.chkCompressFile3, this.txtCapacity3, this.txtVersion3, this.chkPatch3);
						this.UpdateVersion3(this.txtFile3, this.chkCompressFile3, this.txtCapacity3, this.txtVersion3, this.chkPatch3);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x00033A64 File Offset: 0x00031E64
		private void UpdateFile4()
		{
			try
			{
				bool flag = Operators.CompareString(this.txtFile4.Text.Trim(), string.Empty, false) == 0 | Strings.InStr(this.txtFile4.Text.Trim(), "\\", CompareMethod.Binary) == 0 | Strings.InStr(this.txtFile4.Text.Trim(), ".", CompareMethod.Binary) == 0;
				if (!flag)
				{
					string sFileName4 = this.txtFile4.Text.Substring(checked(this.txtFile4.Text.LastIndexOf("\\") + 1));
					flag = this.bIsLastestVersion4(sFileName4, this.txtVersion4.Text.Trim());
					if (flag)
					{
						this.txtFile4.Text = "Đã tồn tại phiên bản này trên Server. Đề nghị kiểm tra lại";
					}
					else
					{
						this.CompressFile(this.t4, this.txtFile4, this.chkCompressFile4, this.txtCapacity4, this.txtVersion4, this.chkPatch4);
						this.UpdateVersion4(this.txtFile4, this.chkCompressFile4, this.txtCapacity4, this.txtVersion4, this.chkPatch4);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00033BB0 File Offset: 0x00031FB0
		private void UpdateFile5()
		{
			try
			{
				bool flag = Operators.CompareString(this.txtFile5.Text.Trim(), string.Empty, false) == 0 | Strings.InStr(this.txtFile5.Text.Trim(), "\\", CompareMethod.Binary) == 0 | Strings.InStr(this.txtFile5.Text.Trim(), ".", CompareMethod.Binary) == 0;
				if (!flag)
				{
					string sFileName5 = this.txtFile5.Text.Substring(checked(this.txtFile5.Text.LastIndexOf("\\") + 1));
					flag = this.bIsLastestVersion5(sFileName5, this.txtVersion5.Text.Trim());
					if (flag)
					{
						this.txtFile5.Text = "Đã tồn tại phiên bản này trên Server. Đề nghị kiểm tra lại";
					}
					else
					{
						this.CompressFile(this.t5, this.txtFile5, this.chkCompressFile5, this.txtCapacity5, this.txtVersion5, this.chkPatch5);
						this.UpdateVersion5(this.txtFile5, this.chkCompressFile5, this.txtCapacity5, this.txtVersion5, this.chkPatch5);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00033CFC File Offset: 0x000320FC
		public void CompressFile(Thread t, TextBox pv_TxtFile, CheckBox pv_ChkCompress, TextBox pv_txtCapacity, TextBox pv_txtVer, CheckBox pv_chkPatch)
		{
			try
			{
				bool flag = !this.bCheckData(pv_TxtFile);
				if (flag)
				{
					try
					{
						bool flag2 = t.ThreadState == System.Threading.ThreadState.Running;
						if (flag2)
						{
							t.Abort();
						}
					}
					catch (Exception ex)
					{
					}
				}
				else
				{
					bool flag2 = !File.Exists(pv_TxtFile.Text);
					if (!flag2)
					{
						flag2 = pv_ChkCompress.Checked;
						if (flag2)
						{
							flag = this.CompressFile(pv_TxtFile, pv_TxtFile.Text);
							if (flag)
							{
								pv_TxtFile.Text = "Đang thực hiện lưu File vào CSDL...";
								pv_TxtFile.Refresh();
								this.Refresh();
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00033DC0 File Offset: 0x000321C0
		private void UpdateVersion1(TextBox pv_TxtFile, CheckBox pv_ChkCompress, TextBox pv_txtCapacity, TextBox pv_txtVer, CheckBox pv_chkPatch)
		{
			string[] arrFilename = Strings.Split(Conversions.ToString(pv_TxtFile.Tag), "\\", -1, CompareMethod.Binary);
			bool flag = Conversions.ToBoolean(Operators.OrObject(Operators.CompareString(pv_TxtFile.Text.Trim(), string.Empty, false) == 0, Operators.CompareObjectEqual(pv_TxtFile.Tag, string.Empty, false)));
			checked
			{
				if (!flag)
				{
					object tag = pv_TxtFile.Tag;
					Type type = null;
					string memberName = "Replace";
					object[] array = new object[2];
					object[] array2 = array;
					int num = 0;
					object tag2 = pv_TxtFile.Tag;
					object instance = tag2;
					Type type2 = null;
					string memberName2 = "Substring";
					object[] array3 = new object[1];
					object[] array4 = array3;
					int num2 = 0;
					object obj = Operators.AddObject(NewLateBinding.LateGet(pv_TxtFile.Tag, null, "LastIndexOf", new object[]
					{
						"."
					}, null, null, null), 1);
					array4[num2] = RuntimeHelpers.GetObjectValue(obj);
					array2[num] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, type2, memberName2, array3, null, null, null));
					array[1] = "RAR";
					object[] array5 = array;
					object[] arguments = array5;
					string[] argumentNames = null;
					Type[] typeArguments = null;
					bool[] array6 = new bool[]
					{
						true,
						false
					};
					object value = NewLateBinding.LateGet(tag, type, memberName, arguments, argumentNames, typeArguments, array6);
					if (array6[0])
					{
						NewLateBinding.LateSetComplex(tag2, null, "Substring", new object[]
						{
							RuntimeHelpers.GetObjectValue(obj),
							RuntimeHelpers.GetObjectValue(array5[0])
						}, null, null, true, true);
					}
					string sRarFile = Conversions.ToString(value);
					Array.Reverse(arrFilename);
					int intRar;
					byte[] arrData;
					try
					{
						flag = File.Exists(sRarFile);
						FileStream fs;
						if (flag)
						{
							fs = new FileStream(sRarFile, FileMode.Open);
							intRar = 1;
						}
						else
						{
							fs = new FileStream(Conversions.ToString(pv_TxtFile.Tag), FileMode.Open);
							intRar = 0;
						}
						BinaryReader rd = new BinaryReader(fs);
						arrData = rd.ReadBytes((int)fs.Length);
						fs.Flush();
						fs.Close();
					}
					catch (Exception ex)
					{
						pv_TxtFile.Text = ex.Message;
						return;
					}
					flag = this.SaveFile1(pv_TxtFile, arrFilename[0], arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar"), arrData, pv_txtVer.Text.Trim(), (short)intRar, Conversions.ToShort(Interaction.IIf(pv_chkPatch.Checked, 1, 0)), Conversions.ToDecimal(pv_txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), "");
					if (flag)
					{
						pv_TxtFile.Text = "Đã cập nhật lên Server";
						pv_TxtFile.Refresh();
						flag = File.Exists(sRarFile);
						if (flag)
						{
							File.Delete(sRarFile);
						}
					}
				}
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00034068 File Offset: 0x00032468
		private void UpdateVersion2(TextBox pv_TxtFile, CheckBox pv_ChkCompress, TextBox pv_txtCapacity, TextBox pv_txtVer, CheckBox pv_chkPatch)
		{
			string[] arrFilename = Strings.Split(Conversions.ToString(pv_TxtFile.Tag), "\\", -1, CompareMethod.Binary);
			bool flag = Conversions.ToBoolean(Operators.OrObject(Operators.CompareString(pv_TxtFile.Text.Trim(), string.Empty, false) == 0, Operators.CompareObjectEqual(pv_TxtFile.Tag, string.Empty, false)));
			checked
			{
				if (!flag)
				{
					object tag = pv_TxtFile.Tag;
					Type type = null;
					string memberName = "Replace";
					object[] array = new object[2];
					object[] array2 = array;
					int num = 0;
					object tag2 = pv_TxtFile.Tag;
					object instance = tag2;
					Type type2 = null;
					string memberName2 = "Substring";
					object[] array3 = new object[1];
					object[] array4 = array3;
					int num2 = 0;
					object obj = Operators.AddObject(NewLateBinding.LateGet(pv_TxtFile.Tag, null, "LastIndexOf", new object[]
					{
						"."
					}, null, null, null), 1);
					array4[num2] = RuntimeHelpers.GetObjectValue(obj);
					array2[num] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, type2, memberName2, array3, null, null, null));
					array[1] = "RAR";
					object[] array5 = array;
					object[] arguments = array5;
					string[] argumentNames = null;
					Type[] typeArguments = null;
					bool[] array6 = new bool[]
					{
						true,
						false
					};
					object value = NewLateBinding.LateGet(tag, type, memberName, arguments, argumentNames, typeArguments, array6);
					if (array6[0])
					{
						NewLateBinding.LateSetComplex(tag2, null, "Substring", new object[]
						{
							RuntimeHelpers.GetObjectValue(obj),
							RuntimeHelpers.GetObjectValue(array5[0])
						}, null, null, true, true);
					}
					string sRarFile = Conversions.ToString(value);
					Array.Reverse(arrFilename);
					int intRar;
					byte[] arrData;
					try
					{
						flag = File.Exists(sRarFile);
						FileStream fs;
						if (flag)
						{
							fs = new FileStream(sRarFile, FileMode.Open);
							intRar = 1;
						}
						else
						{
							fs = new FileStream(Conversions.ToString(pv_TxtFile.Tag), FileMode.Open);
							intRar = 0;
						}
						BinaryReader rd = new BinaryReader(fs);
						arrData = rd.ReadBytes((int)fs.Length);
						fs.Flush();
						fs.Close();
					}
					catch (Exception ex)
					{
						pv_TxtFile.Text = ex.Message;
						return;
					}
					flag = this.SaveFile2(pv_TxtFile, arrFilename[0], arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar"), arrData, pv_txtVer.Text.Trim(), (short)intRar, Conversions.ToShort(Interaction.IIf(pv_chkPatch.Checked, 1, 0)), Conversions.ToDecimal(pv_txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), "");
					if (flag)
					{
						pv_TxtFile.Text = "Đã cập nhật lên Server";
						pv_TxtFile.Refresh();
						flag = File.Exists(sRarFile);
						if (flag)
						{
							File.Delete(sRarFile);
						}
					}
				}
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00034310 File Offset: 0x00032710
		private void UpdateVersion3(TextBox pv_TxtFile, CheckBox pv_ChkCompress, TextBox pv_txtCapacity, TextBox pv_txtVer, CheckBox pv_chkPatch)
		{
			string[] arrFilename = Strings.Split(Conversions.ToString(pv_TxtFile.Tag), "\\", -1, CompareMethod.Binary);
			bool flag = Conversions.ToBoolean(Operators.OrObject(Operators.CompareString(pv_TxtFile.Text.Trim(), string.Empty, false) == 0, Operators.CompareObjectEqual(pv_TxtFile.Tag, string.Empty, false)));
			checked
			{
				if (!flag)
				{
					object tag = pv_TxtFile.Tag;
					Type type = null;
					string memberName = "Replace";
					object[] array = new object[2];
					object[] array2 = array;
					int num = 0;
					object tag2 = pv_TxtFile.Tag;
					object instance = tag2;
					Type type2 = null;
					string memberName2 = "Substring";
					object[] array3 = new object[1];
					object[] array4 = array3;
					int num2 = 0;
					object obj = Operators.AddObject(NewLateBinding.LateGet(pv_TxtFile.Tag, null, "LastIndexOf", new object[]
					{
						"."
					}, null, null, null), 1);
					array4[num2] = RuntimeHelpers.GetObjectValue(obj);
					array2[num] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, type2, memberName2, array3, null, null, null));
					array[1] = "RAR";
					object[] array5 = array;
					object[] arguments = array5;
					string[] argumentNames = null;
					Type[] typeArguments = null;
					bool[] array6 = new bool[]
					{
						true,
						false
					};
					object value = NewLateBinding.LateGet(tag, type, memberName, arguments, argumentNames, typeArguments, array6);
					if (array6[0])
					{
						NewLateBinding.LateSetComplex(tag2, null, "Substring", new object[]
						{
							RuntimeHelpers.GetObjectValue(obj),
							RuntimeHelpers.GetObjectValue(array5[0])
						}, null, null, true, true);
					}
					string sRarFile = Conversions.ToString(value);
					Array.Reverse(arrFilename);
					int intRar;
					byte[] arrData;
					try
					{
						flag = File.Exists(sRarFile);
						FileStream fs;
						if (flag)
						{
							fs = new FileStream(sRarFile, FileMode.Open);
							intRar = 1;
						}
						else
						{
							fs = new FileStream(Conversions.ToString(pv_TxtFile.Tag), FileMode.Open);
							intRar = 0;
						}
						BinaryReader rd = new BinaryReader(fs);
						arrData = rd.ReadBytes((int)fs.Length);
						fs.Flush();
						fs.Close();
					}
					catch (Exception ex)
					{
						pv_TxtFile.Text = ex.Message;
						return;
					}
					flag = this.SaveFile3(pv_TxtFile, arrFilename[0], arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar"), arrData, pv_txtVer.Text.Trim(), (short)intRar, Conversions.ToShort(Interaction.IIf(pv_chkPatch.Checked, 1, 0)), Conversions.ToDecimal(pv_txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), "");
					if (flag)
					{
						pv_TxtFile.Text = "Đã cập nhật lên Server";
						pv_TxtFile.Refresh();
						flag = File.Exists(sRarFile);
						if (flag)
						{
							File.Delete(sRarFile);
						}
					}
				}
			}
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x000345B8 File Offset: 0x000329B8
		private void UpdateVersion4(TextBox pv_TxtFile, CheckBox pv_ChkCompress, TextBox pv_txtCapacity, TextBox pv_txtVer, CheckBox pv_chkPatch)
		{
			string[] arrFilename = Strings.Split(Conversions.ToString(pv_TxtFile.Tag), "\\", -1, CompareMethod.Binary);
			bool flag = Conversions.ToBoolean(Operators.OrObject(Operators.CompareString(pv_TxtFile.Text.Trim(), string.Empty, false) == 0, Operators.CompareObjectEqual(pv_TxtFile.Tag, string.Empty, false)));
			checked
			{
				if (!flag)
				{
					object tag = pv_TxtFile.Tag;
					Type type = null;
					string memberName = "Replace";
					object[] array = new object[2];
					object[] array2 = array;
					int num = 0;
					object tag2 = pv_TxtFile.Tag;
					object instance = tag2;
					Type type2 = null;
					string memberName2 = "Substring";
					object[] array3 = new object[1];
					object[] array4 = array3;
					int num2 = 0;
					object obj = Operators.AddObject(NewLateBinding.LateGet(pv_TxtFile.Tag, null, "LastIndexOf", new object[]
					{
						"."
					}, null, null, null), 1);
					array4[num2] = RuntimeHelpers.GetObjectValue(obj);
					array2[num] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, type2, memberName2, array3, null, null, null));
					array[1] = "RAR";
					object[] array5 = array;
					object[] arguments = array5;
					string[] argumentNames = null;
					Type[] typeArguments = null;
					bool[] array6 = new bool[]
					{
						true,
						false
					};
					object value = NewLateBinding.LateGet(tag, type, memberName, arguments, argumentNames, typeArguments, array6);
					if (array6[0])
					{
						NewLateBinding.LateSetComplex(tag2, null, "Substring", new object[]
						{
							RuntimeHelpers.GetObjectValue(obj),
							RuntimeHelpers.GetObjectValue(array5[0])
						}, null, null, true, true);
					}
					string sRarFile = Conversions.ToString(value);
					Array.Reverse(arrFilename);
					int intRar;
					byte[] arrData;
					try
					{
						flag = File.Exists(sRarFile);
						FileStream fs;
						if (flag)
						{
							fs = new FileStream(sRarFile, FileMode.Open);
							intRar = 1;
						}
						else
						{
							fs = new FileStream(Conversions.ToString(pv_TxtFile.Tag), FileMode.Open);
							intRar = 0;
						}
						BinaryReader rd = new BinaryReader(fs);
						arrData = rd.ReadBytes((int)fs.Length);
						fs.Flush();
						fs.Close();
					}
					catch (Exception ex)
					{
						pv_TxtFile.Text = ex.Message;
						return;
					}
					flag = this.SaveFile4(pv_TxtFile, arrFilename[0], arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar"), arrData, pv_txtVer.Text.Trim(), (short)intRar, Conversions.ToShort(Interaction.IIf(pv_chkPatch.Checked, 1, 0)), Conversions.ToDecimal(pv_txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), "");
					if (flag)
					{
						pv_TxtFile.Text = "Đã cập nhật lên Server";
						pv_TxtFile.Refresh();
						flag = File.Exists(sRarFile);
						if (flag)
						{
							File.Delete(sRarFile);
						}
					}
				}
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00034860 File Offset: 0x00032C60
		private void UpdateVersion5(TextBox pv_TxtFile, CheckBox pv_ChkCompress, TextBox pv_txtCapacity, TextBox pv_txtVer, CheckBox pv_chkPatch)
		{
			string[] arrFilename = Strings.Split(Conversions.ToString(pv_TxtFile.Tag), "\\", -1, CompareMethod.Binary);
			bool flag = Conversions.ToBoolean(Operators.OrObject(Operators.CompareString(pv_TxtFile.Text.Trim(), string.Empty, false) == 0, Operators.CompareObjectEqual(pv_TxtFile.Tag, string.Empty, false)));
			checked
			{
				if (!flag)
				{
					object tag = pv_TxtFile.Tag;
					Type type = null;
					string memberName = "Replace";
					object[] array = new object[2];
					object[] array2 = array;
					int num = 0;
					object tag2 = pv_TxtFile.Tag;
					object instance = tag2;
					Type type2 = null;
					string memberName2 = "Substring";
					object[] array3 = new object[1];
					object[] array4 = array3;
					int num2 = 0;
					object obj = Operators.AddObject(NewLateBinding.LateGet(pv_TxtFile.Tag, null, "LastIndexOf", new object[]
					{
						"."
					}, null, null, null), 1);
					array4[num2] = RuntimeHelpers.GetObjectValue(obj);
					array2[num] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance, type2, memberName2, array3, null, null, null));
					array[1] = "RAR";
					object[] array5 = array;
					object[] arguments = array5;
					string[] argumentNames = null;
					Type[] typeArguments = null;
					bool[] array6 = new bool[]
					{
						true,
						false
					};
					object value = NewLateBinding.LateGet(tag, type, memberName, arguments, argumentNames, typeArguments, array6);
					if (array6[0])
					{
						NewLateBinding.LateSetComplex(tag2, null, "Substring", new object[]
						{
							RuntimeHelpers.GetObjectValue(obj),
							RuntimeHelpers.GetObjectValue(array5[0])
						}, null, null, true, true);
					}
					string sRarFile = Conversions.ToString(value);
					Array.Reverse(arrFilename);
					int intRar;
					byte[] arrData;
					try
					{
						flag = File.Exists(sRarFile);
						FileStream fs;
						if (flag)
						{
							fs = new FileStream(sRarFile, FileMode.Open);
							intRar = 1;
						}
						else
						{
							fs = new FileStream(Conversions.ToString(pv_TxtFile.Tag), FileMode.Open);
							intRar = 0;
						}
						BinaryReader rd = new BinaryReader(fs);
						arrData = rd.ReadBytes((int)fs.Length);
						fs.Flush();
						fs.Close();
					}
					catch (Exception ex)
					{
						pv_TxtFile.Text = ex.Message;
						return;
					}
					flag = this.SaveFile5(pv_TxtFile, arrFilename[0], arrFilename[0].Replace(arrFilename[0].Substring(arrFilename[0].LastIndexOf(".") + 1), "rar"), arrData, pv_txtVer.Text.Trim(), (short)intRar, Conversions.ToShort(Interaction.IIf(pv_chkPatch.Checked, 1, 0)), Conversions.ToDecimal(pv_txtCapacity.Text.Trim().ToUpper().Replace("BYTES", "")), "");
					if (flag)
					{
						pv_TxtFile.Text = "Đã cập nhật lên Server";
						pv_TxtFile.Refresh();
						flag = File.Exists(sRarFile);
						if (flag)
						{
							File.Delete(sRarFile);
						}
					}
				}
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00034B08 File Offset: 0x00032F08
		private bool bCheckData(TextBox pv_objTxt)
		{
			bool bCheckData;
			try
			{
				bool flag = pv_objTxt.Text.Trim().Equals(string.Empty);
				if (flag)
				{
					bCheckData = false;
				}
				else
				{
					bCheckData = true;
				}
			}
			catch (Exception ex)
			{
			}
			return bCheckData;
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00034B5C File Offset: 0x00032F5C
		private bool CompressFile(TextBox pv_objTxt, string pv_sFilePath)
		{
			bool CompressFile;
			try
			{
				string pStartupPath = Application.StartupPath;
				ProcessStartInfo info = new ProcessStartInfo();
				string pv_sRarFile = pv_sFilePath.Replace(pv_sFilePath.Substring(checked(pv_sFilePath.LastIndexOf(".") + 1)), "RAR");
				info.FileName = pStartupPath + "\\WinRAR\\WinRAR.exe";
				info.Arguments = string.Concat(new string[]
				{
					"a -pSYSMAN -ep -o+ \"",
					pv_sRarFile,
					"\" \"",
					pv_sFilePath,
					"\""
				});
				info.WindowStyle = ProcessWindowStyle.Hidden;
				pv_objTxt.Text = "Đang thực hiện Nén File...";
				pv_objTxt.Refresh();
				this.Refresh();
				Process pro = Process.Start(info);
				pro.WaitForExit();
				CompressFile = true;
			}
			catch (Exception ex)
			{
				CompressFile = false;
			}
			return CompressFile;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00034C4C File Offset: 0x0003304C
		private bool SaveFile1(TextBox pv_objTxt, string pv_sFileName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc)
		{
			bool SaveFile;
			try
			{
				string strSQL = "INSERT INTO Sys_VERSION(sFileName,sRarFileName,objData,sVersion,intRar,intPatch,dblCapacity,sDesc) VALUES(@_sFileName,@_sRarFileName,@_objData,@_sVersion,@_intRar,@_intPatch,@_dblCapacity,@_sDesc)";
				bool flag = this.g1 == null;
				if (flag)
				{
					this.g1 = new SqlConnection(globalModule.mv_sConnString);
					this.g1.Open();
				}
				else
				{
					flag = (this.g1.State == ConnectionState.Closed);
					if (flag)
					{
						this.g1.Open();
					}
				}
				SqlCommand cmd = new SqlCommand(strSQL, this.g1);
				SqlCommand sqlCommand = cmd;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
				sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
				sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
				sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
				sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
				sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
				sqlCommand.ExecuteNonQuery();
				flag = (this.g1.State == ConnectionState.Open);
				if (flag)
				{
					this.g1.Close();
				}
				flag = (this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running);
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile = true;
			}
			catch (Exception ex)
			{
				pv_objTxt.Text = ex.Message;
				bool flag = this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running;
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile = false;
			}
			return SaveFile;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00034F08 File Offset: 0x00033308
		private bool SaveFile2(TextBox pv_objTxt, string pv_sFileName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc)
		{
			bool SaveFile2;
			try
			{
				string strSQL = "INSERT INTO Sys_VERSION(sFileName,sRarFileName,objData,sVersion,intRar,intPatch,dblCapacity,sDesc) VALUES(@_sFileName,@_sRarFileName,@_objData,@_sVersion,@_intRar,@_intPatch,@_dblCapacity,@_sDesc)";
				bool flag = this.g2 == null;
				if (flag)
				{
					this.g2 = new SqlConnection(globalModule.mv_sConnString);
					this.g2.Open();
				}
				else
				{
					flag = (this.g2.State == ConnectionState.Closed);
					if (flag)
					{
						this.g2.Open();
					}
				}
				SqlCommand cmd = new SqlCommand(strSQL, this.g2);
				SqlCommand sqlCommand = cmd;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
				sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
				sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
				sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
				sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
				sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
				sqlCommand.ExecuteNonQuery();
				flag = (this.g2.State == ConnectionState.Open);
				if (flag)
				{
					this.g2.Close();
				}
				flag = (this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running);
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile2 = true;
			}
			catch (Exception ex)
			{
				pv_objTxt.Text = ex.Message;
				bool flag = this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running;
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile2 = false;
			}
			return SaveFile2;
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000351C4 File Offset: 0x000335C4
		private bool SaveFile3(TextBox pv_objTxt, string pv_sFileName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc)
		{
			bool SaveFile3;
			try
			{
				string strSQL = "INSERT INTO Sys_VERSION(sFileName,sRarFileName,objData,sVersion,intRar,intPatch,dblCapacity,sDesc) VALUES(@_sFileName,@_sRarFileName,@_objData,@_sVersion,@_intRar,@_intPatch,@_dblCapacity,@_sDesc)";
				bool flag = this.g3 == null;
				if (flag)
				{
					this.g3 = new SqlConnection(globalModule.mv_sConnString);
					this.g3.Open();
				}
				else
				{
					flag = (this.g3.State == ConnectionState.Closed);
					if (flag)
					{
						this.g3.Open();
					}
				}
				SqlCommand cmd = new SqlCommand(strSQL, this.g3);
				SqlCommand sqlCommand = cmd;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
				sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
				sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
				sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
				sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
				sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
				sqlCommand.ExecuteNonQuery();
				flag = (this.g3.State == ConnectionState.Open);
				if (flag)
				{
					this.g3.Close();
				}
				flag = (this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running);
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile3 = true;
			}
			catch (Exception ex)
			{
				pv_objTxt.Text = ex.Message;
				bool flag = this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running;
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile3 = false;
			}
			return SaveFile3;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00035480 File Offset: 0x00033880
		private bool SaveFile4(TextBox pv_objTxt, string pv_sFileName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc)
		{
			bool SaveFile4;
			try
			{
				string strSQL = "INSERT INTO Sys_VERSION(sFileName,sRarFileName,objData,sVersion,intRar,intPatch,dblCapacity,sDesc) VALUES(@_sFileName,@_sRarFileName,@_objData,@_sVersion,@_intRar,@_intPatch,@_dblCapacity,@_sDesc)";
				bool flag = this.g4 == null;
				if (flag)
				{
					this.g4 = new SqlConnection(globalModule.mv_sConnString);
					this.g4.Open();
				}
				else
				{
					flag = (this.g5.State == ConnectionState.Closed);
					if (flag)
					{
						this.g4.Open();
					}
				}
				SqlCommand cmd = new SqlCommand(strSQL, this.g4);
				SqlCommand sqlCommand = cmd;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
				sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
				sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
				sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
				sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
				sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
				sqlCommand.ExecuteNonQuery();
				flag = (this.g4.State == ConnectionState.Open);
				if (flag)
				{
					this.g4.Close();
				}
				flag = (this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running);
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile4 = true;
			}
			catch (Exception ex)
			{
				pv_objTxt.Text = ex.Message;
				bool flag = this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running;
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile4 = false;
			}
			return SaveFile4;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0003573C File Offset: 0x00033B3C
		private bool SaveFile5(TextBox pv_objTxt, string pv_sFileName, string pv_sRarFileName, byte[] pv_arrData, string pv_sVersion, short pv_intRar, short pv_intPatch, decimal pv_decCapacity, string pv_sDesc)
		{
			bool SaveFile5;
			try
			{
				string strSQL = "INSERT INTO Sys_VERSION(sFileName,sRarFileName,objData,sVersion,intRar,intPatch,dblCapacity,sDesc) VALUES(@_sFileName,@_sRarFileName,@_objData,@_sVersion,@_intRar,@_intPatch,@_dblCapacity,@_sDesc)";
				bool flag = this.g5 == null;
				if (flag)
				{
					this.g5 = new SqlConnection(globalModule.mv_sConnString);
					this.g5.Open();
				}
				else
				{
					flag = (this.g5.State == ConnectionState.Closed);
					if (flag)
					{
						this.g5.Open();
					}
				}
				SqlCommand cmd = new SqlCommand(strSQL, this.g5);
				SqlCommand sqlCommand = cmd;
				sqlCommand.Parameters.Add(new SqlParameter("@_sFileName", SqlDbType.NVarChar)).Value = pv_sFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_sRarFileName", SqlDbType.NVarChar)).Value = pv_sRarFileName;
				sqlCommand.Parameters.Add(new SqlParameter("@_objData", SqlDbType.Image)).Value = pv_arrData;
				sqlCommand.Parameters.Add(new SqlParameter("@_sVersion", SqlDbType.NVarChar)).Value = pv_sVersion;
				sqlCommand.Parameters.Add(new SqlParameter("@_intRar", SqlDbType.SmallInt)).Value = pv_intRar;
				sqlCommand.Parameters.Add(new SqlParameter("@_intPatch", SqlDbType.SmallInt)).Value = pv_intPatch;
				sqlCommand.Parameters.Add(new SqlParameter("@_dblCapacity", SqlDbType.Float)).Value = pv_decCapacity;
				sqlCommand.Parameters.Add(new SqlParameter("@_sDesc", SqlDbType.NVarChar)).Value = pv_sDesc;
				sqlCommand.ExecuteNonQuery();
				flag = (this.g5.State == ConnectionState.Open);
				if (flag)
				{
					this.g5.Close();
				}
				flag = (this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running);
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile5 = true;
			}
			catch (Exception ex)
			{
				pv_objTxt.Text = ex.Message;
				bool flag = this.t1.ThreadState == System.Threading.ThreadState.Running | this.t2.ThreadState == System.Threading.ThreadState.Running | this.t3.ThreadState == System.Threading.ThreadState.Running | this.t4.ThreadState == System.Threading.ThreadState.Running | this.t5.ThreadState == System.Threading.ThreadState.Running;
				if (!flag)
				{
					this.Cursor = Cursors.Default;
				}
				SaveFile5 = false;
			}
			return SaveFile5;
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000359F8 File Offset: 0x00033DF8
		private void cmdSave_Click(object sender, EventArgs e)
		{
			try
			{
				this.CheckRarExists();
				bool flag = !File.Exists(Application.StartupPath + "\\WINRAR\\WINRAR.EXE");
				if (!flag)
				{
					this.t1 = new Thread(new ThreadStart(this.UpdateFile1));
					this.t1.Start();
					this.t2 = new Thread(new ThreadStart(this.UpdateFile2));
					this.t2.Start();
					this.t3 = new Thread(new ThreadStart(this.UpdateFile3));
					this.t3.Start();
					this.t4 = new Thread(new ThreadStart(this.UpdateFile4));
					this.t4.Start();
					this.t5 = new Thread(new ThreadStart(this.UpdateFile5));
					this.t5.Start();
					this.cmdSave.Enabled = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00035B1C File Offset: 0x00033F1C
		private void PictureBox1_Click(object sender, EventArgs e)
		{
			try
			{
				object left = NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null);
				bool flag = Operators.ConditionalCompareObjectEqual(left, this.PictureBox1.Name, false);
				if (flag)
				{
					this.PictureBox1.Visible = false;
					this.PictureBox2.Visible = true;
					this.PictureBox2.BringToFront();
				}
				else
				{
					flag = Operators.ConditionalCompareObjectEqual(left, this.PictureBox2.Name, false);
					if (flag)
					{
						this.PictureBox2.Visible = false;
						this.PictureBox3.Visible = true;
						this.PictureBox3.BringToFront();
					}
					else
					{
						flag = Operators.ConditionalCompareObjectEqual(left, this.PictureBox3.Name, false);
						if (flag)
						{
							this.PictureBox3.Visible = false;
							this.PictureBox4.Visible = true;
							this.PictureBox4.BringToFront();
						}
						else
						{
							flag = Operators.ConditionalCompareObjectEqual(left, this.PictureBox4.Name, false);
							if (flag)
							{
								this.PictureBox4.Visible = false;
								this.PictureBox5.Visible = true;
								this.PictureBox5.BringToFront();
							}
							else
							{
								flag = Operators.ConditionalCompareObjectEqual(left, this.PictureBox5.Name, false);
								if (flag)
								{
									this.PictureBox5.Visible = false;
									this.PictureBox6.Visible = true;
									this.PictureBox6.BringToFront();
								}
								else
								{
									flag = Operators.ConditionalCompareObjectEqual(left, this.PictureBox6.Name, false);
									if (flag)
									{
										this.PictureBox6.Visible = false;
										this.PictureBox1.Visible = true;
										this.PictureBox1.BringToFront();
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

		// Token: 0x04000213 RID: 531
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000214 RID: 532
		private Thread t1;

		// Token: 0x04000215 RID: 533
		private Thread t2;

		// Token: 0x04000216 RID: 534
		private Thread t3;

		// Token: 0x04000217 RID: 535
		private Thread t4;

		// Token: 0x04000218 RID: 536
		private Thread t5;

		// Token: 0x04000219 RID: 537
		private SqlTransaction t;

		// Token: 0x0400021A RID: 538
		private int i;

		// Token: 0x0400021B RID: 539
		private SqlConnection g1;

		// Token: 0x0400021C RID: 540
		private SqlConnection g2;

		// Token: 0x0400021D RID: 541
		private SqlConnection g3;

		// Token: 0x0400021E RID: 542
		private SqlConnection g4;

		// Token: 0x0400021F RID: 543
		private SqlConnection g5;

		// Token: 0x04000220 RID: 544
		private SqlConnection g11;

		// Token: 0x04000221 RID: 545
		private SqlConnection g22;

		// Token: 0x04000222 RID: 546
		private SqlConnection g33;

		// Token: 0x04000223 RID: 547
		private SqlConnection g44;

		// Token: 0x04000224 RID: 548
		private SqlConnection g55;

		// Token: 0x04000226 RID: 550
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000227 RID: 551
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000228 RID: 552
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000229 RID: 553
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x0400022A RID: 554
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x0400022B RID: 555
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x0400022C RID: 556
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x0400022D RID: 557
		[AccessedThroughProperty("Label5")]
		private Label _Label5;

		// Token: 0x0400022E RID: 558
		[AccessedThroughProperty("txtFile5")]
		private TextBox _txtFile5;

		// Token: 0x0400022F RID: 559
		[AccessedThroughProperty("txtFile4")]
		private TextBox _txtFile4;

		// Token: 0x04000230 RID: 560
		[AccessedThroughProperty("txtFile3")]
		private TextBox _txtFile3;

		// Token: 0x04000231 RID: 561
		[AccessedThroughProperty("txtFile2")]
		private TextBox _txtFile2;

		// Token: 0x04000232 RID: 562
		[AccessedThroughProperty("txtFile1")]
		private TextBox _txtFile1;

		// Token: 0x04000233 RID: 563
		[AccessedThroughProperty("chkPatch1")]
		private CheckBox _chkPatch1;

		// Token: 0x04000234 RID: 564
		[AccessedThroughProperty("cmdFilePath5")]
		private Button _cmdFilePath5;

		// Token: 0x04000235 RID: 565
		[AccessedThroughProperty("cmdFilePath4")]
		private Button _cmdFilePath4;

		// Token: 0x04000236 RID: 566
		[AccessedThroughProperty("cmdFilePath3")]
		private Button _cmdFilePath3;

		// Token: 0x04000237 RID: 567
		[AccessedThroughProperty("cmdFilePath2")]
		private Button _cmdFilePath2;

		// Token: 0x04000238 RID: 568
		[AccessedThroughProperty("cmdFilePath1")]
		private Button _cmdFilePath1;

		// Token: 0x04000239 RID: 569
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x0400023A RID: 570
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x0400023B RID: 571
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x0400023C RID: 572
		[AccessedThroughProperty("Label8")]
		private Label _Label8;

		// Token: 0x0400023D RID: 573
		[AccessedThroughProperty("Label9")]
		private Label _Label9;

		// Token: 0x0400023E RID: 574
		[AccessedThroughProperty("Label10")]
		private Label _Label10;

		// Token: 0x0400023F RID: 575
		[AccessedThroughProperty("Label11")]
		private Label _Label11;

		// Token: 0x04000240 RID: 576
		[AccessedThroughProperty("Label12")]
		private Label _Label12;

		// Token: 0x04000241 RID: 577
		[AccessedThroughProperty("Label13")]
		private Label _Label13;

		// Token: 0x04000242 RID: 578
		[AccessedThroughProperty("Label14")]
		private Label _Label14;

		// Token: 0x04000243 RID: 579
		[AccessedThroughProperty("Label15")]
		private Label _Label15;

		// Token: 0x04000244 RID: 580
		[AccessedThroughProperty("txtVersion5")]
		private TextBox _txtVersion5;

		// Token: 0x04000245 RID: 581
		[AccessedThroughProperty("txtCapacity5")]
		private TextBox _txtCapacity5;

		// Token: 0x04000246 RID: 582
		[AccessedThroughProperty("chkPatch5")]
		private CheckBox _chkPatch5;

		// Token: 0x04000247 RID: 583
		[AccessedThroughProperty("chkCompressFile5")]
		private CheckBox _chkCompressFile5;

		// Token: 0x04000248 RID: 584
		[AccessedThroughProperty("txtVersion4")]
		private TextBox _txtVersion4;

		// Token: 0x04000249 RID: 585
		[AccessedThroughProperty("txtCapacity4")]
		private TextBox _txtCapacity4;

		// Token: 0x0400024A RID: 586
		[AccessedThroughProperty("chkPatch4")]
		private CheckBox _chkPatch4;

		// Token: 0x0400024B RID: 587
		[AccessedThroughProperty("chkCompressFile4")]
		private CheckBox _chkCompressFile4;

		// Token: 0x0400024C RID: 588
		[AccessedThroughProperty("txtVersion3")]
		private TextBox _txtVersion3;

		// Token: 0x0400024D RID: 589
		[AccessedThroughProperty("txtCapacity3")]
		private TextBox _txtCapacity3;

		// Token: 0x0400024E RID: 590
		[AccessedThroughProperty("chkPatch3")]
		private CheckBox _chkPatch3;

		// Token: 0x0400024F RID: 591
		[AccessedThroughProperty("chkCompressFile3")]
		private CheckBox _chkCompressFile3;

		// Token: 0x04000250 RID: 592
		[AccessedThroughProperty("txtVersion2")]
		private TextBox _txtVersion2;

		// Token: 0x04000251 RID: 593
		[AccessedThroughProperty("txtCapacity2")]
		private TextBox _txtCapacity2;

		// Token: 0x04000252 RID: 594
		[AccessedThroughProperty("chkPatch2")]
		private CheckBox _chkPatch2;

		// Token: 0x04000253 RID: 595
		[AccessedThroughProperty("chkCompressFile2")]
		private CheckBox _chkCompressFile2;

		// Token: 0x04000254 RID: 596
		[AccessedThroughProperty("txtVersion1")]
		private TextBox _txtVersion1;

		// Token: 0x04000255 RID: 597
		[AccessedThroughProperty("txtCapacity1")]
		private TextBox _txtCapacity1;

		// Token: 0x04000256 RID: 598
		[AccessedThroughProperty("chkCompressFile1")]
		private CheckBox _chkCompressFile1;

		// Token: 0x04000257 RID: 599
		[AccessedThroughProperty("PictureBox1")]
		private PictureBox _PictureBox1;

		// Token: 0x04000258 RID: 600
		[AccessedThroughProperty("Label16")]
		private Label _Label16;

		// Token: 0x04000259 RID: 601
		[AccessedThroughProperty("PictureBox2")]
		private PictureBox _PictureBox2;

		// Token: 0x0400025A RID: 602
		[AccessedThroughProperty("PictureBox3")]
		private PictureBox _PictureBox3;

		// Token: 0x0400025B RID: 603
		[AccessedThroughProperty("PictureBox4")]
		private PictureBox _PictureBox4;

		// Token: 0x0400025C RID: 604
		[AccessedThroughProperty("PictureBox5")]
		private PictureBox _PictureBox5;

		// Token: 0x0400025D RID: 605
		[AccessedThroughProperty("PictureBox6")]
		private PictureBox _PictureBox6;
	}
}
