using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VietBa.HISLink.CommonLibrary;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000026 RID: 38
	public partial class frmManSysApp : Form
	{
		// Token: 0x060005BB RID: 1467 RVA: 0x000397D4 File Offset: 0x00037BD4
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmManSysApp.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmManSysApp.__ENCList.Count == frmManSysApp.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmManSysApp.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmManSysApp.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmManSysApp.__ENCList[num] = frmManSysApp.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmManSysApp.__ENCList.RemoveRange(num, frmManSysApp.__ENCList.Count - num);
						frmManSysApp.__ENCList.Capacity = frmManSysApp.__ENCList.Count;
					}
					frmManSysApp.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x000398E4 File Offset: 0x00037CE4
		// (set) Token: 0x060005BD RID: 1469 RVA: 0x000398FC File Offset: 0x00037CFC
		internal virtual Panel pnlGroupUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnlGroupUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnlGroupUser = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x00039908 File Offset: 0x00037D08
		// (set) Token: 0x060005BF RID: 1471 RVA: 0x00039920 File Offset: 0x00037D20
		internal virtual Splitter Splitter3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Splitter3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Splitter3 = value;
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0003992C File Offset: 0x00037D2C
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x00039944 File Offset: 0x00037D44
		internal virtual Panel Panel5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel5 = value;
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x00039950 File Offset: 0x00037D50
		// (set) Token: 0x060005C3 RID: 1475 RVA: 0x00039968 File Offset: 0x00037D68
		internal virtual TabControl TabControl2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabControl2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TabControl2_SelectedIndexChanged);
				bool flag = this._TabControl2 != null;
				if (flag)
				{
					this._TabControl2.SelectedIndexChanged -= value2;
				}
				this._TabControl2 = value;
				flag = (this._TabControl2 != null);
				if (flag)
				{
					this._TabControl2.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000399C8 File Offset: 0x00037DC8
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x000399E0 File Offset: 0x00037DE0
		internal virtual TabPage TabPage3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage3 = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x000399EC File Offset: 0x00037DEC
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x00039A04 File Offset: 0x00037E04
		internal virtual TreeView tvwRolesForGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwRolesForGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.tvwRolesForGroup_DoubleClick);
				bool flag = this._tvwRolesForGroup != null;
				if (flag)
				{
					this._tvwRolesForGroup.DoubleClick -= value2;
				}
				this._tvwRolesForGroup = value;
				flag = (this._tvwRolesForGroup != null);
				if (flag)
				{
					this._tvwRolesForGroup.DoubleClick += value2;
				}
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00039A64 File Offset: 0x00037E64
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x00039A7C File Offset: 0x00037E7C
		internal virtual TabPage TabPage4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage4 = value;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00039A88 File Offset: 0x00037E88
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x00039AA0 File Offset: 0x00037EA0
		internal virtual Panel Panel6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel6 = value;
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x00039AAC File Offset: 0x00037EAC
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x00039AC4 File Offset: 0x00037EC4
		internal virtual Panel Panel7
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel7;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel7 = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x00039AD0 File Offset: 0x00037ED0
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x00039AE8 File Offset: 0x00037EE8
		internal virtual CheckBox chkIsAdmin
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkIsAdmin;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkIsAdmin_CheckedChanged);
				bool flag = this._chkIsAdmin != null;
				if (flag)
				{
					this._chkIsAdmin.CheckedChanged -= value2;
				}
				this._chkIsAdmin = value;
				flag = (this._chkIsAdmin != null);
				if (flag)
				{
					this._chkIsAdmin.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00039B48 File Offset: 0x00037F48
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00039B60 File Offset: 0x00037F60
		internal virtual Button cmdRemoveRightOfGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdRemoveRightOfGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdRemoveRightOfGroup_Click);
				bool flag = this._cmdRemoveRightOfGroup != null;
				if (flag)
				{
					this._cmdRemoveRightOfGroup.Click -= value2;
				}
				this._cmdRemoveRightOfGroup = value;
				flag = (this._cmdRemoveRightOfGroup != null);
				if (flag)
				{
					this._cmdRemoveRightOfGroup.Click += value2;
				}
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00039BC0 File Offset: 0x00037FC0
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x00039BD8 File Offset: 0x00037FD8
		internal virtual Button cmdGetRightForGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetRightForGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetRightForGroup_Click);
				bool flag = this._cmdGetRightForGroup != null;
				if (flag)
				{
					this._cmdGetRightForGroup.Click -= value2;
				}
				this._cmdGetRightForGroup = value;
				flag = (this._cmdGetRightForGroup != null);
				if (flag)
				{
					this._cmdGetRightForGroup.Click += value2;
				}
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00039C38 File Offset: 0x00038038
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x00039C50 File Offset: 0x00038050
		internal virtual DataGridView grdRoleForGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdRoleForGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grdRoleForGroup = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00039C5C File Offset: 0x0003805C
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00039C74 File Offset: 0x00038074
		internal virtual Panel pnl1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnl1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnl1 = value;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00039C80 File Offset: 0x00038080
		// (set) Token: 0x060005D9 RID: 1497 RVA: 0x00039C98 File Offset: 0x00038098
		internal virtual Splitter Splitter2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Splitter2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Splitter2 = value;
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x00039CA4 File Offset: 0x000380A4
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x00039CBC File Offset: 0x000380BC
		internal virtual Panel Panel2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel2 = value;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00039CC8 File Offset: 0x000380C8
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x00039CE0 File Offset: 0x000380E0
		internal virtual TabControl TabCtr
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabCtr;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TabCtr_SelectedIndexChanged);
				bool flag = this._TabCtr != null;
				if (flag)
				{
					this._TabCtr.SelectedIndexChanged -= value2;
				}
				this._TabCtr = value;
				flag = (this._TabCtr != null);
				if (flag)
				{
					this._TabCtr.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x00039D40 File Offset: 0x00038140
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x00039D58 File Offset: 0x00038158
		internal virtual TabPage TabPageRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPageRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPageRole = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00039D64 File Offset: 0x00038164
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x00039D7C File Offset: 0x0003817C
		internal virtual TreeView tvwRoleForUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwRoleForUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.tvwRoleForUser_DoubleClick);
				bool flag = this._tvwRoleForUser != null;
				if (flag)
				{
					this._tvwRoleForUser.DoubleClick -= value2;
				}
				this._tvwRoleForUser = value;
				flag = (this._tvwRoleForUser != null);
				if (flag)
				{
					this._tvwRoleForUser.DoubleClick += value2;
				}
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00039DDC File Offset: 0x000381DC
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x00039DF4 File Offset: 0x000381F4
		internal virtual TabPage TabPageUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPageUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPageUser = value;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00039E00 File Offset: 0x00038200
		// (set) Token: 0x060005E5 RID: 1509 RVA: 0x00039E18 File Offset: 0x00038218
		internal virtual Panel Panel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel1 = value;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00039E24 File Offset: 0x00038224
		// (set) Token: 0x060005E7 RID: 1511 RVA: 0x00039E3C File Offset: 0x0003823C
		internal virtual Panel Panel3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Panel3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Panel3 = value;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00039E48 File Offset: 0x00038248
		// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00039E60 File Offset: 0x00038260
		internal virtual CheckBox chkAllRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkAllRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkAllRole_CheckedChanged);
				bool flag = this._chkAllRole != null;
				if (flag)
				{
					this._chkAllRole.CheckedChanged -= value2;
				}
				this._chkAllRole = value;
				flag = (this._chkAllRole != null);
				if (flag)
				{
					this._chkAllRole.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00039EC0 File Offset: 0x000382C0
		// (set) Token: 0x060005EB RID: 1515 RVA: 0x00039ED8 File Offset: 0x000382D8
		internal virtual Button cmdMoveRight
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdMoveRight;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.picMoveRole_Click);
				bool flag = this._cmdMoveRight != null;
				if (flag)
				{
					this._cmdMoveRight.Click -= value2;
				}
				this._cmdMoveRight = value;
				flag = (this._cmdMoveRight != null);
				if (flag)
				{
					this._cmdMoveRight.Click += value2;
				}
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00039F38 File Offset: 0x00038338
		// (set) Token: 0x060005ED RID: 1517 RVA: 0x00039F50 File Offset: 0x00038350
		internal virtual Button cmdGetRight
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetRight;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.picGetRole_Click);
				bool flag = this._cmdGetRight != null;
				if (flag)
				{
					this._cmdGetRight.Click -= value2;
				}
				this._cmdGetRight = value;
				flag = (this._cmdGetRight != null);
				if (flag)
				{
					this._cmdGetRight.Click += value2;
				}
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00039FB0 File Offset: 0x000383B0
		// (set) Token: 0x060005EF RID: 1519 RVA: 0x00039FC8 File Offset: 0x000383C8
		internal virtual DataGridView grdGroup
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdGroup;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.grdGroup_DoubleClick);
				bool flag = this._grdGroup != null;
				if (flag)
				{
					this._grdGroup.DoubleClick -= value2;
				}
				this._grdGroup = value;
				flag = (this._grdGroup != null);
				if (flag)
				{
					this._grdGroup.DoubleClick += value2;
				}
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0003A028 File Offset: 0x00038428
		// (set) Token: 0x060005F1 RID: 1521 RVA: 0x0003A040 File Offset: 0x00038440
		internal virtual DataGrid grdUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.grdUser_MouseDown);
				EventHandler value3 = new EventHandler(this.grdUser_DoubleClick);
				EventHandler value4 = new EventHandler(this.grdUser_CurrentCellChanged);
				bool flag = this._grdUser != null;
				if (flag)
				{
					this._grdUser.MouseDown -= value2;
					this._grdUser.DoubleClick -= value3;
					this._grdUser.CurrentCellChanged -= value4;
				}
				this._grdUser = value;
				flag = (this._grdUser != null);
				if (flag)
				{
					this._grdUser.MouseDown += value2;
					this._grdUser.DoubleClick += value3;
					this._grdUser.CurrentCellChanged += value4;
				}
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0003A0F0 File Offset: 0x000384F0
		// (set) Token: 0x060005F3 RID: 1523 RVA: 0x0003A108 File Offset: 0x00038508
		internal virtual DataGridTableStyle Sys_Users
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Sys_Users;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Sys_Users = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0003A114 File Offset: 0x00038514
		// (set) Token: 0x060005F5 RID: 1525 RVA: 0x0003A12C File Offset: 0x0003852C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn4 = value;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0003A138 File Offset: 0x00038538
		// (set) Token: 0x060005F7 RID: 1527 RVA: 0x0003A150 File Offset: 0x00038550
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn3 = value;
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0003A15C File Offset: 0x0003855C
		// (set) Token: 0x060005F9 RID: 1529 RVA: 0x0003A174 File Offset: 0x00038574
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn2 = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005FA RID: 1530 RVA: 0x0003A180 File Offset: 0x00038580
		// (set) Token: 0x060005FB RID: 1531 RVA: 0x0003A198 File Offset: 0x00038598
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn1 = value;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005FC RID: 1532 RVA: 0x0003A1A4 File Offset: 0x000385A4
		// (set) Token: 0x060005FD RID: 1533 RVA: 0x0003A1BC File Offset: 0x000385BC
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn33
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn33;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn33 = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005FE RID: 1534 RVA: 0x0003A1C8 File Offset: 0x000385C8
		// (set) Token: 0x060005FF RID: 1535 RVA: 0x0003A1E0 File Offset: 0x000385E0
		internal virtual DataGrid grdRolesForUsers
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdRolesForUsers;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				KeyEventHandler value2 = new KeyEventHandler(this.grdRolesForUsers_KeyDown);
				EventHandler value3 = new EventHandler(this.grdRolesForUsers_CurrentCellChanged);
				bool flag = this._grdRolesForUsers != null;
				if (flag)
				{
					this._grdRolesForUsers.KeyDown -= value2;
					this._grdRolesForUsers.CurrentCellChanged -= value3;
				}
				this._grdRolesForUsers = value;
				flag = (this._grdRolesForUsers != null);
				if (flag)
				{
					this._grdRolesForUsers.KeyDown += value2;
					this._grdRolesForUsers.CurrentCellChanged += value3;
				}
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000600 RID: 1536 RVA: 0x0003A268 File Offset: 0x00038668
		// (set) Token: 0x06000601 RID: 1537 RVA: 0x0003A280 File Offset: 0x00038680
		internal virtual DataGridTableStyle SysRFU
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SysRFU;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SysRFU = value;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000602 RID: 1538 RVA: 0x0003A28C File Offset: 0x0003868C
		// (set) Token: 0x06000603 RID: 1539 RVA: 0x0003A2A4 File Offset: 0x000386A4
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn10
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn10;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn10 = value;
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000604 RID: 1540 RVA: 0x0003A2B0 File Offset: 0x000386B0
		// (set) Token: 0x06000605 RID: 1541 RVA: 0x0003A2C8 File Offset: 0x000386C8
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn11
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn11;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn11 = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0003A2D4 File Offset: 0x000386D4
		// (set) Token: 0x06000607 RID: 1543 RVA: 0x0003A2EC File Offset: 0x000386EC
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn12
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn12;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn12 = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0003A2F8 File Offset: 0x000386F8
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0003A310 File Offset: 0x00038710
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn13
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn13;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn13 = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0003A31C File Offset: 0x0003871C
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0003A334 File Offset: 0x00038734
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn36
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn36;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn36 = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0003A340 File Offset: 0x00038740
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0003A358 File Offset: 0x00038758
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn39
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn39;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn39 = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0003A364 File Offset: 0x00038764
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x0003A37C File Offset: 0x0003877C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn40
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn40;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn40 = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0003A388 File Offset: 0x00038788
		// (set) Token: 0x06000611 RID: 1553 RVA: 0x0003A3A0 File Offset: 0x000387A0
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn41
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn41;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn41 = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0003A3AC File Offset: 0x000387AC
		// (set) Token: 0x06000613 RID: 1555 RVA: 0x0003A3C4 File Offset: 0x000387C4
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn42
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn42;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn42 = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0003A3D0 File Offset: 0x000387D0
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x0003A3E8 File Offset: 0x000387E8
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn43
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn43;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn43 = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0003A3F4 File Offset: 0x000387F4
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0003A40C File Offset: 0x0003880C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn44
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn44;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn44 = value;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0003A418 File Offset: 0x00038818
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0003A430 File Offset: 0x00038830
		internal virtual DataGridViewTextBoxColumn GroupID
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupID;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupID = value;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0003A43C File Offset: 0x0003883C
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0003A454 File Offset: 0x00038854
		internal virtual DataGridViewTextBoxColumn GroupName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._GroupName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._GroupName = value;
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0003A460 File Offset: 0x00038860
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0003A478 File Offset: 0x00038878
		internal virtual DataGridViewTextBoxColumn Column8
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Column8;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Column8 = value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0003A484 File Offset: 0x00038884
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0003A49C File Offset: 0x0003889C
		internal virtual DataGridViewTextBoxColumn IsAdmin
		{
			[DebuggerNonUserCode]
			get
			{
				return this._IsAdmin;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._IsAdmin = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0003A4A8 File Offset: 0x000388A8
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0003A4C0 File Offset: 0x000388C0
		internal virtual DataGridViewTextBoxColumn iRoleID
		{
			[DebuggerNonUserCode]
			get
			{
				return this._iRoleID;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._iRoleID = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0003A4CC File Offset: 0x000388CC
		// (set) Token: 0x06000623 RID: 1571 RVA: 0x0003A4E4 File Offset: 0x000388E4
		internal virtual DataGridViewTextBoxColumn sRoleName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._sRoleName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._sRoleName = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x0003A4F0 File Offset: 0x000388F0
		// (set) Token: 0x06000625 RID: 1573 RVA: 0x0003A508 File Offset: 0x00038908
		internal virtual DataGridViewTextBoxColumn Column3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Column3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Column3 = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x0003A514 File Offset: 0x00038914
		// (set) Token: 0x06000627 RID: 1575 RVA: 0x0003A52C File Offset: 0x0003892C
		internal virtual DataGridViewTextBoxColumn Column4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Column4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Column4 = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0003A538 File Offset: 0x00038938
		// (set) Token: 0x06000629 RID: 1577 RVA: 0x0003A550 File Offset: 0x00038950
		internal virtual DataGridViewTextBoxColumn Column5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Column5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Column5 = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0003A55C File Offset: 0x0003895C
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0003A574 File Offset: 0x00038974
		internal virtual DataGrid grdFunction
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdFunction;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grdFunction = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600062C RID: 1580 RVA: 0x0003A580 File Offset: 0x00038980
		// (set) Token: 0x0600062D RID: 1581 RVA: 0x0003A598 File Offset: 0x00038998
		internal virtual DataGridTableStyle SysFunctions
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SysFunctions;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SysFunctions = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0003A5A4 File Offset: 0x000389A4
		// (set) Token: 0x0600062F RID: 1583 RVA: 0x0003A5BC File Offset: 0x000389BC
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn23
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn23;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn23 = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0003A5C8 File Offset: 0x000389C8
		// (set) Token: 0x06000631 RID: 1585 RVA: 0x0003A5E0 File Offset: 0x000389E0
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn24
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn24;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn24 = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0003A5EC File Offset: 0x000389EC
		// (set) Token: 0x06000633 RID: 1587 RVA: 0x0003A604 File Offset: 0x00038A04
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn25
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn25;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn25 = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0003A610 File Offset: 0x00038A10
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0003A628 File Offset: 0x00038A28
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn26
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn26;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn26 = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0003A634 File Offset: 0x00038A34
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x0003A64C File Offset: 0x00038A4C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn27
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn27;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn27 = value;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0003A658 File Offset: 0x00038A58
		// (set) Token: 0x06000639 RID: 1593 RVA: 0x0003A670 File Offset: 0x00038A70
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn34
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn34;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn34 = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0003A67C File Offset: 0x00038A7C
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x0003A694 File Offset: 0x00038A94
		internal virtual MenuStrip mnuMain
		{
			[DebuggerNonUserCode]
			get
			{
				return this._mnuMain;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._mnuMain = value;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0003A6A0 File Offset: 0x00038AA0
		public frmManSysApp()
		{
			base.Load += this.QTHT_Load;
			base.KeyDown += this.QTHT_KeyDown;
			base.Closing += this.frm_QTHT_Closing;
			frmManSysApp.__ENCAddToList(this);
			this.mv_sUID = string.Empty;
			this.mv_GroupID = 0;
			this.mv_GroupName = string.Empty;
			this.mv_oContextMenuForRootFunction = new ContextMenu();
			this.mv_oContextMenuForLeafFunction = new ContextMenu();
			this.mv_oContextMenuForRootGroup = new ContextMenu();
			this.mv_oContextMenuForLeafGroup = new ContextMenu();
			this.mv_oContextMenuForRootUser = new ContextMenu();
			this.mv_oContextMenuForLeafUser = new ContextMenu();
			this.mv_oContextMenuForRootRole = new ContextMenu();
			this.mv_oContextMenuForSubSystem = new ContextMenu();
			this.mv_oContextMenuForMenuLevel1 = new ContextMenu();
			this.mv_oContextMenuForLeafRole = new ContextMenu();
			this.mv_oContextMenuForLeafRoleWithoutFunction = new ContextMenu();
			this.mv_oContextMenuForLeafRoleHasChild = new ContextMenu();
			this.mv_oContextMenuForParam = new ContextMenu();
			this.mv_oContextMenuForTbr = new ContextMenu();
			this.mnuSystem = new ToolStripMenuItem("System");
			this.mnuGroupUser = new ToolStripMenuItem("Groups");
			this.mnuUser = new ToolStripMenuItem("Users");
			this.mnuFunction = new ToolStripMenuItem("Functions");
			this.mnuRole = new ToolStripMenuItem("Roles");
			this.mnuParameter = new ToolStripMenuItem("Parameters");
			this.mnuUtility = new ToolStripMenuItem("Tiện ích");
			this.mnuUpdateVersion = new ToolStripMenuItem("Cập nhật phiên bản");
			this.mnuHelp = new ToolStripMenuItem("Help");
			this.mv_intTabIndex = 0;
			this.mv_intGroupTabIndex = 0;
			this.mv_arrNode = new ArrayList();
			this.mv_bFound = false;
			this.mv_bLoading = true;
			this.mv_oFlashForm = new frmSplash();
			this.mv_dsIconPathForToolBarButton = new DataSet();
			this.mv_objImageListForToolBarButton = new ImageList();
			this.mv_objImgForToolBarButton = new ArrayList();
			this.mv_oDSForToolBarButton = new DataSet();
			this.InitializeComponent();
			globalModule.gv_bIncreateOrDecrete = true;
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0003A8E8 File Offset: 0x00038CE8
		// (set) Token: 0x0600063F RID: 1599 RVA: 0x0003A900 File Offset: 0x00038D00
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

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0003A90C File Offset: 0x00038D0C
		// (set) Token: 0x06000641 RID: 1601 RVA: 0x0003A924 File Offset: 0x00038D24
		internal virtual ImageList imlQuanTri
		{
			[DebuggerNonUserCode]
			get
			{
				return this._imlQuanTri;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._imlQuanTri = value;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0003A930 File Offset: 0x00038D30
		// (set) Token: 0x06000643 RID: 1603 RVA: 0x0003A948 File Offset: 0x00038D48
		internal virtual ToolBarButton ToolBarButton1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton1 = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0003A954 File Offset: 0x00038D54
		// (set) Token: 0x06000645 RID: 1605 RVA: 0x0003A96C File Offset: 0x00038D6C
		internal virtual ToolBarButton ToolBarButton2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton2 = value;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0003A978 File Offset: 0x00038D78
		// (set) Token: 0x06000647 RID: 1607 RVA: 0x0003A990 File Offset: 0x00038D90
		internal virtual ToolBarButton ToolBarButton3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton3 = value;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0003A99C File Offset: 0x00038D9C
		// (set) Token: 0x06000649 RID: 1609 RVA: 0x0003A9B4 File Offset: 0x00038DB4
		internal virtual ToolBarButton ToolBarButton4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton4 = value;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0003A9C0 File Offset: 0x00038DC0
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0003A9D8 File Offset: 0x00038DD8
		internal virtual ToolBar tbrAdminSystem
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tbrAdminSystem;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ToolBarButtonClickEventHandler value2 = new ToolBarButtonClickEventHandler(this.tbrAdminSystem_ButtonClick);
				bool flag = this._tbrAdminSystem != null;
				if (flag)
				{
					this._tbrAdminSystem.ButtonClick -= value2;
				}
				this._tbrAdminSystem = value;
				flag = (this._tbrAdminSystem != null);
				if (flag)
				{
					this._tbrAdminSystem.ButtonClick += value2;
				}
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0003AA38 File Offset: 0x00038E38
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x0003AA50 File Offset: 0x00038E50
		internal virtual StatusBar StatusBar1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBar1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBar1 = value;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0003AA5C File Offset: 0x00038E5C
		// (set) Token: 0x0600064F RID: 1615 RVA: 0x0003AA74 File Offset: 0x00038E74
		internal virtual Panel pnl
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pnl;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pnl = value;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0003AA80 File Offset: 0x00038E80
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0003AA98 File Offset: 0x00038E98
		internal virtual GroupBox grbRoleInfor
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grbRoleInfor;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grbRoleInfor = value;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0003AAA4 File Offset: 0x00038EA4
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x0003AABC File Offset: 0x00038EBC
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

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0003AAC8 File Offset: 0x00038EC8
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x0003AAE0 File Offset: 0x00038EE0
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

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0003AAEC File Offset: 0x00038EEC
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x0003AB04 File Offset: 0x00038F04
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

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0003AB10 File Offset: 0x00038F10
		// (set) Token: 0x06000659 RID: 1625 RVA: 0x0003AB28 File Offset: 0x00038F28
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0003AB34 File Offset: 0x00038F34
		// (set) Token: 0x0600065B RID: 1627 RVA: 0x0003AB4C File Offset: 0x00038F4C
		internal virtual Label lblRoleName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblRoleName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblRoleName = value;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0003AB58 File Offset: 0x00038F58
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x0003AB70 File Offset: 0x00038F70
		internal virtual Label lblFunctionName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblFunctionName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblFunctionName = value;
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0003AB7C File Offset: 0x00038F7C
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0003AB94 File Offset: 0x00038F94
		internal virtual Label lblDLLName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblDLLName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblDLLName = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0003ABA0 File Offset: 0x00038FA0
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x0003ABB8 File Offset: 0x00038FB8
		internal virtual Label lblFormName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblFormName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblFormName = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0003ABC4 File Offset: 0x00038FC4
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0003ABDC File Offset: 0x00038FDC
		internal virtual Button cmdGetFunctionForRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdGetFunctionForRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdGetFunctionForRole_Click);
				bool flag = this._cmdGetFunctionForRole != null;
				if (flag)
				{
					this._cmdGetFunctionForRole.Click -= value2;
				}
				this._cmdGetFunctionForRole = value;
				flag = (this._cmdGetFunctionForRole != null);
				if (flag)
				{
					this._cmdGetFunctionForRole.Click += value2;
				}
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0003AC3C File Offset: 0x0003903C
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x0003AC54 File Offset: 0x00039054
		internal virtual System.Windows.Forms.Timer Timer1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Timer1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Timer1 = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0003AC60 File Offset: 0x00039060
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0003AC78 File Offset: 0x00039078
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn6 = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0003AC84 File Offset: 0x00039084
		// (set) Token: 0x06000669 RID: 1641 RVA: 0x0003AC9C File Offset: 0x0003909C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn7
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn7;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn7 = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0003ACA8 File Offset: 0x000390A8
		// (set) Token: 0x0600066B RID: 1643 RVA: 0x0003ACC0 File Offset: 0x000390C0
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn8
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn8;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn8 = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600066C RID: 1644 RVA: 0x0003ACCC File Offset: 0x000390CC
		// (set) Token: 0x0600066D RID: 1645 RVA: 0x0003ACE4 File Offset: 0x000390E4
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn9
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn9;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn9 = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600066E RID: 1646 RVA: 0x0003ACF0 File Offset: 0x000390F0
		// (set) Token: 0x0600066F RID: 1647 RVA: 0x0003AD08 File Offset: 0x00039108
		internal virtual DataGridTableStyle DataGridTableStyle1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTableStyle1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTableStyle1 = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000670 RID: 1648 RVA: 0x0003AD14 File Offset: 0x00039114
		// (set) Token: 0x06000671 RID: 1649 RVA: 0x0003AD2C File Offset: 0x0003912C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn5 = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000672 RID: 1650 RVA: 0x0003AD38 File Offset: 0x00039138
		// (set) Token: 0x06000673 RID: 1651 RVA: 0x0003AD50 File Offset: 0x00039150
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn19
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn19;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn19 = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0003AD5C File Offset: 0x0003915C
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x0003AD74 File Offset: 0x00039174
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn20
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn20;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn20 = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0003AD80 File Offset: 0x00039180
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0003AD98 File Offset: 0x00039198
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn21
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn21;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn21 = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0003ADA4 File Offset: 0x000391A4
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0003ADBC File Offset: 0x000391BC
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn22
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn22;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn22 = value;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0003ADC8 File Offset: 0x000391C8
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0003ADE0 File Offset: 0x000391E0
		internal virtual TextBox txtFunctionID
		{
			[DebuggerNonUserCode]
			get
			{
				return this._txtFunctionID;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._txtFunctionID = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0003ADEC File Offset: 0x000391EC
		// (set) Token: 0x0600067D RID: 1661 RVA: 0x0003AE04 File Offset: 0x00039204
		internal virtual DataGrid grdChildRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdChildRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.grdChildRole_DoubleClick);
				MouseEventHandler value3 = new MouseEventHandler(this.grdChildRole_MouseDown);
				EventHandler value4 = new EventHandler(this.grdChildRole_CurrentCellChanged);
				bool flag = this._grdChildRole != null;
				if (flag)
				{
					this._grdChildRole.DoubleClick -= value2;
					this._grdChildRole.MouseDown -= value3;
					this._grdChildRole.CurrentCellChanged -= value4;
				}
				this._grdChildRole = value;
				flag = (this._grdChildRole != null);
				if (flag)
				{
					this._grdChildRole.DoubleClick += value2;
					this._grdChildRole.MouseDown += value3;
					this._grdChildRole.CurrentCellChanged += value4;
				}
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0003AEB4 File Offset: 0x000392B4
		// (set) Token: 0x0600067F RID: 1663 RVA: 0x0003AECC File Offset: 0x000392CC
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn28
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn28;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn28 = value;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0003AED8 File Offset: 0x000392D8
		// (set) Token: 0x06000681 RID: 1665 RVA: 0x0003AEF0 File Offset: 0x000392F0
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn29
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn29;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn29 = value;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0003AEFC File Offset: 0x000392FC
		// (set) Token: 0x06000683 RID: 1667 RVA: 0x0003AF14 File Offset: 0x00039314
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn30
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn30;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn30 = value;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0003AF20 File Offset: 0x00039320
		// (set) Token: 0x06000685 RID: 1669 RVA: 0x0003AF38 File Offset: 0x00039338
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn31
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn31;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn31 = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0003AF44 File Offset: 0x00039344
		// (set) Token: 0x06000687 RID: 1671 RVA: 0x0003AF5C File Offset: 0x0003935C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn32
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn32;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn32 = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0003AF68 File Offset: 0x00039368
		// (set) Token: 0x06000689 RID: 1673 RVA: 0x0003AF80 File Offset: 0x00039380
		internal virtual DataGridTableStyle SysRoles
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SysRoles;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SysRoles = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0003AF8C File Offset: 0x0003938C
		// (set) Token: 0x0600068B RID: 1675 RVA: 0x0003AFA4 File Offset: 0x000393A4
		internal virtual DataGrid grdParamList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdParamList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.grdParamList_MouseDown);
				EventHandler value3 = new EventHandler(this.grdParamList_DoubleClick);
				EventHandler value4 = new EventHandler(this.grdParamList_CurrentCellChanged);
				bool flag = this._grdParamList != null;
				if (flag)
				{
					this._grdParamList.MouseDown -= value2;
					this._grdParamList.DoubleClick -= value3;
					this._grdParamList.CurrentCellChanged -= value4;
				}
				this._grdParamList = value;
				flag = (this._grdParamList != null);
				if (flag)
				{
					this._grdParamList.MouseDown += value2;
					this._grdParamList.DoubleClick += value3;
					this._grdParamList.CurrentCellChanged += value4;
				}
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600068C RID: 1676 RVA: 0x0003B054 File Offset: 0x00039454
		// (set) Token: 0x0600068D RID: 1677 RVA: 0x0003B06C File Offset: 0x0003946C
		internal virtual DataGridTableStyle SysParams
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SysParams;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SysParams = value;
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600068E RID: 1678 RVA: 0x0003B078 File Offset: 0x00039478
		// (set) Token: 0x0600068F RID: 1679 RVA: 0x0003B090 File Offset: 0x00039490
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn14
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn14;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn14 = value;
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0003B09C File Offset: 0x0003949C
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x0003B0B4 File Offset: 0x000394B4
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn15
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn15;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn15 = value;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0003B0C0 File Offset: 0x000394C0
		// (set) Token: 0x06000693 RID: 1683 RVA: 0x0003B0D8 File Offset: 0x000394D8
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn16
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn16;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn16 = value;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x0003B0E4 File Offset: 0x000394E4
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0003B0FC File Offset: 0x000394FC
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn17
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn17;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn17 = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0003B108 File Offset: 0x00039508
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0003B120 File Offset: 0x00039520
		internal virtual Button cmdDelFunctionForRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdDelFunctionForRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdDelFunctionForRole_Click);
				bool flag = this._cmdDelFunctionForRole != null;
				if (flag)
				{
					this._cmdDelFunctionForRole.Click -= value2;
				}
				this._cmdDelFunctionForRole = value;
				flag = (this._cmdDelFunctionForRole != null);
				if (flag)
				{
					this._cmdDelFunctionForRole.Click += value2;
				}
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0003B180 File Offset: 0x00039580
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0003B198 File Offset: 0x00039598
		internal virtual StatusBarPanel StatusBarPanel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel1 = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0003B1A4 File Offset: 0x000395A4
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0003B1BC File Offset: 0x000395BC
		internal virtual StatusBarPanel StatusBarPanel2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel2 = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0003B1C8 File Offset: 0x000395C8
		// (set) Token: 0x0600069D RID: 1693 RVA: 0x0003B1E0 File Offset: 0x000395E0
		internal virtual StatusBarPanel StatusBarPanel3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel3 = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0003B1EC File Offset: 0x000395EC
		// (set) Token: 0x0600069F RID: 1695 RVA: 0x0003B204 File Offset: 0x00039604
		internal virtual ToolBarButton ToolBarButton5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton5 = value;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0003B210 File Offset: 0x00039610
		// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0003B228 File Offset: 0x00039628
		internal virtual ToolBarButton ToolBarButton6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton6 = value;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0003B234 File Offset: 0x00039634
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0003B24C File Offset: 0x0003964C
		internal virtual ToolBarButton ToolBarButton7
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton7;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton7 = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0003B258 File Offset: 0x00039658
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x0003B270 File Offset: 0x00039670
		internal virtual ToolBarButton ToolBarButton8
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBarButton8;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ToolBarButton8 = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0003B27C File Offset: 0x0003967C
		// (set) Token: 0x060006A7 RID: 1703 RVA: 0x0003B294 File Offset: 0x00039694
		internal virtual PrintDocument PrintDocument1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._PrintDocument1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._PrintDocument1 = value;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0003B2A0 File Offset: 0x000396A0
		// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0003B2B8 File Offset: 0x000396B8
		internal virtual DataGridTextBoxColumn colEngName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._colEngName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._colEngName = value;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0003B2C4 File Offset: 0x000396C4
		// (set) Token: 0x060006AB RID: 1707 RVA: 0x0003B2DC File Offset: 0x000396DC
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

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060006AC RID: 1708 RVA: 0x0003B2E8 File Offset: 0x000396E8
		// (set) Token: 0x060006AD RID: 1709 RVA: 0x0003B300 File Offset: 0x00039700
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

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060006AE RID: 1710 RVA: 0x0003B30C File Offset: 0x0003970C
		// (set) Token: 0x060006AF RID: 1711 RVA: 0x0003B324 File Offset: 0x00039724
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

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060006B0 RID: 1712 RVA: 0x0003B330 File Offset: 0x00039730
		// (set) Token: 0x060006B1 RID: 1713 RVA: 0x0003B348 File Offset: 0x00039748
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
				MouseEventHandler value2 = new MouseEventHandler(this.picIcon_MouseDown);
				EventHandler value3 = new EventHandler(this.cmdIcon_Click);
				bool flag = this._picIcon != null;
				if (flag)
				{
					this._picIcon.MouseDown -= value2;
					this._picIcon.Click -= value3;
				}
				this._picIcon = value;
				flag = (this._picIcon != null);
				if (flag)
				{
					this._picIcon.MouseDown += value2;
					this._picIcon.Click += value3;
				}
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060006B2 RID: 1714 RVA: 0x0003B3D0 File Offset: 0x000397D0
		// (set) Token: 0x060006B3 RID: 1715 RVA: 0x0003B3E8 File Offset: 0x000397E8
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

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060006B4 RID: 1716 RVA: 0x0003B3F4 File Offset: 0x000397F4
		// (set) Token: 0x060006B5 RID: 1717 RVA: 0x0003B40C File Offset: 0x0003980C
		internal virtual ComboBox CboValue
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CboValue;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CboName_SelectedIndexChanged);
				bool flag = this._CboValue != null;
				if (flag)
				{
					this._CboValue.SelectedIndexChanged -= value2;
				}
				this._CboValue = value;
				flag = (this._CboValue != null);
				if (flag)
				{
					this._CboValue.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x0003B46C File Offset: 0x0003986C
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x0003B484 File Offset: 0x00039884
		internal virtual ComboBox CboName
		{
			[DebuggerNonUserCode]
			get
			{
				return this._CboName;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.CboName_SelectedIndexChanged);
				bool flag = this._CboName != null;
				if (flag)
				{
					this._CboName.SelectedIndexChanged -= value2;
				}
				this._CboName = value;
				flag = (this._CboName != null);
				if (flag)
				{
					this._CboName.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x0003B4E4 File Offset: 0x000398E4
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x0003B4FC File Offset: 0x000398FC
		internal virtual ToolBarButton tbrSearchTree
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tbrSearchTree;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._tbrSearchTree = value;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x0003B508 File Offset: 0x00039908
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x0003B520 File Offset: 0x00039920
		internal virtual GroupBox grbSubSystemInfor
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grbSubSystemInfor;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grbSubSystemInfor = value;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x0003B52C File Offset: 0x0003992C
		// (set) Token: 0x060006BD RID: 1725 RVA: 0x0003B544 File Offset: 0x00039944
		internal virtual PictureBox picSubSystem
		{
			[DebuggerNonUserCode]
			get
			{
				return this._picSubSystem;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.picSubSystem_Click);
				bool flag = this._picSubSystem != null;
				if (flag)
				{
					this._picSubSystem.Click -= value2;
				}
				this._picSubSystem = value;
				flag = (this._picSubSystem != null);
				if (flag)
				{
					this._picSubSystem.Click += value2;
				}
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x060006BE RID: 1726 RVA: 0x0003B5A4 File Offset: 0x000399A4
		// (set) Token: 0x060006BF RID: 1727 RVA: 0x0003B5BC File Offset: 0x000399BC
		internal virtual TabControl TabControl1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabControl1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.TabControl1_SelectedIndexChanged);
				bool flag = this._TabControl1 != null;
				if (flag)
				{
					this._TabControl1.SelectedIndexChanged -= value2;
				}
				this._TabControl1 = value;
				flag = (this._TabControl1 != null);
				if (flag)
				{
					this._TabControl1.SelectedIndexChanged += value2;
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x060006C0 RID: 1728 RVA: 0x0003B61C File Offset: 0x00039A1C
		// (set) Token: 0x060006C1 RID: 1729 RVA: 0x0003B634 File Offset: 0x00039A34
		internal virtual TabPage TabPage1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage1 = value;
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x060006C2 RID: 1730 RVA: 0x0003B640 File Offset: 0x00039A40
		// (set) Token: 0x060006C3 RID: 1731 RVA: 0x0003B658 File Offset: 0x00039A58
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn18
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn18;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn18 = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0003B664 File Offset: 0x00039A64
		// (set) Token: 0x060006C5 RID: 1733 RVA: 0x0003B67C File Offset: 0x00039A7C
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn35
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn35;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn35 = value;
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0003B688 File Offset: 0x00039A88
		// (set) Token: 0x060006C7 RID: 1735 RVA: 0x0003B6A0 File Offset: 0x00039AA0
		internal virtual TabPage TabPage2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._TabPage2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._TabPage2 = value;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0003B6AC File Offset: 0x00039AAC
		// (set) Token: 0x060006C9 RID: 1737 RVA: 0x0003B6C4 File Offset: 0x00039AC4
		internal virtual ToolBar tbrforSubSys
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tbrforSubSys;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._tbrforSubSys = value;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0003B6D0 File Offset: 0x00039AD0
		// (set) Token: 0x060006CB RID: 1739 RVA: 0x0003B6E8 File Offset: 0x00039AE8
		internal virtual Label lblLoading
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblLoading;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.lblLoading_Click);
				bool flag = this._lblLoading != null;
				if (flag)
				{
					this._lblLoading.DoubleClick -= value2;
				}
				this._lblLoading = value;
				flag = (this._lblLoading != null);
				if (flag)
				{
					this._lblLoading.DoubleClick += value2;
				}
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0003B748 File Offset: 0x00039B48
		// (set) Token: 0x060006CD RID: 1741 RVA: 0x0003B760 File Offset: 0x00039B60
		internal virtual RichTextBox label5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._label5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._label5 = value;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0003B76C File Offset: 0x00039B6C
		// (set) Token: 0x060006CF RID: 1743 RVA: 0x0003B784 File Offset: 0x00039B84
		internal virtual Splitter Splitter1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Splitter1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Splitter1 = value;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0003B790 File Offset: 0x00039B90
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x0003B7A8 File Offset: 0x00039BA8
		internal virtual TreeView tvwAdminSystem
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwAdminSystem;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				DragEventHandler value2 = new DragEventHandler(this.tvwAdminSystem_DragDrop);
				ItemDragEventHandler value3 = new ItemDragEventHandler(this.tvwAdminSystem_ItemDrag);
				DragEventHandler value4 = new DragEventHandler(this.tvwAdminSystem_DragEnter);
				TreeViewEventHandler value5 = new TreeViewEventHandler(this.tvwAdminSystem_AfterSelect);
				EventHandler value6 = new EventHandler(this.tvwAdminSystem_DoubleClick);
				MouseEventHandler value7 = new MouseEventHandler(this.tvwFunction_MouseDown);
				EventHandler value8 = new EventHandler(this.tvwAdminSystem_Click);
				KeyEventHandler value9 = new KeyEventHandler(this.tvwAdminSystem_KeyDown);
				bool flag = this._tvwAdminSystem != null;
				if (flag)
				{
					this._tvwAdminSystem.DragDrop -= value2;
					this._tvwAdminSystem.ItemDrag -= value3;
					this._tvwAdminSystem.DragEnter -= value4;
					this._tvwAdminSystem.AfterSelect -= value5;
					this._tvwAdminSystem.DoubleClick -= value6;
					this._tvwAdminSystem.MouseDown -= value7;
					this._tvwAdminSystem.Click -= value8;
					this._tvwAdminSystem.KeyDown -= value9;
				}
				this._tvwAdminSystem = value;
				flag = (this._tvwAdminSystem != null);
				if (flag)
				{
					this._tvwAdminSystem.DragDrop += value2;
					this._tvwAdminSystem.ItemDrag += value3;
					this._tvwAdminSystem.DragEnter += value4;
					this._tvwAdminSystem.AfterSelect += value5;
					this._tvwAdminSystem.DoubleClick += value6;
					this._tvwAdminSystem.MouseDown += value7;
					this._tvwAdminSystem.Click += value8;
					this._tvwAdminSystem.KeyDown += value9;
				}
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0003B930 File Offset: 0x00039D30
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0003B948 File Offset: 0x00039D48
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn37
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn37;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn37 = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0003B954 File Offset: 0x00039D54
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0003B96C File Offset: 0x00039D6C
		internal virtual LinkLabel LinkLabel1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._LinkLabel1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				LinkLabelLinkClickedEventHandler value2 = new LinkLabelLinkClickedEventHandler(this.LinkLabel1_LinkClicked);
				bool flag = this._LinkLabel1 != null;
				if (flag)
				{
					this._LinkLabel1.LinkClicked -= value2;
				}
				this._LinkLabel1 = value;
				flag = (this._LinkLabel1 != null);
				if (flag)
				{
					this._LinkLabel1.LinkClicked += value2;
				}
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0003B9CC File Offset: 0x00039DCC
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0003B9E4 File Offset: 0x00039DE4
		internal virtual DataGridTextBoxColumn DataGridTextBoxColumn38
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridTextBoxColumn38;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridTextBoxColumn38 = value;
			}
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x00040C7C File Offset: 0x0003F07C
		private void Flashing()
		{
			this.mv_oFlashForm.ShowDialog();
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x00040C8C File Offset: 0x0003F08C
		private void Initialize(object sender, EventArgs e)
		{
			clsBuildTreeView sv_clsBuildTreeView = new clsBuildTreeView();
			try
			{
				MessageBox.Show("Step 1");
				GC.Collect();
				globalModule.GetRegValueForOptions();
				this.tvwAdminSystem.BeginUpdate();
				sv_clsBuildTreeView.BuildTreeView(this.tvwAdminSystem, this.imgAdminnistration);
				MessageBox.Show("Step 2");
				this.CreateContextMenu();
				MessageBox.Show("Step 3");
				this.CreateDefautlMenu();
				DataGrid grdFunction = this.grdFunction;
				grdFunction.TableStyles[0].MappingName = "Sys_Functions";
				grdFunction.DataSource = globalModule.gv_dsFunction.Tables[0].DefaultView;
				grdFunction.ContextMenu = this.mv_oContextMenuForLeafFunction;
				grdFunction.CaptionText = "Tổng số " + Conversions.ToString(globalModule.gv_dsFunction.Tables[0].Rows.Count) + " chức năng";
				globalModule.gv_dsFunction.Tables[0].DefaultView.AllowNew = false;
				globalModule.gv_dsFunction.Tables[0].DefaultView.AllowDelete = false;
				this.mv_oDTRolesForUser = globalModule.gv_dsRolesForUsers.Tables[0].Clone();
				this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
				this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
				this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
				this.mv_bLoading = false;
				this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[1];
				this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), e);
				this.BuildMainMenu(this.tvwAdminSystem.SelectedNode, Conversions.ToString(this.tvwAdminSystem.SelectedNode.Tag));
				bool flag = !this.mv_bLoading;
				if (flag)
				{
					this.StatusBar1.Panels[1].Text = globalModule.gv_sBranchName;
				}
				flag = !this.mv_bLoading;
				if (flag)
				{
					this.StatusBar1.Panels[2].Text = "Bạn đang chọn Node người dùng";
				}
				globalModule.gv_oNode = (TreeNode)this.tvwAdminSystem.Nodes[0].Nodes[3].Clone();
				this.TabPage2.ContextMenu = this.mv_oContextMenuForTbr;
				this.tvwAdminSystem.EndUpdate();
				globalModule.gv_dsParam.Tables[0].DefaultView.AllowDelete = false;
				globalModule.gv_dsRole.Tables[0].DefaultView.AllowDelete = false;
				globalModule.gv_dsRolesForUsers.Tables[0].DefaultView.AllowDelete = false;
				globalModule.gv_dsUser.Tables[0].DefaultView.AllowDelete = false;
				globalModule.gv_dsParam.Tables[0].DefaultView.AllowNew = false;
				globalModule.gv_dsRole.Tables[0].DefaultView.AllowNew = false;
				globalModule.gv_dsRolesForUsers.Tables[0].DefaultView.AllowNew = false;
				globalModule.gv_dsUser.Tables[0].DefaultView.AllowNew = false;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0004101C File Offset: 0x0003F41C
		private void CreateDefautlMenu()
		{
			this.mnuSystem.DropDownItems.Clear();
			this.mnuHelp.DropDownItems.Clear();
			this.mnuUtility.DropDownItems.Clear();
			this.mnuUpdateVersion.DropDownItems.Clear();
			this.mnuSystem.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripMenuItem("Thay đổi mật khẩu", null, new EventHandler(this.ChangeAdminPWD)),
				new ToolStripMenuItem("Backup-Restore DataBase", null, new EventHandler(this.BackUpAndRestoreDB)),
				new ToolStripMenuItem("Gen code", null, new EventHandler(this.GenCode)),
				new ToolStripSeparator(),
				new ToolStripMenuItem("Cập nhật đơn vị làm việc", null, new EventHandler(this.UpdateBranchInfor)),
				new ToolStripMenuItem("Thêm mới đơn vị làm việc", null, new EventHandler(this.InsertBranchInfor)),
				new ToolStripSeparator(),
				new ToolStripMenuItem("Quản lý các Message của hệ thống", null, new EventHandler(this.MsgMan)),
				new ToolStripMenuItem("Exit", null, new EventHandler(this.ExitApp))
			});
			this.mnuHelp.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripMenuItem("Help", null, new EventHandler(this._Help)),
				new ToolStripMenuItem("About", null, new EventHandler(this.About))
			});
			this.mnuUtility.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripMenuItem("Tùy chọn cấu hình", null, new EventHandler(this._Option)),
				new ToolStripSeparator(),
				new ToolStripMenuItem("Xuất Role ra file Exel", null, new EventHandler(this._RoleToExelFile)),
				new ToolStripMenuItem("Cập nhật danh sách Icon", null, new EventHandler(this._InsertImgAndIcon)),
				new ToolStripSeparator(),
				new ToolStripMenuItem("Nhập cấu hình từ file XML", null, new EventHandler(this._ConfigurationnInput)),
				new ToolStripMenuItem("Xuất cấu hình ra file XML", null, new EventHandler(this._ConfigurationnOutput))
			});
			this.mnuUpdateVersion.DropDownItems.AddRange(new ToolStripItem[]
			{
				new ToolStripMenuItem("Cập nhật phiên bản", null, new EventHandler(this._UpdateVersion)),
				new ToolStripMenuItem("Cập nhật phiên bản theo lô", null, new EventHandler(this._UpdateVersionBatch))
			});
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x000412B8 File Offset: 0x0003F6B8
		private void CreateContextMenu()
		{
			this.mv_oContextMenuForRootGroup.MenuItems.Clear();
			this.mv_oContextMenuForRootGroup.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("New Group", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertGroupUser_Click))
			});
			this.mv_oContextMenuForLeafGroup.MenuItems.Clear();
			this.mv_oContextMenuForLeafGroup.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Update Group", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateGroupUser_Click)),
				new IconMenuItem("Delete Group", Application.StartupPath + "\\Icons\\DeleteUser.ico", new EventHandler(this.DeleteGroupUser_Click))
			});
			this.mv_oContextMenuForRootUser.MenuItems.Clear();
			this.mv_oContextMenuForRootUser.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Thêm mới người dùng", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertUser_Click))
			});
			this.mv_oContextMenuForLeafUser.MenuItems.Clear();
			this.mv_oContextMenuForLeafUser.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Cập nhật người dùng", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateUser_Click)),
				new IconMenuItem("Xóa người dùng", Application.StartupPath + "\\Icons\\DeleteUser.ico", new EventHandler(this.DeleteUser_Click)),
				new IconMenuItem("-"),
				new IconMenuItem("Xóa mật khẩu", Application.StartupPath + "\\Icons\\Delete.ico", new EventHandler(this.ClearPassword_Click)),
				new IconMenuItem("Xóa tất cả các người dùng' Password", Application.StartupPath + "\\Icons\\DeleteAllUsers.ico", new EventHandler(this.ClearAllPassword_Click)),
				new IconMenuItem("-"),
				new IconMenuItem("Delegate User", Application.StartupPath + "\\Icons\\DeleteAllUsers.ico", new EventHandler(this.DelegateUser_Click))
			});
			this.mv_oContextMenuForRootFunction.MenuItems.Clear();
			this.mv_oContextMenuForRootFunction.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Thêm chức năng", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertFunction_Click)),
				new IconMenuItem("Kích hoạt tất cả các chức năng", Application.StartupPath + "\\Icons\\UnlockAll.ico", new EventHandler(this.ActivateAllFunctions_Click)),
				new IconMenuItem("-"),
				new IconMenuItem("Khóa tất cả các chức năng", Application.StartupPath + "\\Icons\\LockAll.ico", new EventHandler(this.LockAllFunctions_Click))
			});
			this.mv_oContextMenuForLeafFunction.MenuItems.Clear();
			this.mv_oContextMenuForLeafFunction.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Cập nhật chức năng", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateFunction_Click)),
				new IconMenuItem("Khóa chức năng", new EventHandler(this.LockFunction_Click)),
				new IconMenuItem("-"),
				new IconMenuItem("Xóa chức năng", Application.StartupPath + "\\Icons\\Delete.ico", new EventHandler(this.DeleteFunction_Click))
			});
			this.mv_oContextMenuForRootRole.MenuItems.Clear();
			this.mv_oContextMenuForRootRole.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Thêm phân hệ", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertSubSystemClick))
			});
			this.mv_oContextMenuForMenuLevel1.MenuItems.Clear();
			this.mv_oContextMenuForMenuLevel1.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Xóa phân hệ", Application.StartupPath + "\\Icons\\Delete.ico", new EventHandler(this.DeleteRole_Click)),
				new IconMenuItem("Cập nhật phân hệ", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateSubSystem_Click)),
				new IconMenuItem("Cập nhật ToolBar", Application.StartupPath + "\\Icons\\InsertToolBar.ico", new EventHandler(this.ShowCollection)),
				new IconMenuItem("-"),
				new IconMenuItem("Thêm Menu cấp 1", Application.StartupPath + "\\Icons\\InsertMenu.ico", new EventHandler(this.InsertMenuLevel1_Click)),
				new IconMenuItem("Chọn Icon cho phân hệ", Application.StartupPath + "\\Icons\\ChooseICO.ico", new EventHandler(this.UpdateIcon)),
				new IconMenuItem("Chọn ảnh nền cho phân hệ", Application.StartupPath + "\\Icons\\ChooseImg.ico", new EventHandler(this.UpdateImgPath))
			});
			this.mv_oContextMenuForLeafRoleHasChild.MenuItems.Clear();
			this.mv_oContextMenuForLeafRoleHasChild.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Thêm mới Role", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertRole_Click)),
				new IconMenuItem("Cập nhật Role", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateRole_Click))
			});
			this.mv_oContextMenuForLeafRole.MenuItems.Clear();
			this.mv_oContextMenuForLeafRole.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Cập nhật Role", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateRole_Click)),
				new IconMenuItem("Xóa Role", Application.StartupPath + "\\Icons\\Delete.ico", new EventHandler(this.DeleteRole_Click)),
				new IconMenuItem("-"),
				new IconMenuItem("Chuyển tới chức năng", Application.StartupPath + "\\Icons\\Find.ico", new EventHandler(this.gotoFuntion))
			});
			this.mv_oContextMenuForLeafRoleWithoutFunction.MenuItems.Clear();
			this.mv_oContextMenuForLeafRoleWithoutFunction.MenuItems.AddRange(new IconMenuItem[]
			{
				new IconMenuItem("Thêm mới Role", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertRole_Click)),
				new IconMenuItem("Cập nhật Role", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateRole_Click)),
				new IconMenuItem("-"),
				new IconMenuItem("Xóa Role", Application.StartupPath + "\\Icons\\Delete.ico", new EventHandler(this.DeleteRole_Click))
			});
			this.mv_oContextMenuForParam.MenuItems.Clear();
			this.mv_oContextMenuForParam.MenuItems.AddRange(new MenuItem[]
			{
				new IconMenuItem("Thêm mới tham số", Application.StartupPath + "\\Icons\\Insert.ico", new EventHandler(this.InsertParam)),
				new IconMenuItem("Cập nhật tham số", Application.StartupPath + "\\Icons\\Update.ico", new EventHandler(this.UpdateParam)),
				new IconMenuItem("Xóa tham số", Application.StartupPath + "\\Icons\\Delete.ico", new EventHandler(this.DeleteParam)),
				new IconMenuItem("Khóa tham số", Application.StartupPath + "\\Icons\\Lock.ico", new EventHandler(this.ActivateStatus))
			});
			this.mv_oContextMenuForTbr.MenuItems.Clear();
			this.mv_oContextMenuForTbr.MenuItems.Add(new IconMenuItem("Collection", new EventHandler(this.ShowCollection)));
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00041AE0 File Offset: 0x0003FEE0
		private void QTHT_Load(object sender, EventArgs e)
		{
			this.grdFunction.MouseDown += this.grdFunction_MouseDown;
			this.grdFunction.DoubleClick += this.grdFunction_DoubleClick;
			this.grdFunction.CurrentCellChanged += this.grdFunction_CurrentCellChanged;
			globalModule.gv_oTTT.SetToolTip(this.picIcon, "Click vào đây để chọn Icon cho chức năng");
			this.EnvisibleAllControls();
			bool flag = File.Exists(Application.StartupPath + "\\Introduction.rtf");
			if (flag)
			{
				this.label5.LoadFile(Application.StartupPath + "\\Introduction.rtf");
			}
			flag = this.LoginSystem(RuntimeHelpers.GetObjectValue(sender), e);
			if (!flag)
			{
				Application.Exit();
			}
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00041BA8 File Offset: 0x0003FFA8
		private bool LoginSystem(object sender, EventArgs e)
		{
			clsUtility clsUtil = new clsUtility();
			bool flag = globalVariables.SqlConn == null;
			bool LoginSystem;
			if (flag)
			{
				LoginSystem = false;
			}
			else
			{
				flag = !clsUtil.CheckTable("Sys_MANAGEMENTUNIT", "");
				if (flag)
				{
					new Frm_AddBranch
					{
						mv_bInsert = true
					}.ShowDialog();
				}
				flag = !clsUtil.CheckTable("Sys_MANAGEMENTUNIT", "PK_sBranchID=N'" + globalModule.gv_sBranchID + "'");
				if (flag)
				{
					MessageBox.Show("Không tồn tại chi nhánh làm việc có mã: " + globalModule.gv_sBranchID + " trong CSDL. Đề nghị bạn chỉnh lại thông tin file cấu hình cho đúng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					LoginSystem = false;
				}
				else
				{
					flag = !clsUtil.CheckTable("Sys_ADMINISTRATOR", "FP_sBranchID=N'" + globalModule.gv_sBranchID + "'");
					if (flag)
					{
						InsertUser sv_oForm = new InsertUser("Thêm quản trị hệ thống");
						try
						{
							sv_oForm.ps_iStatus = globalModule.Status.Insert;
							sv_oForm.mv_bAdmin = true;
							sv_oForm.ShowDialog();
							bool sv_bSucess = sv_oForm.pb_Success;
							string sv_sUserName = sv_oForm.ps_UserName;
							flag = sv_bSucess;
							if (flag)
							{
								MessageBox.Show("Thêm Admin thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
						catch (Exception ex2)
						{
						}
					}
					frmLogin sv_oLoginForm = new frmLogin();
					sv_oLoginForm.ShowDialog();
					MessageBox.Show("ShowDialog OK");
					try
					{
						flag = globalModule.gv_bLoginSuccess;
						if (flag)
						{
							Application.DoEvents();
							MessageBox.Show("Step 0");
							this.Initialize(RuntimeHelpers.GetObjectValue(sender), e);
							Application.DoEvents();
							this.tbrAdminSystem.Buttons[0].Enabled = false;
						}
						else
						{
							MessageBox.Show("gv_bLoginSuccess False");
							this.tbrAdminSystem.Buttons[0].Enabled = true;
						}
						this.getShortCutKey();
						this.Splitter2.Height = 3;
						LoginSystem = true;
					}
					catch (Exception ex)
					{
						MessageBox.Show(ex.Message);
						this.mv_oFlashForm.thre.Abort();
						this.mv_oFlashForm.Close();
					}
				}
			}
			return LoginSystem;
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00041DE0 File Offset: 0x000401E0
		private void QTHT_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				Keys keyCode = e.KeyCode;
				bool flag = keyCode == Keys.Escape;
				if (flag)
				{
					bool flag2 = MessageBox.Show("Bạn có thực sự muốn thoát khỏi chương trình Quản trị hệ thống không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (flag2)
					{
						this.Close();
					}
				}
				else
				{
					bool flag2 = keyCode == Keys.F12;
					if (flag2)
					{
						InsertUser sv_oForm = new InsertUser("Thêm quản trị hệ thống");
						try
						{
							sv_oForm.ps_iStatus = globalModule.Status.Insert;
							sv_oForm.mv_bAdmin = true;
							sv_oForm.ShowDialog();
							bool sv_bSucess = sv_oForm.pb_Success;
							string sv_sUserName = sv_oForm.ps_UserName;
							flag2 = sv_bSucess;
							if (flag2)
							{
								MessageBox.Show("Thêm Admin thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
						catch (Exception ex)
						{
						}
					}
					else
					{
						flag2 = (keyCode == Keys.N);
						if (flag2)
						{
							flag = (e.Modifiers == Keys.Control);
							if (flag)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[1];
							}
						}
						else
						{
							flag2 = (keyCode == Keys.C);
							if (flag2)
							{
								flag = (e.Modifiers == Keys.Control);
								if (flag)
								{
									this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[2];
								}
							}
							else
							{
								flag2 = (keyCode == Keys.R);
								if (flag2)
								{
									flag = (e.Modifiers == Keys.Control);
									if (flag)
									{
										this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[3];
									}
								}
								else
								{
									flag2 = (keyCode == Keys.T);
									if (flag2)
									{
										flag = (e.Modifiers == Keys.Control);
										if (flag)
										{
											this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[4];
										}
									}
									else
									{
										flag2 = (keyCode == Keys.S);
										if (flag2)
										{
											flag = (e.Modifiers == Keys.Control);
											if (flag)
											{
												this.SearchStart();
											}
										}
									}
								}
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00042044 File Offset: 0x00040444
		private void InsertParam(object sender, EventArgs e)
		{
			try
			{
				frm_AddParameter sv_oForm = new frm_AddParameter("Thêm mới tham số");
				try
				{
					sv_oForm.mv_iStatus = globalModule.Status.Insert;
					sv_oForm.ShowDialog();
				}
				catch (Exception ex)
				{
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000420B4 File Offset: 0x000404B4
		private void UpdateParam(object sender, EventArgs e)
		{
			try
			{
				frm_AddParameter sv_oForm = new frm_AddParameter("Cập nhật tham số");
				try
				{
					sv_oForm.mv_iStatus = globalModule.Status.Update;
					bool flag = globalModule.gv_bCallContextMenuFromTreeView;
					string sv_sParamName;
					if (flag)
					{
						sv_oForm.mv_sParamName = sv_sParamName;
						sv_sParamName = this.tvwAdminSystem.SelectedNode.Text.Trim();
					}
					else
					{
						sv_oForm.mv_sParamName = this.grdParamList[this.grdParamList.CurrentRowIndex, 1].ToString();
						sv_sParamName = this.grdParamList[this.grdParamList.CurrentRowIndex, 1].ToString();
					}
					sv_oForm.mv_sParamName = sv_sParamName;
					sv_oForm.ShowDialog();
					sv_sParamName = sv_oForm.mv_sParamName;
					flag = sv_oForm.mv_bSuccess;
					if (flag)
					{
						TreeNode selectedNode = this.tvwAdminSystem.SelectedNode;
						selectedNode.Text = sv_sParamName;
						flag = (this.tvwAdminSystem.SelectedNode.NextNode != null);
						if (flag)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
						}
						else
						{
							flag = (this.tvwAdminSystem.SelectedNode.PrevNode != null);
							if (flag)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00042250 File Offset: 0x00040650
		private void DeleteParam(object sender, EventArgs e)
		{
			try
			{
				cls_Parameter sv_clsParam = new cls_Parameter();
				try
				{
					string sParamName = this.tvwAdminSystem.SelectedNode.Text.Trim();
					TreeNode sv_oNode = this.tvwAdminSystem.SelectedNode;
					bool flag = MessageBox.Show("Bạn có muốn xóa tham số " + sParamName + " không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
					if (flag)
					{
						bool flag2 = sv_clsParam.DeleteParam(sParamName, this.tvwAdminSystem.SelectedNode);
						if (flag2)
						{
							MessageBox.Show("Đã xóa thành công tham số " + sParamName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x00042324 File Offset: 0x00040724
		private void ActivateStatus(object sender, EventArgs e)
		{
			try
			{
				cls_Parameter sv_clsParam = new cls_Parameter();
				string sName = this.tvwAdminSystem.SelectedNode.Text.Trim();
				bool flag = this.tvwAdminSystem.SelectedNode.ForeColor.Equals(globalModule.gv_LockedParamColor);
				if (flag)
				{
					bool flag2 = sv_clsParam.bUpdateParamStatus(sName, true);
					if (flag2)
					{
						TreeNode selectedNode = this.tvwAdminSystem.SelectedNode;
						selectedNode.ForeColor = Color.Navy;
						selectedNode.SelectedImageIndex = 9;
						selectedNode.ImageIndex = 9;
						flag2 = (this.tvwAdminSystem.SelectedNode.NextNode != null);
						if (flag2)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
						}
						else
						{
							flag2 = (this.tvwAdminSystem.SelectedNode.PrevNode != null);
							if (flag2)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
							}
						}
						try
						{
							foreach (object obj in globalModule.gv_dsParam.Tables[0].Rows)
							{
								DataRow sv_oDR = (DataRow)obj;
								flag2 = (Operators.CompareString(sv_oDR["sName"].ToString().ToUpper(), sName.ToUpper(), false) == 0);
								if (flag2)
								{
									sv_oDR["iStatus"] = 1;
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
						flag2 = globalModule.gv_bAnnouceAfterActivatingParam;
						if (flag2)
						{
							MessageBox.Show("Đã kích hoạt tham số " + sName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
				else
				{
					bool flag2 = sv_clsParam.bUpdateParamStatus(sName, false);
					if (flag2)
					{
						TreeNode selectedNode2 = this.tvwAdminSystem.SelectedNode;
						selectedNode2.ForeColor = globalModule.gv_LockedParamColor;
						flag2 = (this.tvwAdminSystem.SelectedNode.NextNode != null);
						if (flag2)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
						}
						else
						{
							flag2 = (this.tvwAdminSystem.SelectedNode.PrevNode != null);
							if (flag2)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
							}
						}
						try
						{
							foreach (object obj2 in globalModule.gv_dsParam.Tables[0].Rows)
							{
								DataRow sv_oDR2 = (DataRow)obj2;
								flag2 = (Operators.CompareString(sv_oDR2["sName"].ToString().ToUpper(), sName.ToUpper(), false) == 0);
								if (flag2)
								{
									sv_oDR2["iStatus"] = 0;
									break;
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
						flag2 = globalModule.gv_bAnnouceAfterLockingParam;
						if (flag2)
						{
							MessageBox.Show("Đã khóa tham số " + sName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x000426C8 File Offset: 0x00040AC8
		private void InsertFunction_Click(object sender, EventArgs e)
		{
			InsertFunction sv_oForm = new InsertFunction("Thêm mới chức năng");
			try
			{
				sv_oForm.ps_iStatus = 1;
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00042718 File Offset: 0x00040B18
		private void UpdateFunction_Click(object sender, EventArgs e)
		{
			InsertFunction sv_oForm = new InsertFunction("Cập nhật chức năng");
			try
			{
				sv_oForm.ps_iStatus = 0;
				string sv_sFunctionName = this.tvwAdminSystem.SelectedNode.Text.Trim();
				bool flag = globalModule.gv_bCallContextMenuFromTreeView;
				int sv_iID;
				if (flag)
				{
					sv_iID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
					sv_oForm.ps_FunctionName = sv_sFunctionName;
				}
				else
				{
					sv_iID = Conversions.ToInteger(this.grdFunction[this.grdFunction.CurrentRowIndex, 1]);
					sv_oForm.ps_FunctionName = this.grdFunction[this.grdFunction.CurrentRowIndex, 2].ToString();
				}
				sv_oForm.ps_iID = sv_iID;
				sv_oForm.ShowDialog();
				sv_sFunctionName = sv_oForm.ps_FunctionName;
				bool sv_bEnable = sv_oForm.pb_Enable;
				flag = sv_oForm.pb_Success;
				if (flag)
				{
					bool flag2 = Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFFUNCTIONS#", CompareMethod.Binary) > 0;
					if (flag2)
					{
						bool flag3 = sv_sFunctionName.Trim().ToUpper().Equals(this.tvwAdminSystem.SelectedNode.Text.Trim().ToUpper());
						if (flag3)
						{
							TreeNode selectedNode = this.tvwAdminSystem.SelectedNode;
							TreeNode treeNode = selectedNode;
							object obj = Interaction.IIf(sv_bEnable, Color.Navy, Color.DarkGray);
							Color color;
							treeNode.ForeColor = ((obj != null) ? ((Color)obj) : color);
						}
						else
						{
							TreeNode selectedNode2 = this.tvwAdminSystem.SelectedNode;
							selectedNode2.Text = sv_sFunctionName;
							TreeNode treeNode2 = selectedNode2;
							object obj2 = Interaction.IIf(sv_bEnable, Color.Navy, Color.DarkGray);
							Color color;
							treeNode2.ForeColor = ((obj2 != null) ? ((Color)obj2) : color);
						}
						flag3 = (this.tvwAdminSystem.SelectedNode.NextNode != null);
						if (flag3)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
						}
						else
						{
							flag3 = (this.tvwAdminSystem.SelectedNode.PrevNode != null);
							if (flag3)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x000429B4 File Offset: 0x00040DB4
		public void LockFunction_Click(object sender, EventArgs e)
		{
			clsFunction sv_oFunction = new clsFunction();
			try
			{
				int sv_iRole = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
				bool flag = this.tvwAdminSystem.SelectedNode.ForeColor.Equals(globalModule.gv_LockedFunctionColor);
				if (flag)
				{
					bool flag2 = sv_oFunction.bLockFunction(sv_iRole, false);
					if (flag2)
					{
						TreeNode selectedNode = this.tvwAdminSystem.SelectedNode;
						selectedNode.ForeColor = Color.Navy;
						selectedNode.SelectedImageIndex = 4;
						selectedNode.ImageIndex = 4;
						flag2 = globalModule.gv_bAnnouceAfterActivatingFunction;
						if (flag2)
						{
							MessageBox.Show("Đã kích hoạt " + this.tvwAdminSystem.SelectedNode.Text + " thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						flag2 = (this.tvwAdminSystem.SelectedNode.NextNode != null);
						if (flag2)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
						}
						else
						{
							flag2 = (this.tvwAdminSystem.SelectedNode.PrevNode != null);
							if (flag2)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
							}
						}
						try
						{
							foreach (object obj in globalModule.gv_dsFunction.Tables[0].Rows)
							{
								DataRow sv_oDR = (DataRow)obj;
								flag2 = Operators.ConditionalCompareObjectEqual(sv_oDR["Pk_iID"], sv_iRole, false);
								if (flag2)
								{
									sv_oDR["bEnable"] = 1;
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
							foreach (object obj2 in globalModule.gv_dsRole.Tables[0].Rows)
							{
								DataRow dr = (DataRow)obj2;
								flag2 = Operators.ConditionalCompareObjectEqual(dr["FK_iFunctionID"], sv_iRole, false);
								if (flag2)
								{
									dr["bEnable"] = 1;
									break;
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
						globalModule.gv_dsRole.Tables[0].AcceptChanges();
						globalModule.gv_bChangeToolBar = true;
						this.TabControl1.SelectedIndex = 0;
					}
				}
				else
				{
					bool flag2 = sv_oFunction.bLockFunction(sv_iRole, true);
					if (flag2)
					{
						TreeNode selectedNode2 = this.tvwAdminSystem.SelectedNode;
						selectedNode2.ForeColor = globalModule.gv_LockedFunctionColor;
						selectedNode2.SelectedImageIndex = 17;
						selectedNode2.ImageIndex = 17;
						flag2 = globalModule.gv_bAnnouceAfterLockingFunction;
						if (flag2)
						{
							MessageBox.Show("Đã khóa " + this.tvwAdminSystem.SelectedNode.Text + " thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						flag2 = (this.tvwAdminSystem.SelectedNode.NextNode != null);
						if (flag2)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
						}
						else
						{
							flag2 = (this.tvwAdminSystem.SelectedNode.PrevNode != null);
							if (flag2)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
							}
						}
						try
						{
							foreach (object obj3 in globalModule.gv_dsFunction.Tables[0].Rows)
							{
								DataRow sv_oDR = (DataRow)obj3;
								flag2 = Operators.ConditionalCompareObjectEqual(sv_oDR["Pk_iID"], sv_iRole, false);
								if (flag2)
								{
									sv_oDR["bEnable"] = 0;
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator3;
							flag2 = (enumerator3 is IDisposable);
							if (flag2)
							{
								(enumerator3 as IDisposable).Dispose();
							}
						}
						try
						{
							foreach (object obj4 in globalModule.gv_dsRole.Tables[0].Rows)
							{
								DataRow dr2 = (DataRow)obj4;
								flag2 = Operators.ConditionalCompareObjectEqual(dr2["FK_iFunctionID"], sv_iRole, false);
								if (flag2)
								{
									dr2["bEnable"] = 0;
									break;
								}
							}
						}
						finally
						{
							IEnumerator enumerator4;
							flag2 = (enumerator4 is IDisposable);
							if (flag2)
							{
								(enumerator4 as IDisposable).Dispose();
							}
						}
						globalModule.gv_dsRole.Tables[0].AcceptChanges();
						globalModule.gv_bChangeToolBar = true;
						this.TabControl1.SelectedIndex = 0;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x00042F4C File Offset: 0x0004134C
		public void ActivateAllFunctions_Click(object sender, EventArgs e)
		{
			clsFunction sv_oFunction = new clsFunction();
			try
			{
				try
				{
					foreach (object obj in this.tvwAdminSystem.Nodes[0].Nodes[2].Nodes)
					{
						TreeNode sv_oNode = (TreeNode)obj;
						bool flag = sv_oNode.ForeColor.Equals(globalModule.gv_LockedFunctionColor);
						if (flag)
						{
							bool flag2 = sv_oFunction.bLockFunction(Conversions.ToInteger(sv_oNode.Tag.ToString().Substring(checked(sv_oNode.Tag.ToString().IndexOf("#") + 1))), false);
							if (flag2)
							{
								TreeNode treeNode = sv_oNode;
								treeNode.ForeColor = Color.Navy;
								treeNode.SelectedImageIndex = 4;
								treeNode.ImageIndex = 4;
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag2 = enumerator is IDisposable;
					if (flag2)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (object obj2 in globalModule.gv_dsFunction.Tables[0].Rows)
					{
						DataRow sv_oDR = (DataRow)obj2;
						sv_oDR["bEnable"] = 1;
					}
				}
				finally
				{
					IEnumerator enumerator2;
					bool flag2 = enumerator2 is IDisposable;
					if (flag2)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				Thread t = new Thread(new ThreadStart(this.ActivateAllRoles));
				t.Start();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00043144 File Offset: 0x00041544
		public void LockAllFunctions_Click(object sender, EventArgs e)
		{
			clsFunction sv_oFunction = new clsFunction();
			try
			{
				try
				{
					foreach (object obj in this.tvwAdminSystem.Nodes[0].Nodes[2].Nodes)
					{
						TreeNode sv_oNode = (TreeNode)obj;
						bool flag = !sv_oNode.ForeColor.Equals(Color.DarkGray);
						if (flag)
						{
							bool flag2 = sv_oFunction.bLockFunction(Conversions.ToInteger(sv_oNode.Tag.ToString().Substring(checked(sv_oNode.Tag.ToString().IndexOf("#") + 1))), true);
							if (flag2)
							{
								TreeNode treeNode = sv_oNode;
								treeNode.ForeColor = globalModule.gv_LockedFunctionColor;
								treeNode.SelectedImageIndex = 17;
								treeNode.ImageIndex = 17;
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag2 = enumerator is IDisposable;
					if (flag2)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (object obj2 in globalModule.gv_dsFunction.Tables[0].Rows)
					{
						DataRow sv_oDR = (DataRow)obj2;
						sv_oDR["bEnable"] = 0;
					}
				}
				finally
				{
					IEnumerator enumerator2;
					bool flag2 = enumerator2 is IDisposable;
					if (flag2)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				Thread t = new Thread(new ThreadStart(this.LockAllRoles));
				t.Start();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00043340 File Offset: 0x00041740
		private void ActivateAllRoles()
		{
			try
			{
				foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
				{
					DataRow dr = (DataRow)obj;
					dr["bEnable"] = 1;
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag = enumerator is IDisposable;
				if (flag)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			globalModule.gv_bChangeToolBar = true;
			this.TabControl1.SelectedIndex = 0;
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x000433DC File Offset: 0x000417DC
		private void LockAllRoles()
		{
			try
			{
				foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
				{
					DataRow dr = (DataRow)obj;
					bool flag = Operators.ConditionalCompareObjectNotEqual(dr["FK_iFunctionID"], -1, false);
					if (flag)
					{
						dr["bEnable"] = 0;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag = enumerator is IDisposable;
				if (flag)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			globalModule.gv_bChangeToolBar = true;
			this.TabControl1.SelectedIndex = 0;
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00043494 File Offset: 0x00041894
		public void DeleteFunction_Click(object sender, EventArgs e)
		{
			clsFunction sv_clsFunction = new clsFunction();
			try
			{
				string sFunctioName = this.tvwAdminSystem.SelectedNode.Text;
				TreeNode sv_oNode = this.tvwAdminSystem.SelectedNode;
				int sv_iFunctionID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
				bool flag = globalModule.gv_bCannotDeleteFunction;
				bool flag2;
				if (flag)
				{
					DataRow[] dr = globalModule.gv_dsRole.Tables[0].Select("FK_iFunctionID=" + Conversions.ToString(sv_iFunctionID));
					flag = (dr.GetLength(0) > 0);
					if (flag)
					{
						flag2 = (MessageBox.Show("Có " + Conversions.ToString(dr.GetLength(0)) + " Role đã gắn chức năng này. Bạn có muốn xem danh sách các Role gắn với chức năng này không\r\nBạn có thể vào chức năng tùy chọn-->Mục Chức năng để tùy chọn lại mục xóa chức năng", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
						if (flag2)
						{
							DataTable DT = globalModule.gv_dsRole.Tables[0].Clone();
							foreach (DataRow dr2 in dr)
							{
								DataRow dr3 = DT.NewRow();
								try
								{
									foreach (object obj in DT.Columns)
									{
										DataColumn col = (DataColumn)obj;
										dr3[col.ColumnName] = RuntimeHelpers.GetObjectValue(dr2[col.ColumnName]);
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
								DT.Rows.Add(dr3);
							}
							DT.AcceptChanges();
							new frm_ListOfRoleFunction
							{
								DV = DT.DefaultView
							}.ShowDialog();
						}
						return;
					}
				}
				flag2 = (MessageBox.Show("Bạn có muốn xóa chức năng này không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
				if (flag2)
				{
					flag = sv_clsFunction.DeleteFunction(sv_iFunctionID, this.tvwAdminSystem.SelectedNode);
					if (flag)
					{
						this.tvwRoleForUser.Nodes.Clear();
						NewLateBinding.LateCall(this.tvwRoleForUser.Nodes, null, "Add", new object[]
						{
							RuntimeHelpers.GetObjectValue(this.tvwAdminSystem.Nodes[0].Nodes[3].Clone())
						}, null, null, null, true);
						TreeView tvwRoleForUser = this.tvwRoleForUser;
						tvwRoleForUser.TopNode.ImageIndex = 5;
						tvwRoleForUser.TopNode.SelectedImageIndex = 5;
						tvwRoleForUser.ImageIndex = 7;
						tvwRoleForUser.SelectedImageIndex = 7;
						this.tvwRoleForUser.Nodes[0].Expand();
						globalModule.gv_bRoleHasChanged = true;
						MessageBox.Show("Đã xóa thành công chức năng " + sFunctioName, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x000437D4 File Offset: 0x00041BD4
		private void InsertUser_Click(object sender, EventArgs e)
		{
			InsertUser sv_oForm = new InsertUser("Thêm mới người dùng");
			try
			{
				sv_oForm.ps_iStatus = globalModule.Status.Insert;
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00043824 File Offset: 0x00041C24
		private void ClearPassword_Click(object sender, EventArgs e)
		{
			clsUser sv_oUser = new clsUser();
			try
			{
				string sv_sUID = this.tvwAdminSystem.SelectedNode.Text.ToString().Trim();
				bool flag = MessageBox.Show("Bạn có thực sự muốn xóa mật khẩu của người dùng " + sv_sUID + " không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag)
				{
					bool flag2 = sv_oUser.bChangePassword(sv_sUID, string.Empty);
					if (flag2)
					{
						Encrypt sv_oEncrypt = new Encrypt(globalModule.gv_sSymmetricAlgorithmName);
						try
						{
							foreach (object obj in globalModule.gv_dsUser.Tables[0].Rows)
							{
								DataRow dr = (DataRow)obj;
								flag2 = (Operators.CompareString(dr["PK_sUID"].ToString().ToUpper(), sv_sUID.ToUpper(), false) == 0);
								if (flag2)
								{
									dr["sPWd"] = sv_oEncrypt.Mahoa(string.Empty);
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
						globalModule.gv_dsUser.Tables[0].AcceptChanges();
						MessageBox.Show("Đã xóa mật khẩu của người dùng " + sv_sUID, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						MessageBox.Show("Lỗi xóa mật khẩu của người dùng " + sv_sUID, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x000439D8 File Offset: 0x00041DD8
		private void ClearAllPassword_Click(object sender, EventArgs e)
		{
			clsUser sv_oUser = new clsUser();
			try
			{
				bool flag = MessageBox.Show("Bạn có thực sự muốn xóa mật khẩu của tất cả các người dùng không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag)
				{
					bool flag2 = sv_oUser.bClearAllPassword(string.Empty);
					if (flag2)
					{
						MessageBox.Show("Đã xóa mật khẩu của tất cả người dùng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						MessageBox.Show("Lỗi xóa mật khẩu của người dùng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00043A68 File Offset: 0x00041E68
		private void DelegateUser_Click(object sender, EventArgs e)
		{
			string MainUser = "";
			bool flag = globalModule.gv_bCallContextMenuFromTreeView;
			if (flag)
			{
				MainUser = this.tvwAdminSystem.SelectedNode.Text.Trim();
			}
			else
			{
				MainUser = this.grdUser[this.grdUser.CurrentRowIndex, 1].ToString();
			}
			SelectUser SU = new SelectUser("Main User: " + MainUser);
			SU.CurrUserList = MainUser;
			SU.ShowDialog();
			flag = !SU.bCancel;
			checked
			{
				if (flag)
				{
					string DeletageUserList = SU.NewCurrUL;
					string[] arrUL = SU.NewCurrUL.Split(new char[]
					{
						','
					});
					clsUser sv_oclsUser = new clsUser();
					sv_oclsUser.DeleteAllDelegateOfUser(MainUser);
					int intCount = globalModule.gv_dsDelegate.Tables[0].Select("MainUser='" + MainUser + "'").GetLength(0);
					while (intCount > 0)
					{
						try
						{
							foreach (object obj in globalModule.gv_dsDelegate.Tables[0].Rows)
							{
								DataRow dr = (DataRow)obj;
								flag = (Operators.CompareString(dr["MainUser"].ToString().Trim().ToUpper(), MainUser.Trim().ToUpper(), false) == 0);
								if (flag)
								{
									intCount--;
									globalModule.gv_dsDelegate.Tables[0].Rows.Remove(dr);
									globalModule.gv_dsDelegate.Tables[0].AcceptChanges();
									break;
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
					int num = 0;
					int num2 = arrUL.Length - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						flag = (Operators.CompareString(arrUL[i].Trim(), "", false) != 0);
						if (flag)
						{
							int ID = sv_oclsUser.InsertDelegate(MainUser, arrUL[i]);
							flag = (ID != -1);
							if (flag)
							{
								DataRow dr2 = globalModule.gv_dsDelegate.Tables[0].NewRow();
								dr2["ID"] = ID;
								dr2["MainUser"] = MainUser;
								dr2["DelegateUser"] = arrUL[i];
								globalModule.gv_dsDelegate.Tables[0].Rows.Add(dr2);
								globalModule.gv_dsDelegate.Tables[0].AcceptChanges();
							}
						}
						i++;
					}
				}
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00043D30 File Offset: 0x00042130
		private void UpdateUser_Click(object sender, EventArgs e)
		{
			InsertUser sv_oForm = new InsertUser("Cập nhật người dùng");
			try
			{
				sv_oForm.ps_iStatus = globalModule.Status.Update;
				bool flag = globalModule.gv_bCallContextMenuFromTreeView;
				if (flag)
				{
					sv_oForm.ps_UserName = this.tvwAdminSystem.SelectedNode.Text.Trim();
				}
				else
				{
					sv_oForm.ps_UserName = this.grdUser[this.grdUser.CurrentRowIndex, 1].ToString();
				}
				sv_oForm.ShowDialog();
				bool sv_bSucess = sv_oForm.pb_Success;
				flag = sv_bSucess;
				if (flag)
				{
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00043DDC File Offset: 0x000421DC
		private void DeleteUser_Click(object sender, EventArgs e)
		{
			clsUser sv_oUser = new clsUser();
			try
			{
				string sv_sUID = this.tvwAdminSystem.SelectedNode.Text.ToString().Trim();
				bool flag = MessageBox.Show("Bạn có thực sự muốn xóa người dùng " + sv_sUID + " không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag)
				{
					bool flag2 = sv_oUser.bDeleteUser(sv_sUID);
					if (flag2)
					{
						MessageBox.Show("Người dùng " + sv_sUID + " đã được xóa khỏi CSDL", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						this.tvwAdminSystem.Nodes.Remove(this.tvwAdminSystem.SelectedNode);
						try
						{
							foreach (object obj in globalModule.gv_dsUser.Tables[0].Rows)
							{
								DataRow sv_oDR = (DataRow)obj;
								flag2 = Operators.ConditionalCompareObjectEqual(sv_oDR["PK_sUID"], sv_sUID, false);
								if (flag2)
								{
									globalModule.gv_dsUser.Tables[0].Rows.Remove(sv_oDR);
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
						DataRow[] arrdr = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + sv_sUID + "'");
						foreach (DataRow sv_oDR in arrdr)
						{
							DataRow sv_oDR;
							globalModule.gv_dsRolesForUsers.Tables[0].Rows.Remove(sv_oDR);
						}
						arrdr = globalModule.gv_dsGroupUser.Tables[0].Select("UserID='" + sv_sUID + "'");
						foreach (DataRow sv_oDR in arrdr)
						{
							DataRow sv_oDR;
							globalModule.gv_dsGroupUser.Tables[0].Rows.Remove(sv_oDR);
						}
						globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
						globalModule.gv_dsGroupUser.Tables[0].AcceptChanges();
						globalModule.gv_dsUser.Tables[0].AcceptChanges();
					}
					else
					{
						MessageBox.Show("Lỗi xóa User " + sv_sUID, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00044088 File Offset: 0x00042488
		private void InsertGroupUser_Click(object sender, EventArgs e)
		{
			InsertGroup sv_oForm = new InsertGroup("New Group");
			try
			{
				sv_oForm.ps_iStatus = globalModule.Status.Insert;
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x000440D8 File Offset: 0x000424D8
		private void UpdateGroupUser_Click(object sender, EventArgs e)
		{
			InsertGroup sv_oForm = new InsertGroup("Update Group");
			try
			{
				sv_oForm.ps_iStatus = globalModule.Status.Update;
				bool flag = globalModule.gv_bCallContextMenuFromTreeView;
				if (flag)
				{
					sv_oForm.ps_GroupID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
				}
				else
				{
					sv_oForm.ps_GroupID = Conversions.ToInteger(this.grdGroup["GroupID", this.grdGroup.CurrentRow.Index].Value);
				}
				sv_oForm.ShowDialog();
				bool sv_bSucess = sv_oForm.pb_Success;
				flag = sv_bSucess;
				if (flag)
				{
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000441BC File Offset: 0x000425BC
		private void DeleteGroupUser_Click(object sender, EventArgs e)
		{
			clsUser sv_oUser = new clsUser();
			try
			{
				int sv_GroupID = globalModule.getGroupID(this.tvwAdminSystem.SelectedNode);
				bool flag = sv_GroupID == -1;
				if (!flag)
				{
					flag = (MessageBox.Show("Bạn có thực sự muốn xóa nhóm người dùng " + this.tvwAdminSystem.SelectedNode.Text + " không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
					if (flag)
					{
						bool flag2 = sv_oUser.bDeleteGroup(sv_GroupID);
						if (flag2)
						{
							MessageBox.Show("Nhóm người dùng " + this.tvwAdminSystem.SelectedNode.Text + " đã được xóa khỏi CSDL", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							this.tvwAdminSystem.Nodes.Remove(this.tvwAdminSystem.SelectedNode);
							try
							{
								foreach (object obj in globalModule.gv_dsGroupUser.Tables[0].Rows)
								{
									DataRow sv_oDR = (DataRow)obj;
									flag2 = (Conversions.ToInteger(sv_oDR["GroupID"]) == sv_GroupID);
									if (flag2)
									{
										globalModule.gv_dsGroupUser.Tables[0].Rows.Remove(sv_oDR);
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
							DataRow[] arrdr = globalModule.gv_dsGroupMember.Tables[0].Select("GroupID='" + Conversions.ToString(sv_GroupID) + "'");
							foreach (DataRow sv_oDR in arrdr)
							{
								DataRow sv_oDR;
								globalModule.gv_dsGroupMember.Tables[0].Rows.Remove(sv_oDR);
							}
							arrdr = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID='" + Conversions.ToString(sv_GroupID) + "'");
							foreach (DataRow sv_oDR in arrdr)
							{
								DataRow sv_oDR;
								globalModule.gv_dsGroupRoles.Tables[0].Rows.Remove(sv_oDR);
							}
							globalModule.gv_dsGroupMember.Tables[0].AcceptChanges();
							globalModule.gv_dsGroupRoles.Tables[0].AcceptChanges();
							globalModule.gv_dsGroupUser.Tables[0].AcceptChanges();
						}
						else
						{
							MessageBox.Show("Lỗi xóa nhóm người dùng " + this.tvwAdminSystem.SelectedNode.Text, globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x000444A8 File Offset: 0x000428A8
		private void InsertSubSystemClick(object sender, EventArgs e)
		{
			InsertRole sv_oForm = new InsertRole("Thêm mới Phân hệ");
			sv_oForm.pi_Status = globalModule.Status.InsertSubSystemNode;
			sv_oForm.pi_Order = checked(this.tvwAdminSystem.SelectedNode.GetNodeCount(false) + globalModule.Status.Insert);
			sv_oForm.ShowDialog();
			string sv_sSubSystemName = sv_oForm.ps_RoleName;
			int sv_iRoleID = sv_oForm.pi_RoleID;
			bool pb_Success = sv_oForm.pb_Success;
			if (pb_Success)
			{
				globalModule.gv_bRoleHasChanged = true;
			}
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00044510 File Offset: 0x00042910
		private void InsertRole_Click(object sender, EventArgs e)
		{
			InsertRole sv_oForm = new InsertRole("Thêm mới Role");
			checked
			{
				try
				{
					int sv_iParentRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
					sv_oForm.pi_Order = this.tvwAdminSystem.SelectedNode.GetNodeCount(false) + globalModule.Status.Insert;
					sv_oForm.pi_ParentRoleID = sv_iParentRoleID;
					sv_oForm.pi_Status = globalModule.Status.Insert;
					sv_oForm.mv_bMenuLevel1 = false;
					sv_oForm.ShowDialog();
					string sv_sRoleName = sv_oForm.ps_RoleName;
					int sv_iRoleID = sv_oForm.pi_RoleID;
					bool flag = sv_oForm.pb_Success;
					if (flag)
					{
						bool sv_bHasShortCutKey = false;
						int num = 0;
						int num2 = this.CboValue.Items.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								goto IL_123;
							}
							flag = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), globalModule.IIF_VN(sv_oForm.mv_intShortCutKey), false) == 0);
							if (flag)
							{
								break;
							}
							i++;
						}
						this.CboValue.SelectedIndex = i;
						sv_bHasShortCutKey = true;
						IL_123:
						flag = !sv_bHasShortCutKey;
						if (flag)
						{
							this.CboValue.SelectedIndex = -1;
						}
						flag = (!globalModule.IIF_VN(sv_oForm.mv_sIconPath).Trim().ToUpper().Equals("UNKNOWN") & !Information.IsDBNull(sv_oForm.mv_sIconPath) & !File.Exists(globalModule.s_IsNothingOrDBNull(sv_oForm.mv_sIconPath)));
						if (flag)
						{
							this.picIcon.Image = Image.FromFile(sv_oForm.mv_sIconPath);
						}
						else
						{
							this.picIcon.Image = null;
						}
						globalModule.gv_bRoleHasChanged = true;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00044704 File Offset: 0x00042B04
		private void InsertMenuLevel1_Click(object sender, EventArgs e)
		{
			InsertRole sv_oForm = new InsertRole("Thêm mới Role");
			checked
			{
				try
				{
					int sv_iParentRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
					sv_oForm.pi_Order = this.tvwAdminSystem.SelectedNode.GetNodeCount(false) + globalModule.Status.Insert;
					sv_oForm.pi_ParentRoleID = sv_iParentRoleID;
					sv_oForm.pi_Status = globalModule.Status.Insert;
					sv_oForm.mv_bMenuLevel1 = true;
					sv_oForm.ShowDialog();
					string sv_sRoleName = sv_oForm.ps_RoleName;
					int sv_iRoleID = sv_oForm.pi_RoleID;
					bool flag = sv_oForm.pb_Success;
					if (flag)
					{
						bool sv_bHasShortCutKey = false;
						int num = 0;
						int num2 = this.CboValue.Items.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								goto IL_123;
							}
							flag = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), globalModule.IIF_VN(sv_oForm.mv_intShortCutKey), false) == 0);
							if (flag)
							{
								break;
							}
							i++;
						}
						this.CboValue.SelectedIndex = i;
						sv_bHasShortCutKey = true;
						IL_123:
						flag = !sv_bHasShortCutKey;
						if (flag)
						{
							this.CboValue.SelectedIndex = -1;
						}
						flag = (!globalModule.IIF_VN(sv_oForm.mv_sIconPath).Trim().ToUpper().Equals("UNKNOWN") & !Information.IsDBNull(sv_oForm.mv_sIconPath) & !File.Exists(globalModule.s_IsNothingOrDBNull(sv_oForm.mv_sIconPath)));
						if (flag)
						{
							this.picIcon.Image = Image.FromFile(sv_oForm.mv_sIconPath);
						}
						else
						{
							this.picIcon.Image = null;
						}
						globalModule.gv_bRoleHasChanged = true;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x000448F8 File Offset: 0x00042CF8
		private void UpdateImgPath(object sender, EventArgs e)
		{
			clsRole sv_clsRole = new clsRole();
			OpenFileDialog fileDiag = new OpenFileDialog();
			try
			{
				fileDiag.Filter = "All files|*.ico;*.bmp;*.gif;*.jpg|Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp";
				bool flag = fileDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					int sv_iParentRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
					flag = sv_clsRole.bUpdateImgPath(sv_iParentRoleID, "sImgPath", fileDiag.FileName);
					if (flag)
					{
						globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iParentRoleID))[0]["sImgPath"] = fileDiag.FileName;
						globalModule.gv_dsRole.Tables[0].AcceptChanges();
						this.picSubSystem.Image = Image.FromFile(fileDiag.FileName);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00044A14 File Offset: 0x00042E14
		private void UpdateIcon(object sender, EventArgs e)
		{
			clsRole sv_clsRole = new clsRole();
			OpenFileDialog fileDiag = new OpenFileDialog();
			try
			{
				fileDiag.Filter = "All files|*.ico;*.bmp;*.gif;*.jpg|Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp";
				bool flag = fileDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					int sv_iParentRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
					flag = sv_clsRole.bUpdateImgPath(sv_iParentRoleID, "sIConPath", fileDiag.FileName);
					if (flag)
					{
						MessageBox.Show("Cập nhật Icon cho phân hệ thành công!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00044ADC File Offset: 0x00042EDC
		private void UpdateRole_Click(object sender, EventArgs e)
		{
			InsertRole sv_oForm = new InsertRole("Cập nhật Role");
			checked
			{
				int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
				sv_oForm.pi_RoleID = sv_iRoleID;
				sv_oForm.pi_Status = globalModule.Status.Update;
				sv_oForm.mv_bMenuLevel1 = false;
				sv_oForm.ShowDialog();
				string sv_sRoleName = sv_oForm.ps_RoleName;
				bool flag = sv_oForm.pb_Success;
				if (flag)
				{
					bool sv_bHasShortCutKey = false;
					int num = 0;
					int num2 = this.CboValue.Items.Count - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							goto IL_101;
						}
						flag = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), globalModule.IIF_VN(sv_oForm.mv_intShortCutKey), false) == 0);
						if (flag)
						{
							break;
						}
						i++;
					}
					this.CboValue.SelectedIndex = i;
					sv_bHasShortCutKey = true;
					IL_101:
					flag = !sv_bHasShortCutKey;
					if (flag)
					{
						this.CboValue.SelectedIndex = -1;
					}
					flag = (!globalModule.IIF_VN(sv_oForm.mv_sIconPath).Trim().ToUpper().Equals("UNKNOWN") & !Information.IsDBNull(sv_oForm.mv_sIconPath) & File.Exists(globalModule.s_IsNothingOrDBNull(sv_oForm.mv_sIconPath)));
					if (flag)
					{
						try
						{
							this.picIcon.Image = Image.FromFile(sv_oForm.mv_sIconPath);
						}
						catch (Exception ex)
						{
						}
					}
					else
					{
						this.picIcon.Image = null;
					}
					TreeNode selectedNode = this.tvwAdminSystem.SelectedNode;
					selectedNode.Text = sv_sRoleName;
					int sv_iOldOrder = sv_oForm.mv_currOrder;
					int sv_iCurrOrder = sv_oForm.mv_iOrder;
					int sv_iMaxChild = this.tvwAdminSystem.SelectedNode.Parent.GetNodeCount(false);
					flag = (sv_iOldOrder == sv_iCurrOrder);
					if (!flag)
					{
						flag = (sv_iOldOrder > sv_iCurrOrder);
						if (flag)
						{
							int num5 = 0;
							int num6 = sv_iOldOrder - sv_iCurrOrder - 1;
							int j = num5;
							for (;;)
							{
								int num7 = j;
								int num4 = num6;
								if (num7 > num4)
								{
									break;
								}
								this.cmdUp_Click(RuntimeHelpers.GetObjectValue(sender), e);
								j++;
							}
						}
						else
						{
							int num8 = 0;
							int num9 = Math.Min(sv_iCurrOrder, sv_iMaxChild) - sv_iOldOrder - 1;
							int k = num8;
							for (;;)
							{
								int num10 = k;
								int num4 = num9;
								if (num10 > num4)
								{
									break;
								}
								this.cmdDown_Click(RuntimeHelpers.GetObjectValue(sender), e);
								k++;
							}
						}
					}
					this.UpdateAllOrder(this.tvwAdminSystem.SelectedNode.Parent.FirstNode);
					this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), e);
					globalModule.gv_bRoleHasChanged = true;
				}
			}
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x00044D90 File Offset: 0x00043190
		private void UpdateSubSystem_Click(object sender, EventArgs e)
		{
			InsertRole sv_oForm = new InsertRole("Cập nhật phân hệ");
			checked
			{
				int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
				sv_oForm.pi_RoleID = sv_iRoleID;
				sv_oForm.pi_Status = globalModule.Status.Update;
				sv_oForm.mv_bMenuLevel1 = true;
				sv_oForm.ShowDialog();
				string sv_sRoleName = sv_oForm.ps_RoleName;
				bool flag = sv_oForm.pb_Success;
				if (flag)
				{
					bool sv_bHasShortCutKey = false;
					int num = 0;
					int num2 = this.CboValue.Items.Count - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							goto IL_101;
						}
						flag = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), globalModule.IIF_VN(sv_oForm.mv_intShortCutKey), false) == 0);
						if (flag)
						{
							break;
						}
						i++;
					}
					this.CboValue.SelectedIndex = i;
					sv_bHasShortCutKey = true;
					IL_101:
					flag = !sv_bHasShortCutKey;
					if (flag)
					{
						this.CboValue.SelectedIndex = -1;
					}
					flag = (!globalModule.IIF_VN(sv_oForm.mv_sIconPath).Trim().ToUpper().Equals("UNKNOWN") & !Information.IsDBNull(sv_oForm.mv_sIconPath) & File.Exists(globalModule.s_IsNothingOrDBNull(sv_oForm.mv_sIconPath)));
					if (flag)
					{
						try
						{
							this.picIcon.Image = Image.FromFile(sv_oForm.mv_sIconPath);
						}
						catch (Exception ex)
						{
						}
					}
					else
					{
						this.picIcon.Image = null;
					}
					TreeNode selectedNode = this.tvwAdminSystem.SelectedNode;
					flag = (this.tvwAdminSystem.SelectedNode.Parent != null);
					bool flag4;
					if (flag)
					{
						bool flag2 = this.tvwAdminSystem.SelectedNode.Parent.Tag != null;
						if (flag2)
						{
							bool flag3 = Operators.ConditionalCompareObjectEqual(this.tvwAdminSystem.SelectedNode.Parent.Tag, "ROOTROLE#-2", false);
							if (flag3)
							{
								bool mv_bChangeIconPath = sv_oForm.mv_bChangeIconPath;
								if (mv_bChangeIconPath)
								{
									flag4 = globalModule.bIsValidPath(sv_oForm.mv_sIconPath);
									if (flag4)
									{
										globalModule.gv_oMainForm.tvwAdminSystem.ImageList.Images.Add(Image.FromFile(sv_oForm.mv_sIconPath));
										selectedNode.SelectedImageIndex = globalModule.gv_oMainForm.tvwAdminSystem.ImageList.Images.Count - 1;
										selectedNode.ImageIndex = globalModule.gv_oMainForm.tvwAdminSystem.ImageList.Images.Count - 1;
									}
								}
							}
						}
					}
					selectedNode.Text = sv_sRoleName;
					int sv_iOldOrder = sv_oForm.mv_currOrder;
					int sv_iCurrOrder = sv_oForm.mv_iOrder;
					int sv_iMaxChild = this.tvwAdminSystem.SelectedNode.Parent.GetNodeCount(false);
					flag4 = (sv_iOldOrder == sv_iCurrOrder);
					if (!flag4)
					{
						flag4 = (sv_iOldOrder > sv_iCurrOrder);
						if (flag4)
						{
							int num5 = 0;
							int num6 = sv_iOldOrder - sv_iCurrOrder - 1;
							int j = num5;
							for (;;)
							{
								int num7 = j;
								int num4 = num6;
								if (num7 > num4)
								{
									break;
								}
								this.cmdUp_Click(RuntimeHelpers.GetObjectValue(sender), e);
								j++;
							}
						}
						else
						{
							int num8 = 0;
							int num9 = Math.Min(sv_iCurrOrder, sv_iMaxChild) - sv_iOldOrder - 1;
							int k = num8;
							for (;;)
							{
								int num10 = k;
								int num4 = num9;
								if (num10 > num4)
								{
									break;
								}
								this.cmdDown_Click(RuntimeHelpers.GetObjectValue(sender), e);
								k++;
							}
						}
					}
					this.UpdateAllOrder(this.tvwAdminSystem.SelectedNode.Parent.FirstNode);
					this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), e);
					globalModule.gv_bRoleHasChanged = true;
				}
			}
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0004513C File Offset: 0x0004353C
		private void UpdateAllOrder(TreeNode pv_oNode)
		{
			int i = 1;
			clsRole sv_oRole = new clsRole();
			checked
			{
				try
				{
					TreeNode oNode = pv_oNode;
					do
					{
						int sv_iRoleID = Conversions.ToInteger(oNode.Tag.ToString().Substring(oNode.Tag.ToString().IndexOf("#") + 1));
						sv_oRole.UpdateOrder1(sv_iRoleID, i);
						i++;
						oNode = oNode.NextNode;
					}
					while (oNode != null);
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x000451C8 File Offset: 0x000435C8
		private void DeleteRole_Click(object sender, EventArgs e)
		{
			clsRole sv_clsRole = new clsRole();
			try
			{
				int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
				bool flag = MessageBox.Show("Bạn có muốn xóa Role này hay không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag)
				{
					this.UpdateOrderOfAllNextNodes(this.tvwAdminSystem.SelectedNode);
					sv_clsRole.DeleteRole(sv_iRoleID);
					this.tvwAdminSystem.SelectedNode.Remove();
					this.tvwRoleForUser.Nodes.Clear();
					NewLateBinding.LateCall(this.tvwRoleForUser.Nodes, null, "Add", new object[]
					{
						RuntimeHelpers.GetObjectValue(this.tvwAdminSystem.Nodes[0].Nodes[3].Clone())
					}, null, null, null, true);
					TreeView tvwRoleForUser = this.tvwRoleForUser;
					tvwRoleForUser.TopNode.ImageIndex = 5;
					tvwRoleForUser.TopNode.SelectedImageIndex = 5;
					tvwRoleForUser.ImageIndex = 7;
					tvwRoleForUser.SelectedImageIndex = 7;
					this.tvwRoleForUser.Nodes[0].Expand();
					globalModule.gv_bRoleHasChanged = true;
					MessageBox.Show("Xóa Role thành công", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00045360 File Offset: 0x00043760
		private void gotoFuntion(object sender, EventArgs e)
		{
			TreeNode sv_CurrSelectedNode = this.tvwAdminSystem.SelectedNode;
			bool sv_bFound = false;
			try
			{
				int sv_iFunctionID = Conversions.ToInteger(this.txtFunctionID.Text);
				bool flag;
				try
				{
					foreach (object obj in this.tvwAdminSystem.Nodes[0].Nodes[2].Nodes)
					{
						TreeNode Node = (TreeNode)obj;
						this.tvwAdminSystem.SelectedNode = Node;
						int FuntionID = Conversions.ToInteger(Node.Tag.ToString().Substring(checked(Node.Tag.ToString().LastIndexOf("#") + 1)));
						flag = (sv_iFunctionID == FuntionID);
						if (flag)
						{
							sv_bFound = true;
							break;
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
				flag = !sv_bFound;
				if (flag)
				{
					this.tvwAdminSystem.SelectedNode = sv_CurrSelectedNode;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00045490 File Offset: 0x00043890
		private void ms_ChooseContextMenu(TreeNode pv_oNode, string pv_sTag)
		{
			bool flag = pv_oNode.Text.Trim().Equals("-");
			if (flag)
			{
				this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRole;
			}
			else
			{
				string left = pv_sTag.ToUpper();
				flag = (Operators.CompareString(left, "ROOTGROUP", false) == 0);
				if (flag)
				{
					this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForRootGroup;
				}
				else
				{
					flag = (Operators.CompareString(left, "ROOTUSER", false) == 0);
					if (flag)
					{
						this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForRootUser;
					}
					else
					{
						flag = (Operators.CompareString(left, "LEAFUSER#", false) == 0);
						if (flag)
						{
							globalModule.gv_bCallContextMenuFromTreeView = true;
							this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafUser;
							flag = globalModule.gv_bCannotDeletePWDOfAllUIDs;
							if (flag)
							{
								this.mv_oContextMenuForLeafUser.MenuItems[4].Enabled = false;
							}
							else
							{
								this.mv_oContextMenuForLeafUser.MenuItems[4].Enabled = true;
							}
							flag = globalModule.gv_bCannotDeletePWDOfUID;
							if (flag)
							{
								this.mv_oContextMenuForLeafUser.MenuItems[3].Enabled = false;
							}
							else
							{
								this.mv_oContextMenuForLeafUser.MenuItems[3].Enabled = true;
							}
							flag = globalModule.gv_bCannotDeleteUID;
							if (flag)
							{
								this.mv_oContextMenuForLeafUser.MenuItems[1].Enabled = false;
							}
							else
							{
								this.mv_oContextMenuForLeafUser.MenuItems[1].Enabled = true;
							}
						}
						else
						{
							flag = (Operators.CompareString(left, "ROOTFUNCTION", false) == 0);
							if (flag)
							{
								this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForRootFunction;
							}
							else
							{
								flag = (Operators.CompareString(left, "ROOTROLE#-2", false) == 0);
								if (flag)
								{
									this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForRootRole;
								}
								else
								{
									flag = (Operators.CompareString(left, "ROOTPARAM", false) == 0);
									if (flag)
									{
										this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForParam;
										this.mv_oContextMenuForParam.MenuItems[0].Enabled = true;
										this.mv_oContextMenuForParam.MenuItems[1].Enabled = false;
										this.mv_oContextMenuForParam.MenuItems[2].Enabled = false;
										this.mv_oContextMenuForParam.MenuItems[3].Enabled = false;
									}
									else
									{
										flag = (Operators.CompareString(left, "NODEPARAM", false) == 0);
										if (flag)
										{
											this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForParam;
											this.mv_oContextMenuForParam.MenuItems[0].Enabled = false;
											this.mv_oContextMenuForParam.MenuItems[1].Enabled = true;
											this.mv_oContextMenuForParam.MenuItems[2].Enabled = true;
											this.mv_oContextMenuForParam.MenuItems[3].Enabled = true;
											flag = pv_oNode.ForeColor.Equals(globalModule.gv_LockedParamColor);
											if (flag)
											{
												this.mv_oContextMenuForParam.MenuItems[3].Text = "Kích hoạt tham số";
											}
											else
											{
												this.mv_oContextMenuForParam.MenuItems[3].Text = "Khóa tham số";
											}
										}
										else
										{
											flag = (Operators.CompareString(pv_sTag, "QTHT", false) == 0);
											if (!flag)
											{
												flag = pv_oNode.Parent.Text.ToUpper().Equals("ROLES");
												if (flag)
												{
													this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForMenuLevel1;
													flag = (pv_oNode.GetNodeCount(true) > 0);
													if (flag)
													{
														this.mv_oContextMenuForMenuLevel1.MenuItems[0].Enabled = false;
													}
													else
													{
														this.mv_oContextMenuForMenuLevel1.MenuItems[0].Enabled = true;
													}
												}
												else
												{
													flag = (Strings.InStr(pv_sTag.ToUpper(), "LEAFGROUP#", CompareMethod.Binary) > 0);
													if (flag)
													{
														globalModule.gv_bCallContextMenuFromTreeView = true;
														this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafGroup;
													}
													else
													{
														flag = (Strings.InStr(pv_sTag.ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0);
														if (flag)
														{
															this.grdFunction.ContextMenu = null;
															flag = (pv_oNode.GetNodeCount(true) > 0);
															if (flag)
															{
																this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRoleHasChild;
															}
															else
															{
																string sv_sFunctionAndRoleID = this.txtFunctionID.Text;
																flag = (Operators.CompareString(sv_sFunctionAndRoleID.Trim(), "Chưa gán", false) == 0 || Operators.CompareString(sv_sFunctionAndRoleID.Trim(), "", false) == 0);
																if (flag)
																{
																	sv_sFunctionAndRoleID = "-1";
																}
																flag = (Operators.CompareString(sv_sFunctionAndRoleID, "-1", false) == 0 || Operators.CompareString(sv_sFunctionAndRoleID.Trim(), "", false) == 0);
																if (flag)
																{
																	this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRoleWithoutFunction;
																}
																else
																{
																	this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRole;
																}
															}
														}
														else
														{
															flag = (Strings.InStr(pv_sTag.ToUpper(), "LEAFFUNCTIONS#", CompareMethod.Binary) > 0);
															if (flag)
															{
																globalModule.gv_bCallContextMenuFromTreeView = true;
																flag = pv_oNode.ForeColor.Equals(globalModule.gv_LockedFunctionColor);
																if (flag)
																{
																	this.mv_oContextMenuForLeafFunction.MenuItems[1].Text = "Kích hoạt chức năng";
																}
																else
																{
																	this.mv_oContextMenuForLeafFunction.MenuItems[1].Text = "Khóa chức năng";
																}
																this.grdFunction.ContextMenu = this.mv_oContextMenuForLeafFunction;
																this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafFunction;
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x00045A80 File Offset: 0x00043E80
		private void BuildMainMenu(TreeNode pv_oNode, string pv_sTag)
		{
			this.mnuMain.Items.Clear();
			bool flag = Operators.CompareString(pv_sTag, "QTHT", false) == 0;
			if (flag)
			{
				this.mnuMain.Items.AddRange(new ToolStripItem[]
				{
					this.mnuSystem,
					this.mnuUtility,
					this.mnuUpdateVersion,
					this.mnuHelp
				});
			}
			else
			{
				flag = pv_oNode.Text.Trim().Equals("-");
				if (flag)
				{
					this.mnuMain.Items.Clear();
					this.mnuRole.DropDownItems.Clear();
					this.mnuRole.DropDownItems.AddRange(new ToolStripItem[]
					{
						new ToolStripMenuItem("Cập nhật Role", null, new EventHandler(this.UpdateRole_Click)),
						new ToolStripMenuItem("Xóa Role", null, new EventHandler(this.DeleteRole_Click)),
						new ToolStripSeparator(),
						new ToolStripMenuItem("Chuyển tới chức năng", null, new EventHandler(this.gotoFuntion))
					});
					this.mnuMain.Items.AddRange(new ToolStripItem[]
					{
						this.mnuSystem,
						this.mnuGroupUser,
						this.mnuUser,
						this.mnuFunction,
						this.mnuRole,
						this.mnuParameter,
						this.mnuUtility,
						this.mnuUpdateVersion,
						this.mnuHelp
					});
					this.mnuMain.Items[1].Enabled = false;
					this.mnuMain.Items[2].Enabled = false;
					this.mnuMain.Items[3].Enabled = false;
					this.mnuMain.Items[4].Enabled = false;
					this.mnuMain.Items[5].Enabled = false;
					this.Controls.Add(this.mnuMain);
				}
				else
				{
					string left = pv_sTag.ToUpper();
					flag = (Operators.CompareString(left, "ROOTGROUP", false) == 0);
					if (flag)
					{
						this.mnuMain.Items.Clear();
						this.mnuGroupUser.DropDownItems.Clear();
						this.mnuGroupUser.DropDownItems.AddRange(new ToolStripItem[]
						{
							new ToolStripMenuItem("New Group", null, new EventHandler(this.InsertGroupUser_Click))
						});
						this.mnuMain.Items.AddRange(new ToolStripItem[]
						{
							this.mnuSystem,
							this.mnuGroupUser,
							this.mnuUser,
							this.mnuFunction,
							this.mnuRole,
							this.mnuParameter,
							this.mnuUtility,
							this.mnuUpdateVersion,
							this.mnuHelp
						});
						this.mnuMain.Items[1].Enabled = true;
						this.mnuMain.Items[2].Enabled = false;
						this.mnuMain.Items[3].Enabled = false;
						this.mnuMain.Items[4].Enabled = false;
						this.mnuMain.Items[5].Enabled = false;
						this.Controls.Add(this.mnuMain);
					}
					else
					{
						flag = (Operators.CompareString(left, "ROOTUSER", false) == 0);
						if (flag)
						{
							this.mnuMain.Items.Clear();
							this.mnuUser.DropDownItems.Clear();
							this.mnuUser.DropDownItems.AddRange(new ToolStripItem[]
							{
								new ToolStripMenuItem("Thêm mới người dùng", null, new EventHandler(this.InsertUser_Click))
							});
							this.mnuMain.Items.AddRange(new ToolStripItem[]
							{
								this.mnuSystem,
								this.mnuGroupUser,
								this.mnuUser,
								this.mnuFunction,
								this.mnuRole,
								this.mnuParameter,
								this.mnuUtility,
								this.mnuUpdateVersion,
								this.mnuHelp
							});
							this.mnuMain.Items[1].Enabled = false;
							this.mnuMain.Items[2].Enabled = true;
							this.mnuMain.Items[3].Enabled = false;
							this.mnuMain.Items[4].Enabled = false;
							this.mnuMain.Items[5].Enabled = false;
							this.Controls.Add(this.mnuMain);
						}
						else
						{
							flag = (Operators.CompareString(left, "LEAFUSER#", false) == 0);
							if (flag)
							{
								this.mnuMain.Items.Clear();
								this.mnuUser.DropDownItems.Clear();
								this.mnuUser.DropDownItems.AddRange(new ToolStripItem[]
								{
									new ToolStripMenuItem("Cập nhật người dùng", null, new EventHandler(this.UpdateUser_Click)),
									new ToolStripMenuItem("Xóa người dùng", null, new EventHandler(this.DeleteUser_Click)),
									new ToolStripSeparator(),
									new ToolStripMenuItem("Xóa mật khẩu", null, new EventHandler(this.ClearPassword_Click)),
									new ToolStripMenuItem("Clear All Users' Password", null, new EventHandler(this.ClearAllPassword_Click))
								});
								flag = globalModule.gv_bCannotDeletePWDOfAllUIDs;
								if (flag)
								{
									this.mnuUser.DropDownItems[4].Enabled = false;
								}
								flag = globalModule.gv_bCannotDeletePWDOfUID;
								if (flag)
								{
									this.mnuUser.DropDownItems[3].Enabled = false;
								}
								flag = globalModule.gv_bCannotDeleteUID;
								if (flag)
								{
									this.mnuUser.DropDownItems[1].Enabled = false;
								}
								this.mnuMain.Items.AddRange(new ToolStripItem[]
								{
									this.mnuSystem,
									this.mnuGroupUser,
									this.mnuUser,
									this.mnuFunction,
									this.mnuRole,
									this.mnuParameter,
									this.mnuUtility,
									this.mnuUpdateVersion,
									this.mnuHelp
								});
								this.mnuMain.Items[1].Enabled = false;
								this.mnuMain.Items[2].Enabled = true;
								this.mnuMain.Items[3].Enabled = false;
								this.mnuMain.Items[4].Enabled = false;
								this.mnuMain.Items[5].Enabled = false;
								this.Controls.Add(this.mnuMain);
							}
							else
							{
								flag = (Operators.CompareString(left, "ROOTFUNCTION", false) == 0);
								if (flag)
								{
									this.mnuMain.Items.Clear();
									this.mnuFunction.DropDownItems.Clear();
									this.mnuFunction.DropDownItems.AddRange(new ToolStripItem[]
									{
										new ToolStripMenuItem("Thêm chức năng", null, new EventHandler(this.InsertFunction_Click)),
										new ToolStripMenuItem("Kích hoạt tất cả các chức năng", null, new EventHandler(this.ActivateAllFunctions_Click)),
										new ToolStripSeparator(),
										new ToolStripMenuItem("Khóa tất cả các chức năng", null, new EventHandler(this.LockAllFunctions_Click))
									});
									this.mnuMain.Items.AddRange(new ToolStripItem[]
									{
										this.mnuSystem,
										this.mnuGroupUser,
										this.mnuUser,
										this.mnuFunction,
										this.mnuRole,
										this.mnuParameter,
										this.mnuUtility,
										this.mnuUpdateVersion,
										this.mnuHelp
									});
									this.mnuMain.Items[1].Enabled = false;
									this.mnuMain.Items[2].Enabled = false;
									this.mnuMain.Items[3].Enabled = true;
									this.mnuMain.Items[4].Enabled = false;
									this.mnuMain.Items[5].Enabled = false;
									this.Controls.Add(this.mnuMain);
								}
								else
								{
									flag = (Operators.CompareString(left, "ROOTROLE#-2", false) == 0);
									if (flag)
									{
										this.mnuMain.Items.Clear();
										this.mnuRole.DropDownItems.Clear();
										this.mnuRole.DropDownItems.AddRange(new ToolStripItem[]
										{
											new ToolStripMenuItem("Thêm phân hệ", null, new EventHandler(this.InsertSubSystemClick))
										});
										this.mnuMain.Items.AddRange(new ToolStripItem[]
										{
											this.mnuSystem,
											this.mnuGroupUser,
											this.mnuUser,
											this.mnuFunction,
											this.mnuRole,
											this.mnuParameter,
											this.mnuUtility,
											this.mnuUpdateVersion,
											this.mnuHelp
										});
										this.mnuMain.Items[1].Enabled = false;
										this.mnuMain.Items[2].Enabled = false;
										this.mnuMain.Items[3].Enabled = false;
										this.mnuMain.Items[4].Enabled = true;
										this.mnuMain.Items[5].Enabled = false;
										this.Controls.Add(this.mnuMain);
									}
									else
									{
										flag = (Operators.CompareString(left, "ROOTPARAM", false) == 0);
										if (flag)
										{
											this.mnuMain.Items.Clear();
											this.mnuParameter.DropDownItems.Clear();
											this.mnuParameter.DropDownItems.AddRange(new ToolStripItem[]
											{
												new ToolStripMenuItem("Thêm mới tham số", null, new EventHandler(this.InsertParam)),
												new ToolStripMenuItem("Cập nhật tham số", null, new EventHandler(this.UpdateParam)),
												new ToolStripMenuItem("Xóa tham số", null, new EventHandler(this.DeleteParam)),
												new ToolStripMenuItem("Khóa tham số", null, new EventHandler(this.ActivateStatus))
											});
											this.mnuMain.Items.AddRange(new ToolStripItem[]
											{
												this.mnuSystem,
												this.mnuGroupUser,
												this.mnuUser,
												this.mnuFunction,
												this.mnuRole,
												this.mnuParameter,
												this.mnuUtility,
												this.mnuUpdateVersion,
												this.mnuHelp
											});
											this.mnuMain.Items[1].Enabled = false;
											this.mnuMain.Items[2].Enabled = false;
											this.mnuMain.Items[3].Enabled = false;
											this.mnuMain.Items[4].Enabled = false;
											this.mnuMain.Items[5].Enabled = true;
											this.mnuParameter.DropDownItems[0].Enabled = true;
											this.mnuParameter.DropDownItems[1].Enabled = false;
											this.mnuParameter.DropDownItems[2].Enabled = false;
											this.mnuParameter.DropDownItems[3].Enabled = false;
											this.Controls.Add(this.mnuMain);
										}
										else
										{
											flag = (Operators.CompareString(left, "NODEPARAM", false) == 0);
											if (flag)
											{
												this.mnuMain.Items.Clear();
												this.mnuParameter.DropDownItems.Clear();
												flag = pv_oNode.ForeColor.Equals(globalModule.gv_LockedFunctionColor);
												if (flag)
												{
													this.mnuParameter.DropDownItems.AddRange(new ToolStripItem[]
													{
														new ToolStripMenuItem("Thêm mới tham số", null, new EventHandler(this.InsertParam)),
														new ToolStripMenuItem("Cập nhật tham số", null, new EventHandler(this.UpdateParam)),
														new ToolStripMenuItem("Xóa tham số", null, new EventHandler(this.DeleteParam)),
														new ToolStripMenuItem("Kích hoạt tham số", null, new EventHandler(this.ActivateStatus))
													});
												}
												else
												{
													this.mnuParameter.DropDownItems.AddRange(new ToolStripItem[]
													{
														new ToolStripMenuItem("Thêm mới tham số", null, new EventHandler(this.InsertParam)),
														new ToolStripMenuItem("Cập nhật tham số", null, new EventHandler(this.UpdateParam)),
														new ToolStripMenuItem("Xóa tham số", null, new EventHandler(this.DeleteParam)),
														new ToolStripMenuItem("Khóa tham số", null, new EventHandler(this.ActivateStatus))
													});
												}
												this.mnuMain.Items.AddRange(new ToolStripItem[]
												{
													this.mnuSystem,
													this.mnuGroupUser,
													this.mnuUser,
													this.mnuFunction,
													this.mnuRole,
													this.mnuParameter,
													this.mnuUtility,
													this.mnuUpdateVersion,
													this.mnuHelp
												});
												this.mnuMain.Items[1].Enabled = false;
												this.mnuMain.Items[2].Enabled = false;
												this.mnuMain.Items[3].Enabled = false;
												this.mnuMain.Items[4].Enabled = false;
												this.mnuMain.Items[4].Enabled = true;
												this.mnuParameter.DropDownItems[0].Enabled = false;
												this.mnuParameter.DropDownItems[1].Enabled = true;
												this.mnuParameter.DropDownItems[2].Enabled = true;
												this.mnuParameter.DropDownItems[3].Enabled = true;
												this.Controls.Add(this.mnuMain);
											}
											else
											{
												flag = pv_oNode.Parent.Text.ToUpper().Equals("MENU");
												if (flag)
												{
													this.mnuMain.Items.Clear();
													this.mnuRole.DropDownItems.Clear();
													this.mnuRole.DropDownItems.AddRange(new ToolStripItem[]
													{
														new ToolStripMenuItem("Thêm Menu cấp 1", null, new EventHandler(this.InsertRole_Click)),
														new ToolStripMenuItem("Chọn ảnh nền cho phân hệ", null, new EventHandler(this.UpdateImgPath))
													});
													this.mnuMain.Items.AddRange(new ToolStripItem[]
													{
														this.mnuSystem,
														this.mnuGroupUser,
														this.mnuUser,
														this.mnuFunction,
														this.mnuRole,
														this.mnuParameter,
														this.mnuUtility,
														this.mnuUpdateVersion,
														this.mnuHelp
													});
													this.mnuMain.Items[1].Enabled = false;
													this.mnuMain.Items[2].Enabled = false;
													this.mnuMain.Items[3].Enabled = false;
													this.mnuMain.Items[4].Enabled = true;
													this.mnuMain.Items[5].Enabled = false;
													this.Controls.Add(this.mnuMain);
												}
												else
												{
													flag = (Strings.InStr(pv_sTag.ToUpper(), "LEAFGROUP#", CompareMethod.Binary) > 0);
													if (flag)
													{
														this.mnuMain.Items.Clear();
														this.mnuGroupUser.DropDownItems.Clear();
														this.mnuGroupUser.DropDownItems.AddRange(new ToolStripItem[]
														{
															new ToolStripMenuItem("Update Groups", null, new EventHandler(this.UpdateGroupUser_Click)),
															new ToolStripMenuItem("Delete Group", null, new EventHandler(this.DeleteGroupUser_Click))
														});
														this.mnuMain.Items.AddRange(new ToolStripItem[]
														{
															this.mnuSystem,
															this.mnuGroupUser,
															this.mnuUser,
															this.mnuFunction,
															this.mnuRole,
															this.mnuParameter,
															this.mnuUtility,
															this.mnuUpdateVersion,
															this.mnuHelp
														});
														this.mnuMain.Items[1].Enabled = true;
														this.mnuMain.Items[2].Enabled = false;
														this.mnuMain.Items[3].Enabled = false;
														this.mnuMain.Items[4].Enabled = false;
														this.mnuMain.Items[5].Enabled = false;
														this.Controls.Add(this.mnuMain);
													}
													else
													{
														flag = (Strings.InStr(pv_sTag.ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0);
														if (flag)
														{
															bool flag2 = pv_oNode.GetNodeCount(true) > 0;
															if (flag2)
															{
																this.mnuMain.Items.Clear();
																this.mnuRole.DropDownItems.Clear();
																this.mnuRole.DropDownItems.AddRange(new ToolStripItem[]
																{
																	new ToolStripMenuItem("Thêm mới Role", null, new EventHandler(this.InsertRole_Click)),
																	new ToolStripMenuItem("Cập nhật Role", null, new EventHandler(this.UpdateRole_Click))
																});
																this.mnuMain.Items.AddRange(new ToolStripItem[]
																{
																	this.mnuSystem,
																	this.mnuGroupUser,
																	this.mnuUser,
																	this.mnuFunction,
																	this.mnuRole,
																	this.mnuParameter,
																	this.mnuUtility,
																	this.mnuUpdateVersion,
																	this.mnuHelp
																});
																this.mnuMain.Items[1].Enabled = false;
																this.mnuMain.Items[2].Enabled = false;
																this.mnuMain.Items[3].Enabled = false;
																this.mnuMain.Items[4].Enabled = true;
																this.mnuMain.Items[5].Enabled = false;
																this.Controls.Add(this.mnuMain);
															}
															else
															{
																string sv_sFunctionAndRoleID = this.txtFunctionID.Text;
																flag2 = (Operators.CompareString(sv_sFunctionAndRoleID.Trim(), "Chưa gán", false) == 0 || Operators.CompareString(sv_sFunctionAndRoleID.Trim(), "", false) == 0);
																if (flag2)
																{
																	sv_sFunctionAndRoleID = "-1";
																}
																flag2 = (Operators.CompareString(sv_sFunctionAndRoleID, "-1", false) == 0 || Operators.CompareString(sv_sFunctionAndRoleID.Trim(), "", false) == 0);
																if (flag2)
																{
																	this.mnuMain.Items.Clear();
																	this.mnuRole.DropDownItems.Clear();
																	this.mnuRole.DropDownItems.AddRange(new ToolStripItem[]
																	{
																		new ToolStripMenuItem("Thêm mới Role", null, new EventHandler(this.InsertRole_Click)),
																		new ToolStripMenuItem("Cập nhật Role", null, new EventHandler(this.UpdateRole_Click)),
																		new ToolStripSeparator(),
																		new ToolStripMenuItem("Xóa Role", null, new EventHandler(this.DeleteRole_Click))
																	});
																	this.mnuMain.Items.AddRange(new ToolStripItem[]
																	{
																		this.mnuSystem,
																		this.mnuGroupUser,
																		this.mnuUser,
																		this.mnuFunction,
																		this.mnuRole,
																		this.mnuParameter,
																		this.mnuUtility,
																		this.mnuUpdateVersion,
																		this.mnuHelp
																	});
																	this.mnuMain.Items[1].Enabled = false;
																	this.mnuMain.Items[2].Enabled = false;
																	this.mnuMain.Items[3].Enabled = false;
																	this.mnuMain.Items[4].Enabled = true;
																	this.mnuMain.Items[5].Enabled = false;
																	this.Controls.Add(this.mnuMain);
																}
																else
																{
																	this.mnuMain.Items.Clear();
																	this.mnuRole.DropDownItems.Clear();
																	this.mnuRole.DropDownItems.AddRange(new ToolStripItem[]
																	{
																		new ToolStripMenuItem("Cập nhật Role", null, new EventHandler(this.UpdateRole_Click)),
																		new ToolStripMenuItem("Xóa Role", null, new EventHandler(this.DeleteRole_Click)),
																		new ToolStripSeparator(),
																		new ToolStripMenuItem("Chuyển tới chức năng", null, new EventHandler(this.gotoFuntion))
																	});
																	this.mnuMain.Items.AddRange(new ToolStripItem[]
																	{
																		this.mnuSystem,
																		this.mnuGroupUser,
																		this.mnuUser,
																		this.mnuFunction,
																		this.mnuRole,
																		this.mnuParameter,
																		this.mnuUtility,
																		this.mnuUpdateVersion,
																		this.mnuHelp
																	});
																	this.mnuMain.Items[1].Enabled = false;
																	this.mnuMain.Items[2].Enabled = false;
																	this.mnuMain.Items[3].Enabled = false;
																	this.mnuMain.Items[4].Enabled = true;
																	this.mnuMain.Items[5].Enabled = false;
																	this.Controls.Add(this.mnuMain);
																}
															}
														}
														else
														{
															bool flag2 = Strings.InStr(pv_sTag.ToUpper(), "LEAFFUNCTIONS#", CompareMethod.Binary) > 0;
															if (flag2)
															{
																globalModule.gv_bCallContextMenuFromTreeView = true;
																flag2 = pv_oNode.ForeColor.Equals(globalModule.gv_LockedFunctionColor);
																if (flag2)
																{
																	this.mv_oContextMenuForLeafFunction.MenuItems[1].Text = "Kích hoạt chức năng";
																}
																else
																{
																	this.mv_oContextMenuForLeafFunction.MenuItems[1].Text = "Khóa chức năng";
																}
																this.mnuMain.Items.Clear();
																this.mnuFunction.DropDownItems.Clear();
																this.mnuFunction.DropDownItems.AddRange(new ToolStripItem[]
																{
																	new ToolStripMenuItem("Cập nhật chức năng", null, new EventHandler(this.UpdateFunction_Click)),
																	new ToolStripMenuItem("Khóa chức năng", null, new EventHandler(this.LockFunction_Click)),
																	new ToolStripSeparator(),
																	new ToolStripMenuItem("Xóa chức năng", null, new EventHandler(this.DeleteRole_Click))
																});
																flag2 = pv_oNode.ForeColor.Equals(globalModule.gv_LockedFunctionColor);
																if (flag2)
																{
																	this.mnuFunction.DropDownItems[1].Text = "Kích hoạt chức năng";
																}
																else
																{
																	this.mnuFunction.DropDownItems[1].Text = "Khóa chức năng";
																}
																this.mnuMain.Items.AddRange(new ToolStripItem[]
																{
																	this.mnuSystem,
																	this.mnuGroupUser,
																	this.mnuUser,
																	this.mnuFunction,
																	this.mnuRole,
																	this.mnuParameter,
																	this.mnuUtility,
																	this.mnuUpdateVersion,
																	this.mnuHelp
																});
																this.mnuMain.Items[1].Enabled = false;
																this.mnuMain.Items[2].Enabled = false;
																this.mnuMain.Items[3].Enabled = true;
																this.mnuMain.Items[4].Enabled = false;
																this.mnuMain.Items[5].Enabled = false;
																this.Controls.Add(this.mnuMain);
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x00047550 File Offset: 0x00045950
		private void tvwFunction_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				bool flag = !this.mv_bLoading;
				if (flag)
				{
					bool flag2 = this.tvwAdminSystem.SelectedNode != this.tvwAdminSystem.GetNodeAt(e.X, e.Y);
					if (flag2)
					{
						this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.GetNodeAt(e.X, e.Y);
					}
					this.tvwAdminSystem.ContextMenu = null;
					flag2 = (this.mf_iGetLevelNode(this.tvwAdminSystem.SelectedNode) <= globalModule.gv_intRoleLevel);
					if (flag2)
					{
						this.ms_ChooseContextMenu(this.tvwAdminSystem.SelectedNode, Conversions.ToString(this.tvwAdminSystem.SelectedNode.Tag));
						flag2 = (this.tvwAdminSystem.SelectedNode != this.tvwAdminSystem.TopNode);
						if (flag2)
						{
							this.mv_oNode = this.tvwAdminSystem.SelectedNode;
						}
					}
					else
					{
						this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRole;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x00047680 File Offset: 0x00045A80
		private void tvwAdminSystem_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool flag = !this.mv_bLoading;
				if (flag)
				{
					bool flag2 = Strings.InStr(Conversions.ToString(NewLateBinding.LateGet(this.tvwAdminSystem.SelectedNode.Tag, null, "ToUpper", new object[0], null, null, null)), "LEAFFUNCTIONS#", CompareMethod.Binary) > 0;
					if (flag2)
					{
						this.UpdateFunction_Click(RuntimeHelpers.GetObjectValue(sender), e);
					}
					else
					{
						flag2 = (Strings.InStr(Conversions.ToString(NewLateBinding.LateGet(this.tvwAdminSystem.SelectedNode.Tag, null, "ToUpper", new object[0], null, null, null)), "LEAFGROUP#", CompareMethod.Binary) > 0);
						if (flag2)
						{
							this.UpdateGroupUser_Click(RuntimeHelpers.GetObjectValue(sender), e);
						}
						else
						{
							flag2 = (Strings.InStr(Conversions.ToString(NewLateBinding.LateGet(this.tvwAdminSystem.SelectedNode.Tag, null, "ToUpper", new object[0], null, null, null)), "LEAFUSER#", CompareMethod.Binary) > 0);
							if (flag2)
							{
								this.UpdateUser_Click(RuntimeHelpers.GetObjectValue(sender), e);
							}
							else
							{
								flag2 = (Strings.InStr(Conversions.ToString(NewLateBinding.LateGet(this.tvwAdminSystem.SelectedNode.Tag, null, "ToUpper", new object[0], null, null, null)), "NODEPARAM", CompareMethod.Binary) > 0);
								if (flag2)
								{
									this.UpdateParam(RuntimeHelpers.GetObjectValue(sender), e);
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

		// Token: 0x06000703 RID: 1795 RVA: 0x00047800 File Offset: 0x00045C00
		private void tvwAdminSystem_AfterSelect(object sender, TreeViewEventArgs e)
		{
			try
			{
				bool flag = !this.mv_bLoading;
				if (flag)
				{
					globalModule.gv_oNode = (TreeNode)this.tvwAdminSystem.Nodes[0].Nodes[3].Clone();
					this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
					this.BuildMainMenu(this.tvwAdminSystem.SelectedNode, Conversions.ToString(this.tvwAdminSystem.SelectedNode.Tag));
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x000478A4 File Offset: 0x00045CA4
		private void tvwAdminSystem_Click(object sender, EventArgs e)
		{
			bool flag = !this.mv_bLoading;
			checked
			{
				if (flag)
				{
					string left = this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper();
					bool flag2 = Operators.CompareString(left, "QTHT", false) == 0;
					if (flag2)
					{
						this.label5.Visible = true;
						this.label5.Dock = DockStyle.Fill;
						this.label5.BringToFront();
						this.grbSubSystemInfor.Visible = false;
						this.grbRoleInfor.Visible = false;
						globalModule.gv_intCurrRoleID = 0;
						flag2 = !this.mv_bLoading;
						if (flag2)
						{
							flag = !this.mv_bLoading;
							if (flag)
							{
								this.StatusBar1.Panels[2].Text = " Bạn đang chọn Quản trị hệ thống";
							}
						}
					}
					else
					{
						flag2 = (Operators.CompareString(left, "ROOTGROUP", false) == 0);
						if (flag2)
						{
							globalModule.gv_bCanUpdateByDblClickOnGrid = true;
							flag2 = !this.pnl.Controls.Contains(this.grdGroup);
							if (flag2)
							{
								this.pnl.Controls.Add(this.grdGroup);
							}
							globalModule.gv_dsGroupUser.Tables[0].DefaultView.RowFilter = "1=1";
							this.VisibleWhenClickGroupUser();
							flag2 = !this.mv_bLoading;
							if (flag2)
							{
								flag = !this.mv_bLoading;
								if (flag)
								{
									this.StatusBar1.Panels[2].Text = " Bạn đang chọn Node Nhóm người dùng ";
								}
							}
							globalModule.gv_intCurrRoleID = 0;
						}
						else
						{
							flag2 = (Operators.CompareString(left, "ROOTUSER", false) == 0);
							if (flag2)
							{
								globalModule.gv_bCanUpdateByDblClickOnGrid = true;
								flag2 = !this.pnl.Controls.Contains(this.grdUser);
								if (flag2)
								{
									this.pnl.Controls.Add(this.grdUser);
								}
								globalModule.gv_dsUser.Tables[0].DefaultView.RowFilter = "1=1";
								this.VisibleWhenClickUser();
								flag2 = !this.mv_bLoading;
								if (flag2)
								{
									flag = !this.mv_bLoading;
									if (flag)
									{
										this.StatusBar1.Panels[2].Text = " Bạn đang chọn Node Users ";
									}
								}
								this.tbrAdminSystem.Buttons[5].Enabled = false;
								this.tbrAdminSystem.Buttons[6].Enabled = false;
								globalModule.gv_intCurrRoleID = 0;
							}
							else
							{
								flag2 = (Operators.CompareString(left, "ROOTFUNCTION", false) == 0);
								if (flag2)
								{
									globalModule.gv_bCanUpdateByDblClickOnGrid = true;
									flag2 = !this.pnl.Controls.Contains(this.grdFunction);
									if (flag2)
									{
										this.pnl.Controls.Add(this.grdFunction);
									}
									this.WhichIsVisibleNow(this.grdFunction, null);
									flag2 = !this.mv_bLoading;
									if (flag2)
									{
										this.StatusBar1.Panels[2].Text = " Bạn đang chọn Node Functions ";
									}
									this.tbrAdminSystem.Buttons[5].Enabled = false;
									this.tbrAdminSystem.Buttons[6].Enabled = false;
									globalModule.gv_intCurrRoleID = 0;
								}
								else
								{
									flag2 = (Operators.CompareString(left, "ROOTROLE#-2", false) == 0);
									if (flag2)
									{
										this.VisibleWhenClickRole(this.tvwAdminSystem.SelectedNode);
										flag2 = !this.mv_bLoading;
										if (flag2)
										{
											this.StatusBar1.Panels[2].Text = " Bạn đang chọn Node Roles ";
										}
										this.tbrAdminSystem.Buttons[5].Enabled = false;
										this.tbrAdminSystem.Buttons[6].Enabled = false;
										globalModule.gv_intCurrRoleID = 0;
									}
									else
									{
										flag2 = (Operators.CompareString(left, "ROOTPARAM", false) == 0);
										if (flag2)
										{
											this.VisibleWhenClickParam();
											flag2 = !this.mv_bLoading;
											if (flag2)
											{
												this.StatusBar1.Panels[2].Text = " Bạn đang chọn Node Parameters ";
											}
											this.tbrAdminSystem.Buttons[5].Enabled = false;
											this.tbrAdminSystem.Buttons[6].Enabled = false;
											globalModule.gv_intCurrRoleID = 0;
										}
										else
										{
											flag2 = (Operators.CompareString(left, "NODEPARAM", false) == 0);
											if (flag2)
											{
												this.VisibleWhenClickParam();
												flag2 = !this.mv_bLoading;
												if (flag2)
												{
													this.StatusBar1.Panels[2].Text = " Bạn đang chọn Tham số:" + this.tvwAdminSystem.SelectedNode.Text;
												}
												this.tbrAdminSystem.Buttons[5].Enabled = false;
												this.tbrAdminSystem.Buttons[6].Enabled = false;
												globalModule.gv_intCurrRoleID = 0;
											}
											else
											{
												flag2 = this.tvwAdminSystem.SelectedNode.Text.Trim().Equals("-");
												if (flag2)
												{
													this.cmdGetFunctionForRole.Enabled = false;
													this.cmdDelFunctionForRole.Enabled = false;
													globalModule.gv_intCurrRoleID = 0;
													this.lblRoleName.Text = "DẤU PHÂN CÁCH GIỮA CÁC MENU ITEMS";
													flag2 = !this.mv_bLoading;
													if (flag2)
													{
														this.StatusBar1.Panels[2].Text = " Bạn đang chọn Role phân cách(Seperator) ";
													}
													this.lblFunctionName.Text = "";
													this.lblDLLName.Text = "";
													this.lblFormName.Text = "";
													this.ModifyToolBarButton();
												}
												else
												{
													this.cmdGetFunctionForRole.Enabled = true;
													flag2 = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0);
													if (flag2)
													{
														int iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
														flag2 = (globalModule.gv_intCurrRoleID != iRoleID);
														if (flag2)
														{
															globalModule.gv_bCanUpdateByDblClickOnGrid = false;
															flag2 = (this.tvwAdminSystem.SelectedNode.GetNodeCount(true) > 0 | this.tvwAdminSystem.SelectedNode.Parent.Tag.ToString().Trim().Equals("ROOTROLE#-2"));
															if (flag2)
															{
																this.VisibleWhenClickRole(this.tvwAdminSystem.SelectedNode);
															}
															else
															{
																this.VisibleWhenNodeHasNoChild();
															}
															flag2 = !this.mv_bLoading;
															if (flag2)
															{
																this.StatusBar1.Panels[2].Text = " Bạn đang chọn Role " + this.tvwAdminSystem.SelectedNode.Text;
															}
														}
														flag2 = (Operators.CompareString(this.txtFunctionID.Text, "-1", false) == 0);
														if (flag2)
														{
															this.cmdDelFunctionForRole.Enabled = false;
															this.cmdGetFunctionForRole.Enabled = true;
														}
														else
														{
															this.cmdDelFunctionForRole.Enabled = true;
															this.cmdGetFunctionForRole.Enabled = true;
														}
														flag2 = (this.grdFunction.VisibleRowCount > 0);
														if (!flag2)
														{
															this.cmdDelFunctionForRole.Enabled = false;
															this.cmdGetFunctionForRole.Enabled = false;
														}
														flag2 = (this.tvwAdminSystem.SelectedNode.Parent.Text.ToUpper().Equals("ROLES") | this.tvwAdminSystem.SelectedNode.Parent.Parent.Text.ToUpper().Equals("ROLES"));
														if (flag2)
														{
															this.cmdDelFunctionForRole.Enabled = false;
															this.cmdGetFunctionForRole.Enabled = false;
														}
													}
													else
													{
														flag2 = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFFUNCTIONS#", CompareMethod.Binary) > 0);
														if (flag2)
														{
															globalModule.gv_intCurrRoleID = 0;
															globalModule.gv_bCanUpdateByDblClickOnGrid = true;
															this.WhichIsVisibleNow(this.grdFunction, null);
															flag2 = !this.mv_bLoading;
															if (flag2)
															{
																this.StatusBar1.Panels[2].Text = " Bạn đang chọn Chức năng " + this.tvwAdminSystem.SelectedNode.Text;
															}
															this.tbrAdminSystem.Buttons[5].Enabled = false;
															this.tbrAdminSystem.Buttons[6].Enabled = false;
														}
														else
														{
															flag2 = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFGROUP#", CompareMethod.Binary) > 0);
															if (flag2)
															{
																globalModule.gv_dsGroupUser.Tables[0].DefaultView.RowFilter = "GroupID<>" + Conversions.ToString(Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1))) + "";
																globalModule.gv_intCurrRoleID = 0;
																globalModule.gv_bCanUpdateByDblClickOnGrid = false;
																this.VisibleWhenClickLeafGroup(Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)), this.tvwAdminSystem.SelectedNode.Text.Trim());
																flag2 = !this.mv_bLoading;
																if (flag2)
																{
																	this.StatusBar1.Panels[2].Text = " Bạn đang chọn nhóm người dùng: " + this.tvwAdminSystem.SelectedNode.Text;
																}
																this.tbrAdminSystem.Buttons[5].Enabled = false;
																this.tbrAdminSystem.Buttons[6].Enabled = false;
															}
															else
															{
																flag2 = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFUSER#", CompareMethod.Binary) > 0);
																if (flag2)
																{
																	globalModule.gv_dsUser.Tables[0].DefaultView.RowFilter = "PK_sUID<>'" + this.tvwAdminSystem.SelectedNode.Text.Trim() + "'";
																	globalModule.gv_intCurrRoleID = 0;
																	globalModule.gv_bCanUpdateByDblClickOnGrid = false;
																	this.VisibleWhenClickLeafUser(this.tvwAdminSystem.SelectedNode.Text.Trim());
																	flag2 = !this.mv_bLoading;
																	if (flag2)
																	{
																		this.StatusBar1.Panels[2].Text = " Bạn đang chọn User " + this.tvwAdminSystem.SelectedNode.Text;
																	}
																	this.tbrAdminSystem.Buttons[5].Enabled = false;
																	this.tbrAdminSystem.Buttons[6].Enabled = false;
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x000483BC File Offset: 0x000467BC
		private void ModifyToolBarButton()
		{
			bool flag = this.tvwAdminSystem.SelectedNode.PrevNode != null & this.tvwAdminSystem.SelectedNode.NextNode == null;
			if (flag)
			{
				this.tbrAdminSystem.Buttons[5].Enabled = true;
				this.tbrAdminSystem.Buttons[6].Enabled = false;
			}
			flag = (this.tvwAdminSystem.SelectedNode.PrevNode == null & this.tvwAdminSystem.SelectedNode.NextNode != null);
			if (flag)
			{
				this.tbrAdminSystem.Buttons[5].Enabled = false;
				this.tbrAdminSystem.Buttons[6].Enabled = true;
			}
			flag = (this.tvwAdminSystem.SelectedNode.PrevNode != null & this.tvwAdminSystem.SelectedNode.NextNode != null);
			if (flag)
			{
				this.tbrAdminSystem.Buttons[5].Enabled = true;
				this.tbrAdminSystem.Buttons[6].Enabled = true;
			}
			flag = (this.tvwAdminSystem.SelectedNode.PrevNode == null & this.tvwAdminSystem.SelectedNode.NextNode == null);
			if (flag)
			{
				this.tbrAdminSystem.Buttons[5].Enabled = false;
				this.tbrAdminSystem.Buttons[6].Enabled = false;
			}
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x00048548 File Offset: 0x00046948
		private void VisibleWhenClickLeafUser(string pv_sUID)
		{
			try
			{
				this.mv_sUID = pv_sUID;
				bool flag = globalModule.gv_bRoleHasChanged & this.tvwRoleForUser.GetNodeCount(false) > 0;
				if (flag)
				{
					this.tvwRoleForUser.Nodes.Clear();
					NewLateBinding.LateCall(this.tvwRoleForUser.Nodes, null, "Add", new object[]
					{
						RuntimeHelpers.GetObjectValue(this.tvwAdminSystem.Nodes[0].Nodes[3].Clone())
					}, null, null, null, true);
				}
				else
				{
					flag = (!globalModule.gv_bRoleHasChanged & this.tvwRoleForUser.GetNodeCount(false) == 0);
					if (flag)
					{
						this.tvwRoleForUser.Nodes.Clear();
						NewLateBinding.LateCall(this.tvwRoleForUser.Nodes, null, "Add", new object[]
						{
							RuntimeHelpers.GetObjectValue(this.tvwAdminSystem.Nodes[0].Nodes[3].Clone())
						}, null, null, null, true);
					}
				}
				globalModule.gv_bRoleHasChanged = false;
				TreeView tvwRoleForUser = this.tvwRoleForUser;
				tvwRoleForUser.TopNode.ImageIndex = 5;
				tvwRoleForUser.TopNode.SelectedImageIndex = 5;
				tvwRoleForUser.ImageIndex = 7;
				tvwRoleForUser.SelectedImageIndex = 7;
				this.tvwRoleForUser.SelectedNode = this.tvwRoleForUser.Nodes[0];
				this.tvwRoleForUser.Nodes[0].Expand();
				try
				{
					DataRow[] sv_oDRRolesForUsers = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iParentRoleID,iRoleID,iOrder");
					this.mv_oDTRolesForUser = globalModule.gv_dsRolesForUsers.Tables[0].Clone();
					this.mv_oDTRolesForUser.Rows.Clear();
					foreach (DataRow sv_oDR in sv_oDRRolesForUsers)
					{
						this.mv_oDTRolesForUser.ImportRow(sv_oDR);
					}
					DataGrid grdRolesForUsers = this.grdRolesForUsers;
					grdRolesForUsers.TableStyles[0].MappingName = "Sys_RFU";
					grdRolesForUsers.DataSource = this.mv_oDTRolesForUser.DefaultView;
					grdRolesForUsers.CaptionText = "Người dùng " + this.mv_sUID + " - Tổng số quyền được cấp: " + Conversions.ToString(this.mv_oDTRolesForUser.Rows.Count);
					this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
					this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
					this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
				}
				catch (Exception ex)
				{
				}
				try
				{
					foreach (object obj in this.pnl.Controls)
					{
						Control sv_oCtr = (Control)obj;
						flag = (sv_oCtr != null);
						if (flag)
						{
							bool flag2 = sv_oCtr.Equals(this.pnl1);
							if (flag2)
							{
								sv_oCtr.Visible = true;
								sv_oCtr.Dock = DockStyle.Fill;
								flag2 = !this.TabCtr.TabPages[1].Controls.Contains(this.grdUser);
								if (flag2)
								{
									this.TabCtr.TabPages[1].Controls.Add(this.grdUser);
								}
								DataGrid grdUser = this.grdUser;
								grdUser.Visible = true;
								grdUser.Dock = DockStyle.Fill;
							}
							else
							{
								sv_oCtr.Visible = false;
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag2 = enumerator is IDisposable;
					if (flag2)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				clsUser sv_oUser = new clsUser();
				this.chkAllRole.Checked = (sv_oUser.iGetSecurityLevel(this.mv_sUID) != 0);
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x00048998 File Offset: 0x00046D98
		private void VisibleWhenClickLeafGroup(int pv_GroupID, string groupName)
		{
			try
			{
				this.mv_GroupID = pv_GroupID;
				this.mv_GroupName = groupName;
				bool flag = globalModule.gv_bRoleHasChanged & this.tvwRolesForGroup.GetNodeCount(false) > 0;
				if (flag)
				{
					this.tvwRolesForGroup.Nodes.Clear();
					NewLateBinding.LateCall(this.tvwRolesForGroup.Nodes, null, "Add", new object[]
					{
						RuntimeHelpers.GetObjectValue(this.tvwAdminSystem.Nodes[0].Nodes[3].Clone())
					}, null, null, null, true);
				}
				else
				{
					flag = (!globalModule.gv_bRoleHasChanged & this.tvwRolesForGroup.GetNodeCount(false) == 0);
					if (flag)
					{
						this.tvwRolesForGroup.Nodes.Clear();
						NewLateBinding.LateCall(this.tvwRolesForGroup.Nodes, null, "Add", new object[]
						{
							RuntimeHelpers.GetObjectValue(this.tvwAdminSystem.Nodes[0].Nodes[3].Clone())
						}, null, null, null, true);
					}
				}
				globalModule.gv_bRoleHasChanged = false;
				TreeView tvwRolesForGroup = this.tvwRolesForGroup;
				tvwRolesForGroup.TopNode.ImageIndex = 5;
				tvwRolesForGroup.TopNode.SelectedImageIndex = 5;
				tvwRolesForGroup.ImageIndex = 7;
				tvwRolesForGroup.SelectedImageIndex = 7;
				this.tvwRolesForGroup.SelectedNode = this.tvwRolesForGroup.Nodes[0];
				this.tvwRolesForGroup.Nodes[0].Expand();
				try
				{
					DataRow[] sv_oDRRolesForGroups = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iParentRoleID,iRoleID,iOrder");
					this.mv_oDTRolesForGroup = globalModule.gv_dsGroupRoles.Tables[0].Clone();
					this.mv_oDTRolesForGroup.Rows.Clear();
					foreach (DataRow sv_oDR in sv_oDRRolesForGroups)
					{
						this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
					}
					DataGridView grdRoleForGroup = this.grdRoleForGroup;
					grdRoleForGroup.AutoGenerateColumns = false;
					grdRoleForGroup.DataSource = this.mv_oDTRolesForGroup.DefaultView;
					this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
					this.mv_oDTRolesForGroup.DefaultView.AllowDelete = false;
					this.mv_oDTRolesForGroup.DefaultView.AllowEdit = false;
				}
				catch (Exception ex)
				{
				}
				try
				{
					foreach (object obj in this.pnl.Controls)
					{
						Control sv_oCtr = (Control)obj;
						flag = (sv_oCtr != null);
						if (flag)
						{
							bool flag2 = sv_oCtr.Equals(this.pnlGroupUser);
							if (flag2)
							{
								sv_oCtr.Visible = true;
								sv_oCtr.Dock = DockStyle.Fill;
								flag2 = !this.TabPage4.Controls.Contains(this.grdGroup);
								if (flag2)
								{
									this.TabPage4.Controls.Add(this.grdGroup);
								}
								DataGridView grdGroup = this.grdGroup;
								grdGroup.Visible = true;
								grdGroup.Dock = DockStyle.Fill;
							}
							else
							{
								sv_oCtr.Visible = false;
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag2 = enumerator is IDisposable;
					if (flag2)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				clsUser sv_oUser = new clsUser();
				this.chkIsAdmin.Checked = (sv_oUser.iGetSecurityLevelOfGroup(this.mv_GroupID) != 0);
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x00048D98 File Offset: 0x00047198
		private void VisibleWhenClickParam()
		{
			try
			{
				DataGrid grdParamList = this.grdParamList;
				grdParamList.TableStyles[0].MappingName = "Sys_Params";
				grdParamList.DataSource = globalModule.gv_dsParam.Tables[0].DefaultView;
				grdParamList.CaptionText = "Tổng số " + Conversions.ToString(globalModule.gv_dsParam.Tables[0].Rows.Count) + " tham số";
				globalModule.gv_dsParam.Tables[0].DefaultView.AllowNew = false;
				this.WhichIsVisibleNow(this.grdParamList, null);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x00048E68 File Offset: 0x00047268
		private void VisibleWhenClickGroupUser()
		{
			try
			{
				DataGridView grdGroup = this.grdGroup;
				grdGroup.AutoGenerateColumns = false;
				grdGroup.DataSource = globalModule.gv_dsGroupUser.Tables[0].DefaultView;
				globalModule.gv_dsGroupUser.Tables[0].DefaultView.AllowNew = false;
				this.WhichIsVisibleNow(this.grdGroup, null);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x00048EF4 File Offset: 0x000472F4
		private void VisibleWhenClickUser()
		{
			try
			{
				DataGrid grdUser = this.grdUser;
				grdUser.TableStyles[0].MappingName = "Sys_USERS";
				grdUser.DataSource = globalModule.gv_dsUser.Tables[0].DefaultView;
				grdUser.CaptionText = "Tổng số " + Conversions.ToString(globalModule.gv_dsUser.Tables[0].Rows.Count) + " người dùng";
				globalModule.gv_dsUser.Tables[0].DefaultView.AllowNew = false;
				this.WhichIsVisibleNow(this.grdUser, null);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x00048FC4 File Offset: 0x000473C4
		private void VisibleWhenClickRole(TreeNode pv_oNode)
		{
			checked
			{
				try
				{
					bool flag = pv_oNode.GetNodeCount(true) > 0;
					if (flag)
					{
						DataRow[] sv_oDR = globalModule.gv_dsRole.Tables[0].Select("iParentRole=" + Conversions.ToString(Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1))));
						DataTable sv_oDT = globalModule.gv_dsRole.Tables[0].Clone();
						foreach (DataRow sv_oDRElement in sv_oDR)
						{
							sv_oDT.ImportRow(sv_oDRElement);
						}
						DataGrid grdChildRole = this.grdChildRole;
						grdChildRole.CaptionText = "Tổng số " + Conversions.ToString(sv_oDT.Rows.Count) + " Role con";
						grdChildRole.TableStyles[0].MappingName = "Sys_ROLES";
						grdChildRole.DataSource = sv_oDT.DefaultView;
						sv_oDT.DefaultView.AllowNew = false;
						sv_oDT.DefaultView.AllowEdit = false;
						sv_oDT.DefaultView.AllowDelete = false;
					}
					this.ModifyToolBarButton();
					flag = pv_oNode.Tag.ToString().Trim().Equals("ROOTROLE#-2");
					if (flag)
					{
						globalModule.gv_intCurrRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
						this.WhichIsVisibleNow(this.grdChildRole, null);
					}
					else
					{
						this.WhichIsVisibleNow(this.grdChildRole, null);
						flag = pv_oNode.Parent.Tag.ToString().Trim().Equals("ROOTROLE#-2");
						if (flag)
						{
							this.grbSubSystemInfor.Visible = true;
							this.grbSubSystemInfor.Dock = DockStyle.Bottom;
							this.grbSubSystemInfor.Height = (int)Math.Round((double)this.pnl.Height / 2.0);
							this.grdChildRole.Dock = DockStyle.Fill;
							this.picSubSystem.Image = null;
							flag = (globalModule.gv_intSubSysID == Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1)));
							if (!flag)
							{
								this.TabControl1.SelectedIndex = 0;
								globalModule.gv_bChangeToolBar = true;
							}
							globalModule.gv_intCurrRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							globalModule.gv_intSubSysID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							globalModule.gv_sSubSysName = pv_oNode.Text;
							try
							{
								int sv_iParentRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
								string sPath = Conversions.ToString(globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iParentRoleID))[0]["sImgPath"]);
								flag = File.Exists(sPath);
								if (flag)
								{
									this.picSubSystem.Image = Image.FromFile(sPath);
								}
								else
								{
									this.picSubSystem.Image = null;
								}
							}
							catch (Exception ex)
							{
							}
						}
						else
						{
							globalModule.gv_intCurrRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
						}
					}
					this.tvwAdminSystem.Focus();
				}
				catch (Exception ex2)
				{
				}
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00049400 File Offset: 0x00047800
		private void WhichIsVisibleNow(Control pv_oCtr, object pSubObjectToDisplay = null)
		{
			try
			{
				bool flag;
				try
				{
					foreach (object obj in this.pnl.Controls)
					{
						Control sv_oCtr = (Control)obj;
						flag = sv_oCtr.Equals(pv_oCtr);
						if (flag)
						{
							sv_oCtr.Dock = DockStyle.Fill;
							sv_oCtr.Visible = true;
							sv_oCtr.BringToFront();
						}
						else
						{
							sv_oCtr.Visible = false;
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
				flag = (pSubObjectToDisplay != null);
				if (flag)
				{
					((Panel)pSubObjectToDisplay).Visible = true;
					((Panel)pSubObjectToDisplay).BringToFront();
					this.ModifyToolBarButton();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x000494E4 File Offset: 0x000478E4
		private void EnvisibleAllControls()
		{
			try
			{
				foreach (object obj in this.pnl.Controls)
				{
					Control sv_oCtr = (Control)obj;
					bool flag = !sv_oCtr.Name.Equals(this.label5.Name);
					if (flag)
					{
						sv_oCtr.Visible = false;
						sv_oCtr.SendToBack();
					}
					else
					{
						sv_oCtr.Visible = true;
						sv_oCtr.BringToFront();
						sv_oCtr.Dock = DockStyle.Fill;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag = enumerator is IDisposable;
				if (flag)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00049598 File Offset: 0x00047998
		private void VisibleWhenNodeHasNoChild()
		{
			checked
			{
				try
				{
					try
					{
						foreach (object obj in this.pnl.Controls)
						{
							Control sv_oCtr = (Control)obj;
							bool flag = sv_oCtr.Equals(this.grbRoleInfor) | sv_oCtr.Equals(this.grdFunction);
							if (flag)
							{
								sv_oCtr.Visible = true;
								flag = sv_oCtr.Equals(this.grbRoleInfor);
								if (flag)
								{
									sv_oCtr.Dock = DockStyle.Bottom;
								}
								else
								{
									sv_oCtr.Dock = DockStyle.Fill;
								}
							}
							else
							{
								sv_oCtr.Visible = false;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag = enumerator is IDisposable;
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					this.ModifyToolBarButton();
					int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
					globalModule.gv_intCurrRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
					try
					{
						foreach (object obj2 in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow sv_oDR = (DataRow)obj2;
							bool flag = Operators.ConditionalCompareObjectEqual(sv_oDR["iRole"], sv_iRoleID, false);
							if (flag)
							{
								this.txtFunctionID.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["FK_iFunctionID"]));
								this.lblRoleName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sRoleName"]));
								this.lblFunctionName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sFunctionName"]));
								this.lblDLLName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sDLLName"]));
								this.lblFormName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sFormName"]));
								bool sv_bHasShortCutKey = false;
								int num = 0;
								int num2 = this.CboValue.Items.Count - 1;
								int i = num;
								for (;;)
								{
									int num3 = i;
									int num4 = num2;
									if (num3 > num4)
									{
										goto IL_2B1;
									}
									flag = (Operators.CompareString(this.CboValue.Items[i].ToString().Trim(), globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["intShortCutKey"])), false) == 0);
									if (flag)
									{
										break;
									}
									i++;
								}
								this.CboValue.SelectedIndex = i;
								sv_bHasShortCutKey = true;
								IL_2B1:
								flag = !sv_bHasShortCutKey;
								if (flag)
								{
									this.CboValue.SelectedIndex = -1;
								}
								flag = (!globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sIconPath"])).Trim().ToUpper().Equals("UNKNOWN") & !Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDR["sIconPath"])) & File.Exists(globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sIconPath"]))));
								if (flag)
								{
									this.picIcon.Image = Image.FromFile(Conversions.ToString(sv_oDR["sIconPath"]));
								}
								else
								{
									this.picIcon.Image = null;
								}
								flag = (Operators.CompareString(this.txtFunctionID.Text.Trim(), "-1", false) != 0);
								if (flag)
								{
									this.SearchFunctionOnGrid(this.lblFunctionName.Text, this.lblDLLName.Text.Trim().ToUpper(), this.lblFormName.Text.Trim().ToUpper());
								}
								else
								{
									flag = (this.grdFunction.VisibleRowCount > 0);
									if (flag)
									{
										this.grdFunction.UnSelect(this.grdFunction.CurrentRowIndex);
									}
								}
								this.tvwAdminSystem.Focus();
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator2;
						bool flag = enumerator2 is IDisposable;
						if (flag)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00049A40 File Offset: 0x00047E40
		private int mf_iGetLevelNode(TreeNode pv_oNode)
		{
			int mf_iGetLevelNode;
			try
			{
				string[] sv_sSplit = pv_oNode.FullPath.Split(new char[]
				{
					'\\'
				});
				mf_iGetLevelNode = checked(sv_sSplit.Length - 3);
			}
			catch (Exception ex)
			{
			}
			return mf_iGetLevelNode;
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00049A94 File Offset: 0x00047E94
		private void tbrAdminSystem_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
		{
			try
			{
				int imageIndex = e.Button.ImageIndex;
				bool flag = imageIndex == this.tbrAdminSystem.Buttons[0].ImageIndex;
				if (flag)
				{
					this.LoginSystem(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
				}
				else
				{
					flag = (imageIndex == this.tbrAdminSystem.Buttons[1].ImageIndex);
					if (flag)
					{
						this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[1];
					}
					else
					{
						flag = (imageIndex == this.tbrAdminSystem.Buttons[2].ImageIndex);
						if (flag)
						{
							this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[2];
						}
						else
						{
							flag = (imageIndex == this.tbrAdminSystem.Buttons[3].ImageIndex);
							if (flag)
							{
								this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[3];
							}
							else
							{
								flag = (imageIndex == this.tbrAdminSystem.Buttons[4].ImageIndex);
								if (flag)
								{
									this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.Nodes[0].Nodes[4];
								}
								else
								{
									flag = (imageIndex == this.tbrAdminSystem.Buttons[5].ImageIndex);
									if (flag)
									{
										this.cmdUp_Click(RuntimeHelpers.GetObjectValue(sender), e);
									}
									else
									{
										flag = (imageIndex == this.tbrAdminSystem.Buttons[6].ImageIndex);
										if (flag)
										{
											this.cmdDown_Click(RuntimeHelpers.GetObjectValue(sender), e);
										}
										else
										{
											flag = (imageIndex == this.tbrAdminSystem.Buttons[7].ImageIndex);
											if (flag)
											{
												this.SearchStart();
											}
											else
											{
												flag = (imageIndex == this.tbrAdminSystem.Buttons[8].ImageIndex);
												if (flag)
												{
													Application.Exit();
												}
											}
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

		// Token: 0x06000711 RID: 1809 RVA: 0x00049CE8 File Offset: 0x000480E8
		private void BackUpAndRestoreDB(object sender, EventArgs e)
		{
			MessageBox.Show("Bạn có thể chạy chức năng này bằng tiện ích BackupAndRestore.exe. Trong trường hợp RestoreDB bạn phải thoát khỏi mọi ứng dụng đang chạy trên CSDL muốn Restore", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00049D00 File Offset: 0x00048100
		private void GenCode(object sender, EventArgs e)
		{
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00049D04 File Offset: 0x00048104
		private void UpdateBranchInfor(object sender, EventArgs e)
		{
			new Frm_AddBranch
			{
				mv_bInsert = false
			}.ShowDialog();
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x00049D28 File Offset: 0x00048128
		private void InsertBranchInfor(object sender, EventArgs e)
		{
			new Frm_AddBranch
			{
				mv_bInsert = true
			}.ShowDialog();
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00049D4C File Offset: 0x0004814C
		private void MsgMan(object sender, EventArgs e)
		{
			frmMessageList sv_oForm = new frmMessageList();
			sv_oForm.ShowDialog();
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00049D68 File Offset: 0x00048168
		private void ChangeAdminPWD(object sender, EventArgs e)
		{
			try
			{
				frm_ChangePwd sv_oForm = new frm_ChangePwd();
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00049DA8 File Offset: 0x000481A8
		private void ExitApp(object sender, EventArgs e)
		{
			try
			{
				Application.Exit();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x00049DE0 File Offset: 0x000481E0
		private void _Option(object sender, EventArgs e)
		{
			try
			{
				frm_Options sv_oForm = new frm_Options();
				sv_oForm.ShowDialog();
				this.tvwAdminSystem.AllowDrop = globalModule.gv_bEnableDragAndDrop;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00049E30 File Offset: 0x00048230
		private void _InsertImgAndIcon(object sender, EventArgs e)
		{
			try
			{
				frm_ListImgsAndIcons sv_oForm = new frm_ListImgsAndIcons();
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00049E70 File Offset: 0x00048270
		private void _UpdateVersion(object sender, EventArgs e)
		{
			try
			{
				frm_ListUpdateVersion sv_oForm = new frm_ListUpdateVersion();
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00049EB0 File Offset: 0x000482B0
		private void _UpdateVersionBatch(object sender, EventArgs e)
		{
			try
			{
				frm_UpdateVersionBatch sv_oForm = new frm_UpdateVersionBatch();
				sv_oForm.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00049EF0 File Offset: 0x000482F0
		private void _RoleToExelFile(object sender, EventArgs e)
		{
			try
			{
				new Frm_XuatMenuExcel
				{
					mv_oNode = (TreeNode)this.tvwAdminSystem.Nodes[0].Nodes[3].Clone()
				}.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00049F5C File Offset: 0x0004835C
		private void _ConfigurationnOutput(object sender, EventArgs e)
		{
			try
			{
				new frm_ConfigurationOutput
				{
					mv_bOutIn = true,
					mv_oUserNode = (TreeNode)this.tvwAdminSystem.Nodes[0].Nodes[1].Clone(),
					mv_oRoleNode = (TreeNode)this.tvwAdminSystem.Nodes[0].Nodes[3].Clone()
				}.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00049FFC File Offset: 0x000483FC
		private void _ConfigurationnInput(object sender, EventArgs e)
		{
			try
			{
				frm_GetXMLFile sv_oForm = new frm_GetXMLFile();
				sv_oForm.ShowDialog();
				bool flag = !sv_oForm.mv_bCancel;
				if (flag)
				{
					this.tvwAdminSystem.Nodes.Clear();
					this.mv_bLoading = true;
					this.Initialize(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0004A070 File Offset: 0x00048470
		private void _Help(object sender, EventArgs e)
		{
			try
			{
				bool flag = File.Exists(Application.StartupPath + "\\Help\\HelpFile.chm");
				if (flag)
				{
					Help.ShowHelp(this, Application.StartupPath + "\\Help\\HelpFile.chm");
				}
				else
				{
					MessageBox.Show("Chưa có file Help sau " + Application.StartupPath + "\\Help\\HelpFile.chm", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0004A0F8 File Offset: 0x000484F8
		private void About(object sender, EventArgs e)
		{
			try
			{
				AboutBox1 sv_oFrmAbout = new AboutBox1();
				sv_oFrmAbout.ShowDialog();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0004A138 File Offset: 0x00048538
		private void SearchFunctionOnGrid(string pv_sFunctionName, string pv_sDLLName, string pv_sFormName)
		{
			int i = -1;
			checked
			{
				try
				{
					bool flag = this.grdFunction.VisibleRowCount > 0;
					if (flag)
					{
						this.grdFunction.UnSelect(this.grdFunction.CurrentRowIndex);
						int num = 0;
						int num2 = ((DataView)this.grdFunction.DataSource).Table.Rows.Count - 1;
						int j = num;
						for (;;)
						{
							int num3 = j;
							int num4 = num2;
							if (num3 > num4)
							{
								goto IL_EF;
							}
							flag = (this.grdFunction[j, 2].ToString().ToUpper().Equals(pv_sFunctionName.ToUpper()) & this.grdFunction[j, 3].ToString().ToUpper().Equals(pv_sDLLName.ToUpper()) & this.grdFunction[j, 4].ToString().ToUpper().Equals(pv_sFormName.ToUpper()));
							if (flag)
							{
								break;
							}
							this.grdFunction.UnSelect(j);
							j++;
						}
						i = j;
						IL_EF:
						flag = (i != -1);
						if (flag)
						{
							this.grdFunction.Select(i);
							DataGrid grdFunction = this.grdFunction;
							DataGridCell currentCell = new DataGridCell(i, 0);
							grdFunction.CurrentCell = currentCell;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0004A298 File Offset: 0x00048698
		private void tvwRoleForUser_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool gv_bCanDblClickToGetRolesForUser = globalModule.gv_bCanDblClickToGetRolesForUser;
				if (gv_bCanDblClickToGetRolesForUser)
				{
					this.Cursor = Cursors.WaitCursor;
					this.ms_FindAllChildRoles(this.tvwRoleForUser.SelectedNode);
					this.ms_FindAllParentRoles(this.tvwRoleForUser.SelectedNode);
					this.grdRolesForUsers.CaptionText = "Người dùng " + this.mv_sUID + " - Tổng số quyền được cấp: " + Conversions.ToString(this.mv_oDTRolesForUser.Rows.Count);
					this.Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0004A354 File Offset: 0x00048754
		private void tvwRolesForGroup_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool gv_bCanDblClickToGetRolesForUser = globalModule.gv_bCanDblClickToGetRolesForUser;
				if (gv_bCanDblClickToGetRolesForUser)
				{
					this.Cursor = Cursors.WaitCursor;
					this.ms_FindAllChildRolesOfGroup(this.tvwRolesForGroup.SelectedNode);
					this.ms_FindAllParentRolesOfGroup(this.tvwRolesForGroup.SelectedNode);
					this.Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0004A3D8 File Offset: 0x000487D8
		private void frm_QTHT_Closing(object sender, CancelEventArgs e)
		{
			try
			{
				this.MenuItem2_Click(RuntimeHelpers.GetObjectValue(sender), e);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0004A418 File Offset: 0x00048818
		private void MenuItem2_Click(object sender, EventArgs e)
		{
			try
			{
				globalModule.gv_bIncreateOrDecrete = false;
				bool flag = !this.Timer1.Enabled;
				if (flag)
				{
					this.Timer1.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				this.Close();
			}
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0004A478 File Offset: 0x00048878
		private void lblLoading_Click(object sender, EventArgs e)
		{
			this.ShowCollection(RuntimeHelpers.GetObjectValue(sender), e);
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0004A48C File Offset: 0x0004888C
		private void ms_FindAllChildRolesOfGroup(TreeNode pv_oNode)
		{
			clsRole sv_oClsRole = new clsRole();
			string sv_sRoleName = string.Empty;
			string sv_sFunctionName = string.Empty;
			string sv_sDLLName = string.Empty;
			string sv_sFormName = string.Empty;
			checked
			{
				try
				{
					int sv_iParentID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
					bool flag = pv_oNode.GetNodeCount(true) > 0;
					if (flag)
					{
						try
						{
							foreach (object obj in pv_oNode.Nodes)
							{
								TreeNode sv_oNode = (TreeNode)obj;
								int sv_iRoleID = Conversions.ToInteger(sv_oNode.Tag.ToString().Substring(sv_oNode.Tag.ToString().IndexOf("#") + 1));
								flag = sv_oClsRole.bAddRoleForGroupUser(this.mv_GroupID, sv_iRoleID, sv_iParentID, globalModule.gv_sBranchID);
								if (flag)
								{
									DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
									sv_sRoleName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])));
									sv_sFunctionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])));
									sv_sDLLName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])));
									sv_sFormName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])));
									DataRow sv_oDR = globalModule.gv_dsGroupRoles.Tables[0].NewRow();
									DataRow dataRow = sv_oDR;
									dataRow["CHON"] = "F";
									dataRow["GroupID"] = this.mv_GroupID;
									dataRow["iRoleID"] = sv_iRoleID;
									dataRow["iParentRoleID"] = sv_iParentID;
									dataRow["sRoleName"] = sv_sRoleName;
									dataRow["sDLLName"] = sv_sDLLName;
									dataRow["sFunctionName"] = sv_sFunctionName;
									dataRow["sFormName"] = sv_sFormName;
									globalModule.gv_dsGroupRoles.Tables[0].Rows.Add(sv_oDR);
									globalModule.gv_dsGroupRoles.Tables[0].AcceptChanges();
									DataRow[] sv_oDRRolesForGroupUsers = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iParentRoleID ASC");
									this.mv_oDTRolesForGroup = globalModule.gv_dsGroupRoles.Tables[0].Clone();
									this.mv_oDTRolesForGroup.Rows.Clear();
									foreach (DataRow sv_oDR in sv_oDRRolesForGroupUsers)
									{
										this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
									}
									this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
									this.mv_oDTRolesForGroup.AcceptChanges();
									DataGridView grdRoleForGroup = this.grdRoleForGroup;
									grdRoleForGroup.AutoGenerateColumns = false;
									grdRoleForGroup.DataSource = this.mv_oDTRolesForGroup.DefaultView;
									this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
									this.mv_oDTRolesForGroup.DefaultView.AllowDelete = false;
									this.mv_oDTRolesForGroup.DefaultView.AllowEdit = false;
								}
								this.ms_FindAllChildRolesOfGroup(sv_oNode);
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
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0004A8F0 File Offset: 0x00048CF0
		private void ms_FindAllParentRolesOfGroup(TreeNode pv_oNode)
		{
			clsRole sv_oClsRole = new clsRole();
			string sv_sRoleName = string.Empty;
			string sv_sFunctionName = string.Empty;
			string sv_sDLLName = string.Empty;
			string sv_sFormName = string.Empty;
			checked
			{
				try
				{
					int sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
					bool flag = pv_oNode.Parent != null;
					if (flag)
					{
						bool flag2 = !pv_oNode.Parent.Text.ToUpper().Equals("ROLES");
						if (flag2)
						{
							int sv_iParentID = Conversions.ToInteger(pv_oNode.Parent.Tag.ToString().Substring(pv_oNode.Parent.Tag.ToString().IndexOf("#") + 1));
							flag2 = sv_oClsRole.bAddRoleForGroupUser(this.mv_GroupID, sv_iRoleID, sv_iParentID, globalModule.gv_sBranchID);
							if (flag2)
							{
								DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
								sv_sRoleName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])));
								sv_sFunctionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])));
								sv_sDLLName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])));
								sv_sFormName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])));
								DataRow sv_oDR = globalModule.gv_dsGroupRoles.Tables[0].NewRow();
								DataRow dataRow = sv_oDR;
								dataRow["CHON"] = "F";
								dataRow["GroupID"] = this.mv_GroupID;
								dataRow["iRoleID"] = sv_iRoleID;
								dataRow["iParentRoleID"] = sv_iParentID;
								dataRow["sRoleName"] = sv_sRoleName;
								dataRow["sDLLName"] = sv_sDLLName;
								dataRow["sFunctionName"] = sv_sFunctionName;
								dataRow["sFormName"] = sv_sFormName;
								globalModule.gv_dsGroupRoles.Tables[0].Rows.Add(sv_oDR);
								globalModule.gv_dsGroupRoles.Tables[0].AcceptChanges();
								DataRow[] sv_oDRRolesForGroupUsers = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iParentRoleID ASC");
								this.mv_oDTRolesForGroup = globalModule.gv_dsGroupRoles.Tables[0].Clone();
								this.mv_oDTRolesForGroup.Rows.Clear();
								foreach (DataRow sv_oDR in sv_oDRRolesForGroupUsers)
								{
									this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
								}
								this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
								this.mv_oDTRolesForGroup.DefaultView.AllowEdit = false;
								this.mv_oDTRolesForGroup.DefaultView.AllowDelete = false;
								this.mv_oDTRolesForGroup.AcceptChanges();
								DataGridView grdRoleForGroup = this.grdRoleForGroup;
								grdRoleForGroup.AutoGenerateColumns = false;
								grdRoleForGroup.DataSource = this.mv_oDTRolesForGroup.DefaultView;
							}
							this.ms_FindAllParentRolesOfGroup(pv_oNode.Parent);
						}
						else
						{
							sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							int sv_iParentID = -2;
							flag2 = sv_oClsRole.bAddRoleForGroupUser(this.mv_GroupID, sv_iRoleID, sv_iParentID, globalModule.gv_sBranchID);
							if (flag2)
							{
								DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
								sv_sRoleName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])));
								sv_sFunctionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])));
								sv_sDLLName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])));
								sv_sFormName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])));
								DataRow sv_oDR2 = globalModule.gv_dsGroupRoles.Tables[0].NewRow();
								DataRow dataRow2 = sv_oDR2;
								dataRow2["CHON"] = "F";
								dataRow2["GroupID"] = this.mv_GroupID;
								dataRow2["iRoleID"] = sv_iRoleID;
								dataRow2["iParentRoleID"] = sv_iParentID;
								dataRow2["sRoleName"] = sv_sRoleName;
								dataRow2["sDLLName"] = sv_sDLLName;
								dataRow2["sFunctionName"] = sv_sFunctionName;
								dataRow2["sFormName"] = sv_sFormName;
								globalModule.gv_dsGroupRoles.Tables[0].Rows.Add(sv_oDR2);
								globalModule.gv_dsGroupRoles.Tables[0].AcceptChanges();
								DataRow[] sv_oDRRolesForGroupUsers2 = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iParentRoleID ASC");
								this.mv_oDTRolesForGroup = globalModule.gv_dsGroupRoles.Tables[0].Clone();
								this.mv_oDTRolesForGroup.Rows.Clear();
								foreach (DataRow sv_oDR2 in sv_oDRRolesForGroupUsers2)
								{
									this.mv_oDTRolesForGroup.ImportRow(sv_oDR2);
								}
								this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
								this.mv_oDTRolesForGroup.DefaultView.AllowEdit = false;
								this.mv_oDTRolesForGroup.DefaultView.AllowDelete = false;
								this.mv_oDTRolesForGroup.AcceptChanges();
								DataGridView grdRoleForGroup2 = this.grdRoleForGroup;
								grdRoleForGroup2.AutoGenerateColumns = false;
								grdRoleForGroup2.DataSource = this.mv_oDTRolesForGroup.DefaultView;
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0004B03C File Offset: 0x0004943C
		private bool bDeleteRoleOfGroupUser(int pv_iRole)
		{
			clsRole fv_oUser = new clsRole();
			bool bDeleteRoleOfGroupUser;
			try
			{
				bDeleteRoleOfGroupUser = fv_oUser.bDeleteRoleOfGroupUser(this.mv_GroupID, pv_iRole);
			}
			catch (Exception ex)
			{
				bDeleteRoleOfGroupUser = false;
			}
			return bDeleteRoleOfGroupUser;
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0004B090 File Offset: 0x00049490
		private void cmdRemoveRightOfGroup_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = MessageBox.Show("Bạn có muốn xóa quyền " + this.grdRoleForGroup["sRoleName", this.grdRoleForGroup.CurrentRow.Index].Value.ToString() + " và tất cả các quyền con của nó không?", "Xóa quyền của nhóm người dùng " + this.mv_GroupName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag)
				{
					this.Cursor = Cursors.WaitCursor;
					this.grdRoleForGroup.Refresh();
					flag = (this.grdRoleForGroup.Visible && this.grdRoleForGroup.RowCount > 0);
					if (flag)
					{
						string sRoleName = string.Empty;
						int sv_iRole = Conversions.ToInteger(this.grdRoleForGroup["iRoleID", this.grdRoleForGroup.CurrentRow.Index].Value);
						sRoleName = this.grdRoleForGroup["sRoleName", this.grdRoleForGroup.CurrentRow.Index].Value.ToString();
						flag = this.ms_DeleteAllChildRolesOfGroup(sv_iRole);
						if (flag)
						{
							DataRow[] sv_oDRRolesForGroupUsers = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iParentRoleID ASC");
							this.mv_oDTRolesForGroup = globalModule.gv_dsGroupRoles.Tables[0].Clone();
							this.mv_oDTRolesForGroup.Rows.Clear();
							foreach (DataRow sv_oDR in sv_oDRRolesForGroupUsers)
							{
								this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
							}
							this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
							this.mv_oDTRolesForGroup.DefaultView.AllowEdit = false;
							this.mv_oDTRolesForGroup.DefaultView.AllowDelete = false;
							this.mv_oDTRolesForGroup.AcceptChanges();
							DataGridView grdRoleForGroup = this.grdRoleForGroup;
							grdRoleForGroup.AutoGenerateColumns = false;
							grdRoleForGroup.DataSource = this.mv_oDTRolesForGroup.DefaultView;
							this.mv_oDTRolesForGroup.DefaultView.Sort = "iParentRoleID,iRoleID,iOrder";
							MessageBox.Show("Đã xóa quyền " + sRoleName + " và tất cả các quyền con của nó", "Xóa quyền của người dùng " + this.mv_GroupName, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						else
						{
							MessageBox.Show("Lỗi xóa quyền " + sRoleName + " của nhóm người dùng " + this.mv_GroupName, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							this.Cursor = Cursors.Default;
						}
					}
					this.Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0004B360 File Offset: 0x00049760
		private bool ms_DeleteAllChildRolesOfGroup(int pv_iRole)
		{
			clsRole sv_oClsRole = new clsRole();
			checked
			{
				bool ms_DeleteAllChildRolesOfGroup;
				try
				{
					DataRow[] sv_oDR = globalModule.gv_dsGroupRoles.Tables[0].Select(string.Concat(new string[]
					{
						"GroupID=",
						Conversions.ToString(this.mv_GroupID),
						" AND ((iRoleID=",
						Conversions.ToString(pv_iRole),
						") OR (iParentRoleID=",
						Conversions.ToString(pv_iRole),
						"))"
					}));
					int num = 0;
					int num2 = sv_oDR.Length - 1;
					int sv_iCount = num;
					for (;;)
					{
						int num3 = sv_iCount;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						int sv_iRoleID = Conversions.ToInteger(sv_oDR[sv_iCount]["iRoleID"]);
						this.bDeleteRoleOfGroupUser(sv_iRoleID);
						globalModule.gv_dsGroupRoles.Tables[0].Rows.Remove(sv_oDR[sv_iCount]);
						bool flag = sv_iRoleID != pv_iRole;
						if (flag)
						{
							this.ms_DeleteAllChildRolesOfGroup(sv_iRoleID);
						}
						sv_iCount++;
					}
					globalModule.gv_dsGroupRoles.Tables[0].AcceptChanges();
					ms_DeleteAllChildRolesOfGroup = true;
				}
				catch (Exception ex)
				{
					ms_DeleteAllChildRolesOfGroup = false;
				}
				return ms_DeleteAllChildRolesOfGroup;
			}
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0004B4A4 File Offset: 0x000498A4
		private void cmdGetRightForGroup_Click(object sender, EventArgs e)
		{
			clsUser sv_oUser = new clsUser();
			clsRole sv_oClsRole = new clsRole();
			try
			{
				this.Cursor = Cursors.WaitCursor;
				this.grdRoleForGroup.Refresh();
				switch (this.mv_intGroupTabIndex)
				{
				case 0:
					this.tvwRolesForGroup_DoubleClick(RuntimeHelpers.GetObjectValue(sender), e);
					break;
				case 1:
					try
					{
						this.mv_oDTRolesForGroup.Rows.Clear();
						int sv_GroupGet = Conversions.ToInteger(this.grdGroup["GroupID", this.grdGroup.CurrentRow.Index].Value);
						int sv_intSecurityGet = sv_oUser.iGetSecurityLevelOfGroup(sv_GroupGet);
						int sv_intSecuritySet = sv_oUser.iGetSecurityLevelOfGroup(this.mv_GroupID);
						sv_oUser.UpdateSecurityOfGroup(this.mv_GroupID, checked((byte)sv_intSecurityGet));
						try
						{
							DataRow[] sv_oDRRolesForGroupUserGet = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(sv_GroupGet), "iOrder,iParentRoleID,iRoleID");
							bool flag = sv_oDRRolesForGroupUserGet.GetLength(0) > 0;
							if (flag)
							{
								DataRow[] sv_oDRRolesForGroupUserSet = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iOrder,iParentRoleID,iRoleID");
								foreach (DataRow sv_oDR in sv_oDRRolesForGroupUserSet)
								{
									this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
								}
								foreach (DataRow sv_oDR in sv_oDRRolesForGroupUserGet)
								{
									flag = sv_oClsRole.bAddRoleForGroupUser(this.mv_GroupID, Conversions.ToInteger(sv_oDR["iRoleID"]), Conversions.ToInteger(sv_oDR["iParentRoleID"]), globalModule.gv_sBranchID);
									if (flag)
									{
										DataRow sv_oDR2 = globalModule.gv_dsGroupRoles.Tables[0].NewRow();
										DataRow dataRow = sv_oDR2;
										dataRow["GroupID"] = this.mv_GroupID;
										dataRow["iRoleID"] = Conversions.ToInteger(sv_oDR["iRoleID"]);
										dataRow["iParentRoleID"] = RuntimeHelpers.GetObjectValue(sv_oDR["iParentRoleID"]);
										dataRow["sRoleName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sRoleName"]);
										dataRow["sDLLName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sDLLName"]);
										dataRow["sFunctionName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sFunctionName"]);
										dataRow["sFormName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sFormName"]);
										globalModule.gv_dsGroupRoles.Tables[0].Rows.Add(sv_oDR2);
										globalModule.gv_dsGroupRoles.Tables[0].AcceptChanges();
										this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
									}
								}
							}
							else
							{
								DataRow[] sv_oDRRolesForGroupUserSet = globalModule.gv_dsGroupRoles.Tables[0].Select("GroupID=" + Conversions.ToString(this.mv_GroupID), "iOrder,iParentRoleID,iRoleID");
								foreach (DataRow sv_oDR in sv_oDRRolesForGroupUserSet)
								{
									this.mv_oDTRolesForGroup.ImportRow(sv_oDR);
								}
							}
							DataGridView grdRoleForGroup = this.grdRoleForGroup;
							grdRoleForGroup.AutoGenerateColumns = false;
							grdRoleForGroup.DataSource = this.mv_oDTRolesForGroup.DefaultView;
							this.mv_oDTRolesForGroup.DefaultView.Sort = "iParentRoleID,iRoleID,iOrder";
							this.mv_oDTRolesForGroup.DefaultView.AllowNew = false;
							this.mv_oDTRolesForGroup.DefaultView.AllowDelete = false;
							this.mv_oDTRolesForGroup.DefaultView.AllowEdit = false;
						}
						catch (Exception ex)
						{
						}
						this.chkIsAdmin.Checked = (sv_oUser.iGetSecurityLevelOfGroup(this.mv_GroupID) != 0);
					}
					catch (Exception ex2)
					{
					}
					break;
				}
				this.Cursor = Cursors.Default;
			}
			catch (Exception ex3)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0004B944 File Offset: 0x00049D44
		private void ms_FindAllChildRoles(TreeNode pv_oNode)
		{
			clsRole sv_oClsRole = new clsRole();
			string sv_sRoleName = string.Empty;
			string sv_sFunctionName = string.Empty;
			string sv_sDLLName = string.Empty;
			string sv_sFormName = string.Empty;
			checked
			{
				try
				{
					bool flag = Information.IsNothing(pv_oNode);
					if (flag)
					{
						MessageBox.Show("Bạn chưa chọn Role để gán. Mời bạn chọn Role trên cây Role phía trên");
					}
					else
					{
						int sv_iParentID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
						flag = (pv_oNode.GetNodeCount(true) > 0);
						if (flag)
						{
							try
							{
								foreach (object obj in pv_oNode.Nodes)
								{
									TreeNode sv_oNode = (TreeNode)obj;
									int sv_iRoleID = Conversions.ToInteger(sv_oNode.Tag.ToString().Substring(sv_oNode.Tag.ToString().IndexOf("#") + 1));
									flag = sv_oClsRole.bAddRoleForUser(this.mv_sUID, sv_iRoleID, sv_iParentID, globalModule.gv_sBranchID);
									if (flag)
									{
										DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
										sv_sRoleName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])));
										sv_sFunctionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])));
										sv_sDLLName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])));
										sv_sFormName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])));
										DataRow sv_oDR = globalModule.gv_dsRolesForUsers.Tables[0].NewRow();
										DataRow dataRow = sv_oDR;
										dataRow["CHON"] = "F";
										dataRow["sUID"] = this.mv_sUID;
										dataRow["iRoleID"] = sv_iRoleID;
										dataRow["iParentRoleID"] = sv_iParentID;
										dataRow["sRoleName"] = sv_sRoleName;
										dataRow["sDLLName"] = sv_sDLLName;
										dataRow["sFunctionName"] = sv_sFunctionName;
										dataRow["sFormName"] = sv_sFormName;
										globalModule.gv_dsRolesForUsers.Tables[0].Rows.Add(sv_oDR);
										globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
										DataRow[] sv_oDRRolesForUsers = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iParentRoleID ASC");
										this.mv_oDTRolesForUser = globalModule.gv_dsRolesForUsers.Tables[0].Clone();
										this.mv_oDTRolesForUser.Rows.Clear();
										foreach (DataRow sv_oDR in sv_oDRRolesForUsers)
										{
											this.mv_oDTRolesForUser.ImportRow(sv_oDR);
										}
										this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
										this.mv_oDTRolesForUser.AcceptChanges();
										DataGrid grdRolesForUsers = this.grdRolesForUsers;
										grdRolesForUsers.TableStyles[0].MappingName = "Sys_RFU";
										grdRolesForUsers.DataSource = this.mv_oDTRolesForUser.DefaultView;
										grdRolesForUsers.CaptionText = "Người dùng " + this.mv_sUID;
										this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
										this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
										this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
									}
									this.ms_FindAllChildRoles(sv_oNode);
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
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0004BDE8 File Offset: 0x0004A1E8
		private void ms_FindAllParentRoles(TreeNode pv_oNode)
		{
			clsRole sv_oClsRole = new clsRole();
			string sv_sRoleName = string.Empty;
			string sv_sFunctionName = string.Empty;
			string sv_sDLLName = string.Empty;
			string sv_sFormName = string.Empty;
			checked
			{
				try
				{
					int sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
					bool flag = pv_oNode.Parent != null;
					if (flag)
					{
						bool flag2 = !pv_oNode.Parent.Text.ToUpper().Equals("ROLES");
						if (flag2)
						{
							int sv_iParentID = Conversions.ToInteger(pv_oNode.Parent.Tag.ToString().Substring(pv_oNode.Parent.Tag.ToString().IndexOf("#") + 1));
							flag2 = sv_oClsRole.bAddRoleForUser(this.mv_sUID, sv_iRoleID, sv_iParentID, globalModule.gv_sBranchID);
							if (flag2)
							{
								DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
								sv_sRoleName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])));
								sv_sFunctionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])));
								sv_sDLLName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])));
								sv_sFormName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])));
								DataRow sv_oDR = globalModule.gv_dsRolesForUsers.Tables[0].NewRow();
								DataRow dataRow = sv_oDR;
								dataRow["CHON"] = "F";
								dataRow["sUID"] = this.mv_sUID;
								dataRow["iRoleID"] = sv_iRoleID;
								dataRow["iParentRoleID"] = sv_iParentID;
								dataRow["sRoleName"] = sv_sRoleName;
								dataRow["sDLLName"] = sv_sDLLName;
								dataRow["sFunctionName"] = sv_sFunctionName;
								dataRow["sFormName"] = sv_sFormName;
								globalModule.gv_dsRolesForUsers.Tables[0].Rows.Add(sv_oDR);
								globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
								DataRow[] sv_oDRRolesForUsers = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iParentRoleID ASC");
								this.mv_oDTRolesForUser = globalModule.gv_dsRolesForUsers.Tables[0].Clone();
								this.mv_oDTRolesForUser.Rows.Clear();
								foreach (DataRow sv_oDR in sv_oDRRolesForUsers)
								{
									this.mv_oDTRolesForUser.ImportRow(sv_oDR);
								}
								this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
								this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
								this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
								this.mv_oDTRolesForUser.AcceptChanges();
								DataGrid grdRolesForUsers = this.grdRolesForUsers;
								grdRolesForUsers.TableStyles[0].MappingName = "Sys_RFU";
								grdRolesForUsers.DataSource = this.mv_oDTRolesForUser.DefaultView;
								grdRolesForUsers.CaptionText = "Người dùng " + this.mv_sUID;
							}
							this.ms_FindAllParentRoles(pv_oNode.Parent);
						}
						else
						{
							sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							int sv_iParentID = -2;
							flag2 = sv_oClsRole.bAddRoleForUser(this.mv_sUID, sv_iRoleID, sv_iParentID, globalModule.gv_sBranchID);
							if (flag2)
							{
								DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
								sv_sRoleName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sRoleName"])));
								sv_sFunctionName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFunctionName"])));
								sv_sDLLName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sDLLName"])));
								sv_sFormName = Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])), "Không biết", RuntimeHelpers.GetObjectValue(sv_oDRRole[0]["sFormName"])));
								DataRow sv_oDR2 = globalModule.gv_dsRolesForUsers.Tables[0].NewRow();
								DataRow dataRow2 = sv_oDR2;
								dataRow2["CHON"] = "F";
								dataRow2["sUID"] = this.mv_sUID;
								dataRow2["iRoleID"] = sv_iRoleID;
								dataRow2["iParentRoleID"] = sv_iParentID;
								dataRow2["sRoleName"] = sv_sRoleName;
								dataRow2["sDLLName"] = sv_sDLLName;
								dataRow2["sFunctionName"] = sv_sFunctionName;
								dataRow2["sFormName"] = sv_sFormName;
								globalModule.gv_dsRolesForUsers.Tables[0].Rows.Add(sv_oDR2);
								globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
								DataRow[] sv_oDRRolesForUsers2 = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iParentRoleID ASC");
								this.mv_oDTRolesForUser = globalModule.gv_dsRolesForUsers.Tables[0].Clone();
								this.mv_oDTRolesForUser.Rows.Clear();
								foreach (DataRow sv_oDR2 in sv_oDRRolesForUsers2)
								{
									this.mv_oDTRolesForUser.ImportRow(sv_oDR2);
								}
								this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
								this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
								this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
								this.mv_oDTRolesForUser.AcceptChanges();
								DataGrid grdRolesForUsers2 = this.grdRolesForUsers;
								grdRolesForUsers2.TableStyles[0].MappingName = "Sys_RFU";
								grdRolesForUsers2.DataSource = this.mv_oDTRolesForUser.DefaultView;
								grdRolesForUsers2.CaptionText = "Người dùng " + this.mv_sUID;
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0004C578 File Offset: 0x0004A978
		private bool bDeleteRoleOfUser(int pv_iRole)
		{
			clsRole fv_oUser = new clsRole();
			bool bDeleteRoleOfUser;
			try
			{
				bDeleteRoleOfUser = fv_oUser.bDeleteRoleOfUser(this.mv_sUID, pv_iRole);
			}
			catch (Exception ex)
			{
				bDeleteRoleOfUser = false;
			}
			return bDeleteRoleOfUser;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0004C5CC File Offset: 0x0004A9CC
		private bool _bDeleteBranch(int pv_iRole)
		{
			clsRole fv_oUser = new clsRole();
			bool _bDeleteBranch;
			try
			{
				_bDeleteBranch = this._bDeleteRoleByID(pv_iRole);
			}
			catch (Exception ex)
			{
				_bDeleteBranch = false;
			}
			return _bDeleteBranch;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0004C618 File Offset: 0x0004AA18
		public bool _bDeleteRoleByID(int pv_iRoleID)
		{
			bool _bDeleteRoleByID;
			try
			{
				string sv_sSql = string.Concat(new string[]
				{
					"DELETE from Sys_ROLES WHERE iRole=",
					Conversions.ToString(pv_iRoleID),
					" AND FP_sBranchID=N'",
					globalModule.gv_sBranchID,
					"'"
				});
				new SqlCommand(sv_sSql, globalVariables.SqlConn)
				{
					Transaction = globalModule.gv_objTrans
				}.ExecuteNonQuery();
				_bDeleteRoleByID = true;
			}
			catch (Exception ex)
			{
				_bDeleteRoleByID = false;
			}
			return _bDeleteRoleByID;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0004C6BC File Offset: 0x0004AABC
		private void picMoveRole_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = MessageBox.Show("Bạn có muốn xóa quyền " + this.grdRolesForUsers[this.grdRolesForUsers.CurrentRowIndex, 1].ToString() + " và tất cả các quyền con của nó không?", "Xóa quyền của người dùng " + this.mv_sUID, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
				if (flag)
				{
					this.Cursor = Cursors.WaitCursor;
					string s = this.grdRolesForUsers.CaptionText;
					this.grdRolesForUsers.CaptionText = "Đang xóa quyền của người dùng...";
					this.grdRolesForUsers.Refresh();
					flag = (this.grdRolesForUsers.Visible && this.grdRolesForUsers.VisibleRowCount > 0);
					if (flag)
					{
						string sRoleName = string.Empty;
						int sv_iRole = Conversions.ToInteger(this.grdRolesForUsers[this.grdRolesForUsers.CurrentRowIndex, 1]);
						sRoleName = this.grdRolesForUsers[this.grdRolesForUsers.CurrentRowIndex, 2].ToString();
						flag = this.ms_DeleteAllChildRoles(sv_iRole);
						if (flag)
						{
							DataRow[] sv_oDRRolesForUsers = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iParentRoleID ASC");
							this.mv_oDTRolesForUser = globalModule.gv_dsRolesForUsers.Tables[0].Clone();
							this.mv_oDTRolesForUser.Rows.Clear();
							foreach (DataRow sv_oDR in sv_oDRRolesForUsers)
							{
								this.mv_oDTRolesForUser.ImportRow(sv_oDR);
							}
							this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
							this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
							this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
							this.mv_oDTRolesForUser.AcceptChanges();
							DataGrid grdRolesForUsers = this.grdRolesForUsers;
							grdRolesForUsers.TableStyles[0].MappingName = "Sys_RFU";
							grdRolesForUsers.DataSource = this.mv_oDTRolesForUser.DefaultView;
							grdRolesForUsers.CaptionText = "Người dùng " + this.mv_sUID + " - Tổng số quyền được cấp: " + Conversions.ToString(this.mv_oDTRolesForUser.Rows.Count);
							this.mv_oDTRolesForUser.DefaultView.Sort = "iParentRoleID,iRoleID,iOrder";
							MessageBox.Show("Đã xóa quyền " + sRoleName + " và tất cả các quyền con của nó", "Xóa quyền của người dùng " + this.mv_sUID, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						else
						{
							MessageBox.Show("Lỗi xóa quyền " + sRoleName + " của người dùng " + this.mv_sUID, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							this.Cursor = Cursors.Default;
						}
					}
					this.Cursor = Cursors.Default;
				}
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0004C9C0 File Offset: 0x0004ADC0
		private bool ms_DeleteAllChildRoles(int pv_iRole)
		{
			clsRole sv_oClsRole = new clsRole();
			checked
			{
				bool ms_DeleteAllChildRoles;
				try
				{
					DataRow[] sv_oDR = globalModule.gv_dsRolesForUsers.Tables[0].Select(string.Concat(new string[]
					{
						"sUID='",
						this.mv_sUID,
						"' AND ((iRoleID=",
						Conversions.ToString(pv_iRole),
						") OR (iParentRoleID=",
						Conversions.ToString(pv_iRole),
						"))"
					}));
					int num = 0;
					int num2 = sv_oDR.Length - 1;
					int sv_iCount = num;
					for (;;)
					{
						int num3 = sv_iCount;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						int sv_iRoleID = Conversions.ToInteger(sv_oDR[sv_iCount]["iRoleID"]);
						this.bDeleteRoleOfUser(sv_iRoleID);
						globalModule.gv_dsRolesForUsers.Tables[0].Rows.Remove(sv_oDR[sv_iCount]);
						bool flag = sv_iRoleID != pv_iRole;
						if (flag)
						{
							this.ms_DeleteAllChildRoles(sv_iRoleID);
						}
						sv_iCount++;
					}
					globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
					ms_DeleteAllChildRoles = true;
				}
				catch (Exception ex)
				{
					ms_DeleteAllChildRoles = false;
				}
				return ms_DeleteAllChildRoles;
			}
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0004CAFC File Offset: 0x0004AEFC
		private void picGetRole_Click(object sender, EventArgs e)
		{
			clsUser sv_oUser = new clsUser();
			clsRole sv_oClsRole = new clsRole();
			try
			{
				this.Cursor = Cursors.WaitCursor;
				string s = this.grdRolesForUsers.CaptionText;
				this.grdRolesForUsers.CaptionText = "Đang nhận quyền cho người dùng...";
				this.grdRolesForUsers.Refresh();
				switch (this.mv_intTabIndex)
				{
				case 0:
					this.tvwRoleForUser_DoubleClick(RuntimeHelpers.GetObjectValue(sender), e);
					break;
				case 1:
					try
					{
						this.mv_oDTRolesForUser.Rows.Clear();
						string sv_sUserGet = Conversions.ToString(this.grdUser[this.grdUser.CurrentRowIndex, 1]);
						int sv_intSecurityGet = sv_oUser.iGetSecurityLevel(sv_sUserGet);
						int sv_intSecuritySet = sv_oUser.iGetSecurityLevel(this.mv_sUID);
						sv_oUser.UpdateSecurity(this.mv_sUID, checked((byte)sv_intSecurityGet));
						try
						{
							DataRow[] sv_oDRRolesForUserGet = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + sv_sUserGet + "'", "iOrder,iParentRoleID,iRoleID");
							bool flag = sv_oDRRolesForUserGet.GetLength(0) > 0;
							if (flag)
							{
								DataRow[] sv_oDRRolesForUserSet = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iOrder,iParentRoleID,iRoleID");
								foreach (DataRow sv_oDR in sv_oDRRolesForUserSet)
								{
									this.mv_oDTRolesForUser.ImportRow(sv_oDR);
								}
								foreach (DataRow sv_oDR in sv_oDRRolesForUserGet)
								{
									flag = sv_oClsRole.bAddRoleForUser(this.mv_sUID, Conversions.ToInteger(sv_oDR["iRoleID"]), Conversions.ToInteger(sv_oDR["iParentRoleID"]), globalModule.gv_sBranchID);
									if (flag)
									{
										DataRow sv_oDR2 = globalModule.gv_dsRolesForUsers.Tables[0].NewRow();
										DataRow dataRow = sv_oDR2;
										dataRow["sUID"] = this.mv_sUID;
										dataRow["iRoleID"] = Conversions.ToInteger(sv_oDR["iRoleID"]);
										dataRow["iParentRoleID"] = RuntimeHelpers.GetObjectValue(sv_oDR["iParentRoleID"]);
										dataRow["sRoleName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sRoleName"]);
										dataRow["sDLLName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sDLLName"]);
										dataRow["sFunctionName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sFunctionName"]);
										dataRow["sFormName"] = RuntimeHelpers.GetObjectValue(sv_oDR["sFormName"]);
										globalModule.gv_dsRolesForUsers.Tables[0].Rows.Add(sv_oDR2);
										globalModule.gv_dsRolesForUsers.Tables[0].AcceptChanges();
										this.mv_oDTRolesForUser.ImportRow(sv_oDR);
									}
								}
							}
							else
							{
								DataRow[] sv_oDRRolesForUserSet = globalModule.gv_dsRolesForUsers.Tables[0].Select("sUID='" + this.mv_sUID + "'", "iOrder,iParentRoleID,iRoleID");
								foreach (DataRow sv_oDR in sv_oDRRolesForUserSet)
								{
									this.mv_oDTRolesForUser.ImportRow(sv_oDR);
								}
							}
							DataGrid grdRolesForUsers = this.grdRolesForUsers;
							grdRolesForUsers.TableStyles[0].MappingName = "Sys_RFU";
							grdRolesForUsers.DataSource = this.mv_oDTRolesForUser.DefaultView;
							grdRolesForUsers.CaptionText = "Người dùng " + this.mv_sUID + " - Tổng số quyền được cấp: " + Conversions.ToString(this.mv_oDTRolesForUser.Rows.Count);
							this.mv_oDTRolesForUser.DefaultView.Sort = "iParentRoleID,iRoleID,iOrder";
							this.mv_oDTRolesForUser.DefaultView.AllowNew = false;
							this.mv_oDTRolesForUser.DefaultView.AllowDelete = false;
							this.mv_oDTRolesForUser.DefaultView.AllowEdit = false;
						}
						catch (Exception ex)
						{
						}
						this.chkAllRole.Checked = (sv_oUser.iGetSecurityLevel(this.mv_sUID) != 0);
					}
					catch (Exception ex2)
					{
					}
					break;
				}
				this.Cursor = Cursors.Default;
			}
			catch (Exception ex3)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0004CFEC File Offset: 0x0004B3EC
		private void chkIsAdmin_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				clsUser sv_oUser = new clsUser();
				sv_oUser.UpdateSecurityForGroup(this.mv_GroupID, Conversions.ToByte(Interaction.IIf(this.chkIsAdmin.Checked, 1, 0)));
				try
				{
					foreach (object obj in globalModule.gv_dsGroupUser.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Conversions.ToInteger(dr["GroupID"]) == this.mv_GroupID;
						if (flag)
						{
							dr["IsAdmin"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkIsAdmin.Checked, 1, 0));
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag = enumerator is IDisposable;
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				globalModule.gv_dsGroupUser.Tables[0].AcceptChanges();
				this.cmdGetRightForGroup.Enabled = !this.chkIsAdmin.Checked;
				this.cmdRemoveRightOfGroup.Enabled = this.cmdGetRightForGroup.Enabled;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0004D168 File Offset: 0x0004B568
		private void chkAllRole_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				clsUser sv_oUser = new clsUser();
				sv_oUser.UpdateSecurity(this.mv_sUID, Conversions.ToByte(Interaction.IIf(this.chkAllRole.Checked, 1, 0)));
				try
				{
					foreach (object obj in globalModule.gv_dsUser.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Operators.CompareString(dr["PK_sUID"].ToString().ToUpper(), this.mv_sUID.ToUpper(), false) == 0;
						if (flag)
						{
							dr["iSecurityLevel"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkAllRole.Checked, 1, 0));
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag = enumerator is IDisposable;
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				globalModule.gv_dsUser.Tables[0].AcceptChanges();
				this.cmdGetRight.Enabled = !this.chkAllRole.Checked;
				this.cmdMoveRight.Enabled = this.cmdGetRight.Enabled;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0004D2F4 File Offset: 0x0004B6F4
		private void cmdDelFunctionForRole_Click(object sender, EventArgs e)
		{
			clsRole sv_oRole = new clsRole();
			int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
			try
			{
				bool flag = sv_oRole.bUpdateFunctionForRole(sv_iRoleID, -1);
				if (flag)
				{
					try
					{
						foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow sv_oDR = (DataRow)obj;
							bool flag2 = Operators.ConditionalCompareObjectEqual(sv_oDR["iRole"], sv_iRoleID, false);
							if (flag2)
							{
								sv_oDR["FK_iFunctionID"] = -1;
								sv_oDR["sFunctionName"] = "Chưa gán";
								sv_oDR["sDLLName"] = "Chưa gán";
								sv_oDR["sFormName"] = "Chưa gán";
								this.lblRoleName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sRoleName"]));
								this.lblFunctionName.Text = "Chưa gán";
								this.lblDLLName.Text = "Chưa gán";
								this.lblFormName.Text = "Chưa gán";
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag2 = enumerator is IDisposable;
						if (flag2)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					this.tvwAdminSystem.SelectedNode.Tag = "LEAFROLES|-1#" + Conversions.ToString(sv_iRoleID);
					this.txtFunctionID.Text = "-1";
					this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRoleWithoutFunction;
					globalModule.gv_dsRole.Tables[0].AcceptChanges();
					this.cmdDelFunctionForRole.Enabled = false;
				}
				else
				{
					MessageBox.Show("Lỗi khi Xóa chức năng khỏi Role", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0004D548 File Offset: 0x0004B948
		private void cmdGetFunctionForRole_Click(object sender, EventArgs e)
		{
			clsRole sv_oRole = new clsRole();
			int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
			int sv_iFunctionID = Conversions.ToInteger(this.grdFunction[this.grdFunction.CurrentRowIndex, 1]);
			try
			{
				bool flag = sv_oRole.bUpdateFunctionForRole(sv_iRoleID, sv_iFunctionID);
				if (flag)
				{
					try
					{
						foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow sv_oDR = (DataRow)obj;
							bool flag2 = Operators.ConditionalCompareObjectEqual(sv_oDR["iRole"], sv_iRoleID, false);
							if (flag2)
							{
								sv_oDR["FK_iFunctionID"] = sv_iFunctionID;
								sv_oDR["sFunctionName"] = this.grdFunction[this.grdFunction.CurrentRowIndex, 2].ToString();
								sv_oDR["sDLLName"] = this.grdFunction[this.grdFunction.CurrentRowIndex, 3].ToString();
								sv_oDR["sFormName"] = this.grdFunction[this.grdFunction.CurrentRowIndex, 4].ToString();
								this.lblRoleName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sRoleName"]));
								this.lblFunctionName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sFunctionName"]));
								this.lblDLLName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sDLLName"]));
								this.lblFormName.Text = globalModule.IIF_VN(RuntimeHelpers.GetObjectValue(sv_oDR["sFormName"]));
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag2 = enumerator is IDisposable;
						if (flag2)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					this.tvwAdminSystem.SelectedNode.Tag = "LEAFROLES|" + Conversions.ToString(sv_iFunctionID) + "#" + Conversions.ToString(sv_iRoleID);
					this.txtFunctionID.Text = sv_iFunctionID.ToString();
					this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRole;
					this.cmdDelFunctionForRole.Enabled = true;
				}
				else
				{
					MessageBox.Show("Lỗi khi gắn chức năng cho Role", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0004D820 File Offset: 0x0004BC20
		private void cmdUp_Click(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					int iCurrRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
					int iChangeRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.PrevNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.PrevNode.Tag.ToString().IndexOf("#") + 1));
					TreeNode PreNode = (TreeNode)this.tvwAdminSystem.SelectedNode.PrevNode.Clone();
					TreeNode CurrNode = (TreeNode)this.tvwAdminSystem.SelectedNode.Clone();
					this.tvwAdminSystem.SelectedNode.Nodes.Clear();
					this.tvwAdminSystem.SelectedNode.PrevNode.Nodes.Clear();
					try
					{
						foreach (object obj in CurrNode.Nodes)
						{
							TreeNode oNode = (TreeNode)obj;
							this.tvwAdminSystem.SelectedNode.PrevNode.Nodes.Add(oNode);
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag = enumerator is IDisposable;
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					try
					{
						foreach (object obj2 in PreNode.Nodes)
						{
							TreeNode oNode2 = (TreeNode)obj2;
							this.tvwAdminSystem.SelectedNode.Nodes.Add(oNode2);
						}
					}
					finally
					{
						IEnumerator enumerator2;
						bool flag = enumerator2 is IDisposable;
						if (flag)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					object PreTag = RuntimeHelpers.GetObjectValue(PreNode.Tag);
					object CurrTag = RuntimeHelpers.GetObjectValue(CurrNode.Tag);
					string PreText = PreNode.Text;
					string CurrText = CurrNode.Text;
					this.tvwAdminSystem.SelectedNode.PrevNode.Tag = RuntimeHelpers.GetObjectValue(CurrTag);
					this.tvwAdminSystem.SelectedNode.PrevNode.Text = CurrText;
					this.tvwAdminSystem.SelectedNode.Tag = RuntimeHelpers.GetObjectValue(PreTag);
					this.tvwAdminSystem.SelectedNode.Text = PreText;
					this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.PrevNode;
					this.ChangeOrder(iCurrRoleID, iChangeRoleID);
					this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), e);
					this.ModifyToolBarButton();
					globalModule.gv_bRoleHasChanged = true;
				}
				catch (Exception ex)
				{
					globalModule.gv_bRoleHasChanged = false;
				}
			}
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0004DB2C File Offset: 0x0004BF2C
		private void cmdDown_Click(object sender, EventArgs e)
		{
			checked
			{
				try
				{
					int iCurrRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
					int iChangeRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.NextNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.NextNode.Tag.ToString().IndexOf("#") + 1));
					TreeNode _NextNode = (TreeNode)this.tvwAdminSystem.SelectedNode.NextNode.Clone();
					TreeNode CurrNode = (TreeNode)this.tvwAdminSystem.SelectedNode.Clone();
					this.tvwAdminSystem.SelectedNode.Nodes.Clear();
					this.tvwAdminSystem.SelectedNode.NextNode.Nodes.Clear();
					try
					{
						foreach (object obj in CurrNode.Nodes)
						{
							TreeNode oNode = (TreeNode)obj;
							this.tvwAdminSystem.SelectedNode.NextNode.Nodes.Add(oNode);
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag = enumerator is IDisposable;
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					try
					{
						foreach (object obj2 in _NextNode.Nodes)
						{
							TreeNode oNode2 = (TreeNode)obj2;
							this.tvwAdminSystem.SelectedNode.Nodes.Add(oNode2);
						}
					}
					finally
					{
						IEnumerator enumerator2;
						bool flag = enumerator2 is IDisposable;
						if (flag)
						{
							(enumerator2 as IDisposable).Dispose();
						}
					}
					object NextTag = RuntimeHelpers.GetObjectValue(_NextNode.Tag);
					object CurrTag = RuntimeHelpers.GetObjectValue(CurrNode.Tag);
					string NextText = _NextNode.Text;
					string CurrText = CurrNode.Text;
					this.tvwAdminSystem.SelectedNode.NextNode.Tag = RuntimeHelpers.GetObjectValue(CurrTag);
					this.tvwAdminSystem.SelectedNode.NextNode.Text = CurrText;
					this.tvwAdminSystem.SelectedNode.Tag = RuntimeHelpers.GetObjectValue(NextTag);
					this.tvwAdminSystem.SelectedNode.Text = NextText;
					this.tvwAdminSystem.SelectedNode = this.tvwAdminSystem.SelectedNode.NextNode;
					this.ChangeOrder(iCurrRoleID, iChangeRoleID);
					this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), e);
					this.ModifyToolBarButton();
					globalModule.gv_bRoleHasChanged = true;
				}
				catch (Exception ex)
				{
					globalModule.gv_bRoleHasChanged = false;
				}
			}
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0004DE30 File Offset: 0x0004C230
		private void ChangeOrder(int pv_iCurrRoleID, int pv_iChangeRoleID)
		{
			DataSet sv_ds = new DataSet();
			DataSet sv_ds2 = new DataSet();
			clsRole sv_oRole = new clsRole();
			try
			{
				sv_ds = sv_oRole.dsGetRoleInfor(pv_iCurrRoleID);
				sv_ds2 = sv_oRole.dsGetRoleInfor(pv_iChangeRoleID);
				bool flag = sv_ds != null & sv_ds2 != null;
				if (flag)
				{
					int iOrder = Conversions.ToInteger(sv_ds.Tables[0].Rows[0]["iOrder"]);
					int iOrder2 = Conversions.ToInteger(sv_ds2.Tables[0].Rows[0]["iOrder"]);
					try
					{
						foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow DR = (DataRow)obj;
							flag = Operators.ConditionalCompareObjectEqual(DR["iRole"], pv_iCurrRoleID, false);
							if (flag)
							{
								DR["iOrder"] = iOrder2;
								break;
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
					try
					{
						foreach (object obj2 in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow DR2 = (DataRow)obj2;
							flag = Operators.ConditionalCompareObjectEqual(DR2["iRole"], pv_iChangeRoleID, false);
							if (flag)
							{
								DR2["iOrder"] = iOrder;
								break;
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
					sv_oRole.UpdateOrder1(pv_iCurrRoleID, iOrder2);
					sv_oRole.UpdateOrder1(pv_iChangeRoleID, iOrder);
				}
				else
				{
					MessageBox.Show("Lỗi lấy thông tin để cập nhật Role. Liên hệ với người lập trình", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi lấy thông tin để cập nhật Role. Liên hệ với người lập trình", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0004E094 File Offset: 0x0004C494
		private void tvwAdminSystem_DragEnter(object sender, DragEventArgs e)
		{
			bool dataPresent = e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false);
			if (dataPresent)
			{
				bool flag = Strings.InStr(((TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode")).Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0;
				if (flag)
				{
					e.Effect = DragDropEffects.Copy;
				}
			}
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0004E0F8 File Offset: 0x0004C4F8
		private void tvwAdminSystem_ItemDrag(object sender, ItemDragEventArgs e)
		{
			try
			{
				bool flag = e.Button == MouseButtons.Left;
				if (flag)
				{
					bool flag2 = Strings.InStr(((TreeNode)e.Item).Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0;
					if (flag2)
					{
						this.DoDragDrop(RuntimeHelpers.GetObjectValue(e.Item), DragDropEffects.Copy | DragDropEffects.Move);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0004E17C File Offset: 0x0004C57C
		private void tvwAdminSystem_DragDrop(object sender, DragEventArgs e)
		{
			TreeNode DragNode = (TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode");
			clsRole _clsRole = new clsRole();
			bool flag = e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false);
			checked
			{
				if (flag)
				{
					Control control = (TreeView)sender;
					Point p = new Point(e.X, e.Y);
					Point pt = control.PointToClient(p);
					TreeNode DestinationNode = ((TreeView)sender).GetNodeAt(pt);
					this.mv_arrNode.Clear();
					this.getAllChildNode(DragNode);
					flag = (DestinationNode != null);
					if (flag)
					{
						bool flag2 = Strings.InStr(DragNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & Strings.InStr(DestinationNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & !this.bIsSubSystemNode(DragNode);
						if (flag2)
						{
							bool flag3 = DestinationNode != DragNode;
							if (flag3)
							{
								bool flag4 = DestinationNode != DragNode.Parent;
								if (flag4)
								{
									bool flag5 = !this.mv_arrNode.Contains(DestinationNode);
									if (flag5)
									{
										bool flag6 = this.bIsLeafRoleHasChild(DestinationNode);
										if (flag6)
										{
											bool gv_bAnnouceBeforeDropRole = globalModule.gv_bAnnouceBeforeDropRole;
											if (gv_bAnnouceBeforeDropRole)
											{
												bool flag7 = MessageBox.Show(string.Concat(new string[]
												{
													"Bạn có thực sự muốn thả Role ",
													DragNode.Text,
													" vào Role ",
													DestinationNode.Text,
													" không?"
												}), globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No;
												if (!flag7)
												{
													int intSourceRoleID = Conversions.ToInteger(DragNode.Tag.ToString().Substring(DragNode.Tag.ToString().IndexOf("#") + 1));
													int intSourceParentRoleID = Conversions.ToInteger(DestinationNode.Tag.ToString().Substring(DestinationNode.Tag.ToString().IndexOf("#") + 1));
													flag7 = (Operators.CompareString(this.txtFunctionID.Text.Trim(), string.Empty, false) == 0);
													if (flag7)
													{
														this.txtFunctionID.Text = "-1";
													}
													int iFuntionID = Conversions.ToInteger(this.txtFunctionID.Text);
													TreeNode TemNode = (TreeNode)((TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode", false)).Clone();
													flag7 = ((e.KeyState & 8) != 8);
													if (flag7)
													{
														this.UpdateAfterDragAndDrop(intSourceRoleID, intSourceParentRoleID, DestinationNode, DestinationNode.GetNodeCount(false) + 1, this.GetDataRow(intSourceRoleID), true);
														DragNode.Remove();
													}
													else
													{
														this.UpdateAfterDragAndDrop(intSourceRoleID, intSourceParentRoleID, DestinationNode, DestinationNode.GetNodeCount(false) + 1, this.GetDataRow(intSourceRoleID), false);
														TreeNode treeNode = TemNode;
														treeNode.Tag = "LEAFROLES|" + Conversions.ToString(iFuntionID) + "#" + Conversions.ToString(_clsRole.iGetNewestRole());
														this.RecursiveNode(TemNode, false);
													}
													DestinationNode.Nodes.Add(TemNode);
													globalModule.gv_bRoleHasChanged = true;
													flag7 = !this.mv_bLoading;
													if (flag7)
													{
														this.StatusBar1.Panels[2].Text = "  Đã kéo thả Role thành công  ";
													}
													this.tvwAdminSystem.SelectedNode = DestinationNode;
													DestinationNode.Expand();
												}
											}
											else
											{
												int intSourceRoleID = Conversions.ToInteger(DragNode.Tag.ToString().Substring(DragNode.Tag.ToString().IndexOf("#") + 1));
												int intSourceParentRoleID = Conversions.ToInteger(DestinationNode.Tag.ToString().Substring(DestinationNode.Tag.ToString().IndexOf("#") + 1));
												bool flag7 = Operators.CompareString(this.txtFunctionID.Text.Trim(), string.Empty, false) == 0;
												if (flag7)
												{
													this.txtFunctionID.Text = "-1";
												}
												int iFuntionID = Conversions.ToInteger(this.txtFunctionID.Text);
												TreeNode TemNode = (TreeNode)((TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode", false)).Clone();
												flag7 = ((e.KeyState & 8) != 8);
												if (flag7)
												{
													this.UpdateAfterDragAndDrop(intSourceRoleID, intSourceParentRoleID, DestinationNode, DestinationNode.GetNodeCount(false) + 1, this.GetDataRow(intSourceRoleID), true);
													DragNode.Remove();
												}
												else
												{
													this.UpdateAfterDragAndDrop(intSourceRoleID, intSourceParentRoleID, DestinationNode, DestinationNode.GetNodeCount(false) + 1, this.GetDataRow(intSourceRoleID), false);
													TreeNode treeNode2 = TemNode;
													treeNode2.Tag = "LEAFROLES|" + Conversions.ToString(iFuntionID) + "#" + Conversions.ToString(_clsRole.iGetNewestRole());
													this.RecursiveNode(TemNode, false);
												}
												DestinationNode.Nodes.Add(TemNode);
												globalModule.gv_bRoleHasChanged = true;
												flag7 = !this.mv_bLoading;
												if (flag7)
												{
													this.StatusBar1.Panels[2].Text = "  Đã kéo thả Role thành công  ";
												}
												this.tvwAdminSystem.SelectedNode = DestinationNode;
												DestinationNode.Expand();
											}
										}
										else
										{
											bool flag7 = !this.mv_bLoading;
											if (flag7)
											{
												this.StatusBar1.Panels[2].Text = "  Không thực hiện kéo thả vì Node nguồn là LeafNode  ";
											}
										}
									}
									else
									{
										bool flag7 = !this.mv_bLoading;
										if (flag7)
										{
											this.StatusBar1.Panels[2].Text = "  Không thực hiện kéo thả vì Node được kéo thả có cấp cao hơn Node đích";
										}
									}
								}
								else
								{
									bool flag7 = !this.mv_bLoading;
									if (flag7)
									{
										this.StatusBar1.Panels[2].Text = "  Đã kéo thả Role thành công  ";
									}
								}
							}
							else
							{
								bool flag7 = !this.mv_bLoading;
								if (flag7)
								{
									this.StatusBar1.Panels[2].Text = "  Không được kéo thả Node phân hệ  ";
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0004E748 File Offset: 0x0004CB48
		private void UpdateAfterDragAndDrop(int pv_iSourceRoleID, int pv_iDesRole, TreeNode pv_oDesNode, int pv_intOrder, DataRow pv_DR, bool pv_bCut)
		{
			try
			{
				if (pv_bCut)
				{
					try
					{
						foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow sv_oDR = (DataRow)obj;
							bool flag = Operators.ConditionalCompareObjectEqual(sv_oDR["iRole"], pv_iSourceRoleID, false);
							if (flag)
							{
								sv_oDR["iParentRole"] = pv_iDesRole;
								sv_oDR["iOrder"] = pv_intOrder;
								break;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag = enumerator is IDisposable;
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
					globalModule.gv_dsRole.Tables[0].AcceptChanges();
				}
				clsRole _clsRole = new clsRole();
				_clsRole.UpdateAfterDragAndDrop(pv_iSourceRoleID, pv_iDesRole, pv_intOrder, pv_DR, pv_bCut);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0004E860 File Offset: 0x0004CC60
		private void RecursiveNode(TreeNode pv_oSourceNode, bool pv_bCut)
		{
			checked
			{
				try
				{
					try
					{
						foreach (object obj in pv_oSourceNode.Nodes)
						{
							TreeNode oNode = (TreeNode)obj;
							clsRole _clsRole = new clsRole();
							int intSourceRoleID = Conversions.ToInteger(oNode.Tag.ToString().Substring(oNode.Tag.ToString().IndexOf("#") + 1));
							int intSourceParentRoleID = Conversions.ToInteger(pv_oSourceNode.Tag.ToString().Substring(pv_oSourceNode.Tag.ToString().IndexOf("#") + 1));
							this.UpdateAfterDragAndDrop(intSourceRoleID, intSourceParentRoleID, pv_oSourceNode, this.intGetOrderOfNode(pv_oSourceNode, oNode), this.GetDataRow(intSourceRoleID), pv_bCut);
							oNode.Tag = Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("LEAFROLES|", this.GetDataRow(_clsRole.iGetNewestRole())["FK_iFunctionID"]), "#"), _clsRole.iGetNewestRole());
							this.RecursiveNode(oNode, pv_bCut);
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag = enumerator is IDisposable;
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0004E9D4 File Offset: 0x0004CDD4
		private bool bIsLeafRoleHasChild(TreeNode pv_oNode)
		{
			return Strings.InStr(pv_oNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & this.bhasNoFunction(pv_oNode);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0004EA1C File Offset: 0x0004CE1C
		private bool bIsLeafRole(TreeNode pv_oNode)
		{
			return Strings.InStr(pv_oNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & pv_oNode.GetNodeCount(false) == 0 & this.bhasNoFunction(pv_oNode);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0004EA6C File Offset: 0x0004CE6C
		private bool bIsSubSystemNode(TreeNode pv_oNode)
		{
			return Operators.ConditionalCompareObjectEqual(pv_oNode.Parent.Tag, "ROOTROLE#-2", false);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0004EAA4 File Offset: 0x0004CEA4
		private bool bhasNoFunction(TreeNode pv_oNode)
		{
			bool bhasNoFunction;
			try
			{
				int fv_iRole = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(checked(pv_oNode.Tag.ToString().IndexOf("#") + 1)));
				bool flag;
				int fv_iFuntionID;
				try
				{
					foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
					{
						DataRow fv_oDR = (DataRow)obj;
						flag = Operators.ConditionalCompareObjectEqual(fv_oDR["iRole"], fv_iRole, false);
						if (flag)
						{
							fv_iFuntionID = Conversions.ToInteger(fv_oDR["FK_iFunctionID"]);
							break;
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
				flag = (fv_iFuntionID == -1);
				if (flag)
				{
					bhasNoFunction = true;
				}
				else
				{
					bhasNoFunction = false;
				}
			}
			catch (Exception ex)
			{
				bhasNoFunction = true;
			}
			return bhasNoFunction;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0004EBC0 File Offset: 0x0004CFC0
		private int intGetOrderOfNode(TreeNode pv_oParentNode, TreeNode pv_oChildNode)
		{
			int fv_intReVal = 0;
			checked
			{
				int intGetOrderOfNode;
				try
				{
					try
					{
						foreach (object obj in pv_oParentNode.Nodes)
						{
							TreeNode oNode = (TreeNode)obj;
							bool flag = Operators.ConditionalCompareObjectEqual(oNode.Tag, pv_oChildNode.Tag, false);
							if (flag)
							{
								intGetOrderOfNode = fv_intReVal + 1;
								break;
							}
							fv_intReVal++;
						}
					}
					finally
					{
						IEnumerator enumerator;
						bool flag = enumerator is IDisposable;
						if (flag)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
				}
				return intGetOrderOfNode;
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0004EC78 File Offset: 0x0004D078
		private DataRow GetDataRow(int pv_iRoleID)
		{
			DataRow GetDataRow;
			try
			{
				foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
				{
					DataRow fv_DR = (DataRow)obj;
					bool flag = Operators.ConditionalCompareObjectEqual(fv_DR["iRole"], pv_iRoleID, false);
					if (flag)
					{
						GetDataRow = fv_DR;
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag = enumerator is IDisposable;
				if (flag)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return GetDataRow;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0004ED10 File Offset: 0x0004D110
		private void TabCtr_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.mv_intTabIndex = this.TabCtr.SelectedTab.TabIndex;
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0004ED2C File Offset: 0x0004D12C
		private void TabControl2_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.mv_intGroupTabIndex = this.TabControl2.SelectedTab.TabIndex;
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0004ED48 File Offset: 0x0004D148
		private void getAllChildNode(TreeNode pv_oNode)
		{
			try
			{
				try
				{
					foreach (object obj in pv_oNode.Nodes)
					{
						TreeNode oNode = (TreeNode)obj;
						this.mv_arrNode.Add(oNode);
						this.getAllChildNode(oNode);
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag = enumerator is IDisposable;
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x0004EDE4 File Offset: 0x0004D1E4
		private void UpdateOrderOfAllNextNodes(TreeNode pv_oNode)
		{
			try
			{
				bool flag = pv_oNode.NextNode != null;
				if (flag)
				{
					int intRoleID = Conversions.ToInteger(pv_oNode.NextNode.Tag.ToString().Substring(checked(pv_oNode.NextNode.Tag.ToString().IndexOf("#") + 1)));
					try
					{
						foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow DR = (DataRow)obj;
							flag = Operators.ConditionalCompareObjectEqual(DR["iRole"], intRoleID, false);
							if (flag)
							{
								DR["iOrder"] = Operators.SubtractObject(DR["iOrder"], 1);
								clsRole sv_oRole = new clsRole();
								sv_oRole.UpdateOrder1(intRoleID, Conversions.ToInteger(DR["iOrder"]));
								break;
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
					this.UpdateOrderOfAllNextNodes(pv_oNode.NextNode);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0004EF58 File Offset: 0x0004D358
		private void getShortCutKey()
		{
			checked
			{
				try
				{
					Type en = typeof(Shortcut);
					int i = 0;
					this.CboName.Items.Clear();
					this.CboValue.Items.Clear();
					foreach (string s in Enum.GetNames(en))
					{
						this.CboName.Items.Add(Operators.ConcatenateObject(s + "-", Enum.GetValues(en).GetValue(i)));
						i++;
					}
					int num = 0;
					int num2 = this.CboName.Items.Count - 1;
					int j = num;
					for (;;)
					{
						int num3 = j;
						int num4 = num2;
						if (num3 > num4)
						{
							break;
						}
						this.CboValue.Items.Add(this.CboName.Items[j].ToString().Substring(this.CboName.Items[j].ToString().IndexOf("-") + 1));
						this.CboName.Items[j] = this.CboName.Items[j].ToString().Substring(0, this.CboName.Items[j].ToString().IndexOf("-"));
						j++;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x0004F0E8 File Offset: 0x0004D4E8
		private void CboName_SelectedIndexChanged(object sender, EventArgs e)
		{
			bool flag = this.CboValue.Items.Count == this.CboName.Items.Count;
			if (flag)
			{
				bool flag2 = sender.Equals(this.CboName);
				if (flag2)
				{
					this.CboValue.SelectedIndex = this.CboName.SelectedIndex;
				}
				else
				{
					this.CboName.SelectedIndex = this.CboValue.SelectedIndex;
				}
				clsRole _Role = new clsRole();
				int sv_iRole = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
				flag2 = _Role.bUpdateField("Sys_ROLES", "intShortCutKey=" + Conversions.ToString(Conversions.ToInteger(this.CboValue.SelectedItem)), "iRole=" + Conversions.ToString(sv_iRole));
				if (flag2)
				{
					try
					{
						foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							flag = (Conversions.ToInteger(dr["iRole"]) == sv_iRole);
							if (flag)
							{
								dr["intShortCutKey"] = Conversions.ToInteger(this.CboValue.SelectedItem);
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
					globalModule.gv_dsRole.Tables[0].AcceptChanges();
				}
				else
				{
					MessageBox.Show("Lỗi cập nhật phím tắt cho Role.", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x0004F2C8 File Offset: 0x0004D6C8
		private void picIcon_MouseDown(object sender, MouseEventArgs e)
		{
			OpenFileDialog openDiag = new OpenFileDialog();
			try
			{
				bool flag = e.Button == MouseButtons.Left;
				if (flag)
				{
					openDiag.Title = "Chọn biểu tượng cho Menu";
					openDiag.Filter = "Icon|*.ico|Gif|*.gif|Jpg|*.Jpg|Bmp|*.Bmp|PNG|*.PNG";
					flag = (openDiag.ShowDialog() == DialogResult.OK);
					if (flag)
					{
						this.picIcon.Image = Image.FromFile(openDiag.FileName);
						clsRole _Role = new clsRole();
						int sv_iRole = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
						flag = _Role.bUpdateField("Sys_ROLES", "sIconPath=N'" + Path.GetFileName(openDiag.FileName) + "'", "iRole=" + Conversions.ToString(sv_iRole));
						if (flag)
						{
							try
							{
								foreach (object obj in globalModule.gv_dsRole.Tables[0].Rows)
								{
									DataRow dr = (DataRow)obj;
									bool flag2 = Conversions.ToInteger(dr["iRole"]) == sv_iRole;
									if (flag2)
									{
										dr["sIconPath"] = Path.GetFileName(openDiag.FileName);
										break;
									}
								}
							}
							finally
							{
								IEnumerator enumerator;
								bool flag2 = enumerator is IDisposable;
								if (flag2)
								{
									(enumerator as IDisposable).Dispose();
								}
							}
							globalModule.gv_dsRole.Tables[0].AcceptChanges();
						}
						else
						{
							MessageBox.Show("Lỗi cập nhật Icon cho Role.", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Icon bạn vừa chọn không sử dụng được. Mời bạn chọn lại!", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x0004F4D8 File Offset: 0x0004D8D8
		private void cmdIcon_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x0004F4DC File Offset: 0x0004D8DC
		private void _DeleteBranch(TreeNode pv_oNode, ref int intCount)
		{
			try
			{
				this.Cursor = Cursors.WaitCursor;
				string s = this.grdRolesForUsers.CaptionText;
				this.StatusBarPanel3.Text = "Đang xóa quyền của người dùng...";
				int sv_iRole = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(checked(pv_oNode.Tag.ToString().IndexOf("#") + 1)));
				globalModule.gv_objTrans = globalVariables.SqlConn.BeginTransaction();
				bool flag = this._DeleteAllChildRoles(sv_iRole, ref intCount);
				if (flag)
				{
					MessageBox.Show("Đã xóa Role " + pv_oNode.Text + " và tất cả các Role con của nó", "Tổng số " + intCount.ToString() + " Role bị xóa", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					globalModule.gv_dsRole.Tables[0].AcceptChanges();
					globalModule.gv_objTrans.Commit();
				}
				else
				{
					globalModule.gv_objTrans.Rollback();
					MessageBox.Show("Lỗi xóa Role", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					this.Cursor = Cursors.Default;
				}
				this.Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
				Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0004F638 File Offset: 0x0004DA38
		private bool _DeleteAllChildRoles(int pv_iRole, ref int intCount)
		{
			clsRole sv_oClsRole = new clsRole();
			checked
			{
				bool _DeleteAllChildRoles;
				try
				{
					DataRow[] sv_oDR = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(pv_iRole) + " OR iParentRole=" + Conversions.ToString(pv_iRole));
					int num = 0;
					int num2 = sv_oDR.Length - 1;
					int sv_iCount = num;
					for (;;)
					{
						int num3 = sv_iCount;
						int num4 = num2;
						if (num3 > num4)
						{
							goto Block_5;
						}
						int sv_iRoleID = Conversions.ToInteger(sv_oDR[sv_iCount]["iRole"]);
						bool flag = !this._bDeleteBranch(sv_iRoleID);
						if (flag)
						{
							break;
						}
						intCount++;
						globalModule.gv_dsRole.Tables[0].Rows.Remove(sv_oDR[sv_iCount]);
						flag = (sv_iRoleID != pv_iRole);
						if (flag)
						{
							this._DeleteAllChildRoles(sv_iRoleID, ref intCount);
						}
						sv_iCount++;
					}
					return false;
					Block_5:
					_DeleteAllChildRoles = true;
				}
				catch (Exception ex)
				{
					globalModule.gv_objTrans.Rollback();
					_DeleteAllChildRoles = false;
				}
				return _DeleteAllChildRoles;
			}
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0004F740 File Offset: 0x0004DB40
		private void SearchFunctionOnTreeView(string pv_sFunctionName)
		{
			try
			{
				foreach (object obj in this.tvwAdminSystem.Nodes[0].Nodes[2].Nodes)
				{
					TreeNode oNode = (TreeNode)obj;
					bool flag = Operators.CompareString(oNode.Text.ToUpper(), pv_sFunctionName.ToUpper(), false) == 0;
					if (flag)
					{
						this.tvwAdminSystem.SelectedNode = oNode;
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag = enumerator is IDisposable;
				if (flag)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0004F7F0 File Offset: 0x0004DBF0
		private void SearchParamOnTreeView(string pv_sParamName)
		{
			try
			{
				foreach (object obj in this.tvwAdminSystem.Nodes[0].Nodes[4].Nodes)
				{
					TreeNode oNode = (TreeNode)obj;
					bool flag = Operators.CompareString(oNode.Text.ToUpper(), pv_sParamName.ToUpper(), false) == 0;
					if (flag)
					{
						this.tvwAdminSystem.SelectedNode = oNode;
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag = enumerator is IDisposable;
				if (flag)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0004F8A0 File Offset: 0x0004DCA0
		private void tvwAdminSystem_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			bool flag = keyCode == Keys.F3;
			if (flag)
			{
				this.SearchStart();
			}
			else
			{
				flag = (keyCode == Keys.Down);
				if (flag)
				{
					bool flag2 = e.Modifiers == Keys.Control;
					if (flag2)
					{
						bool flag3 = Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0;
						if (flag3)
						{
							this.cmdDown_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
						}
					}
				}
				else
				{
					bool flag3 = keyCode == Keys.Up;
					if (flag3)
					{
						bool flag2 = e.Modifiers == Keys.Control;
						if (flag2)
						{
							flag = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0);
							if (flag)
							{
								this.cmdUp_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
							}
						}
					}
					else
					{
						flag3 = (keyCode == Keys.D);
						if (flag3)
						{
							bool flag2 = e.Modifiers == Keys.Control;
							if (flag2)
							{
								flag = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0);
								if (flag)
								{
									bool flag4 = !this.tvwAdminSystem.SelectedNode.Parent.Tag.ToString().Trim().Equals("ROOTROLE#-2");
									if (flag4)
									{
										bool flag5 = MessageBox.Show("Bạn có muốn xóa Role " + this.tvwAdminSystem.SelectedNode.Text + " và các Role con của nó không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
										if (flag5)
										{
											int intRoleCount = 0;
											this.UpdateOrderOfAllNextNodes(this.tvwAdminSystem.SelectedNode);
											this._DeleteBranch(this.tvwAdminSystem.SelectedNode, ref intRoleCount);
											globalModule.gv_bRoleHasChanged = true;
											globalModule.gv_bChangeToolBar = true;
											this.tvwAdminSystem.SelectedNode.Remove();
											flag5 = globalModule.gv_bChangeToolBar;
											if (flag5)
											{
												Application.DoEvents();
												this.RefreshToolBar();
												globalModule.gv_bChangeToolBar = false;
											}
										}
									}
								}
								else
								{
									bool flag5 = Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFFUNCTIONS#", CompareMethod.Binary) > 0;
									if (flag5)
									{
										this.DeleteFunction_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
									}
									else
									{
										flag5 = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "NODEPARAM", CompareMethod.Binary) > 0);
										if (flag5)
										{
											this.DeleteParam(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
										}
										else
										{
											flag5 = (Strings.InStr(this.tvwAdminSystem.SelectedNode.Tag.ToString().ToUpper(), "LEAFUSER#", CompareMethod.Binary) > 0);
											if (flag5)
											{
												this.DeleteUser_Click(RuntimeHelpers.GetObjectValue(sender), new EventArgs());
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0004FB88 File Offset: 0x0004DF88
		private void SearchStart()
		{
			frmSearchTree sv_oForm = new frmSearchTree();
			this.mv_bFound = false;
			TreeNode oNode = this.tvwAdminSystem.SelectedNode;
			string sTag = oNode.Tag.ToString().ToUpper();
			string sSeachType = string.Empty;
			string sStatus = string.Empty;
			string sNotFound = "";
			bool flag = Strings.InStr(sTag, "QTHT", CompareMethod.Binary) > 0;
			if (flag)
			{
				sStatus = "Tìm kiếm trên toàn cây";
				sSeachType = "QTHT";
				sNotFound = "Không tìm được Node nào trên cây có giá trị: ";
			}
			else
			{
				flag = (Strings.InStr(sTag, "USER", CompareMethod.Binary) > 0);
				if (flag)
				{
					sSeachType = "USER";
					sStatus = "Tìm kiếm người dùng";
					sNotFound = "Không tìm thấy người dùng: ";
				}
				else
				{
					flag = (Strings.InStr(sTag, "FUNCTION", CompareMethod.Binary) > 0);
					if (flag)
					{
						sSeachType = "FUNCTION";
						sNotFound = "Không tìm thấy chức năng: ";
						sStatus = "Tìm kiếm chức năng";
					}
					else
					{
						flag = (Strings.InStr(sTag, "ROLE", CompareMethod.Binary) > 0);
						if (flag)
						{
							sSeachType = "ROLE";
							sNotFound = "Không tìm thấy Role: ";
							sStatus = "Tìm kiếm Role";
						}
						else
						{
							flag = (Strings.InStr(sTag, "PARAM", CompareMethod.Binary) > 0);
							if (flag)
							{
								sSeachType = "PARAM";
								sNotFound = "Không tìm thấy tham số: ";
								sStatus = "Tìm kiếm tham số";
							}
						}
					}
				}
			}
			sv_oForm.lblStatus.Text = sStatus;
			sv_oForm.mv_sOldStatus = sStatus;
			sv_oForm.Text = sStatus;
			flag = (Operators.CompareString(sSeachType, "QTHT", false) == 0);
			if (flag)
			{
				sv_oForm.chkSearchBranch.Visible = false;
			}
			else
			{
				sv_oForm.chkSearchBranch.Visible = true;
			}
			sv_oForm.ShowDialog();
			flag = sv_oForm.mv_bHasSearch;
			if (flag)
			{
				this.SearchTree(sv_oForm.chkSearchBranch.Checked, sSeachType, sv_oForm.mv_bSearchLike, sv_oForm.mv_sValue);
				flag = !sv_oForm.chkSearchBranch.Checked;
				if (flag)
				{
					sNotFound = "Không tìm được Node nào trên cây có giá trị: ";
				}
				flag = !this.mv_bFound;
				if (flag)
				{
					MessageBox.Show(sNotFound + sv_oForm.mv_sValue, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0004FD7C File Offset: 0x0004E17C
		private void SearchTree(bool pv_bSeachBranch, string pv_sSearchType, bool pv_bSearchLike, string pv_sValue)
		{
			try
			{
				bool flag = !pv_bSeachBranch;
				if (flag)
				{
					this.SearchNode(this.tvwAdminSystem.Nodes[0], Conversions.ToString(pv_bSearchLike), pv_sValue);
				}
				else
				{
					flag = (Operators.CompareString(pv_sSearchType, "QTHT", false) == 0);
					if (flag)
					{
						this.SearchNode(this.tvwAdminSystem.Nodes[0], Conversions.ToString(pv_bSearchLike), pv_sValue);
					}
					else
					{
						flag = (Operators.CompareString(pv_sSearchType, "USER", false) == 0);
						if (flag)
						{
							this.SearchNode(this.tvwAdminSystem.Nodes[0].Nodes[1], Conversions.ToString(pv_bSearchLike), pv_sValue);
						}
						else
						{
							flag = (Operators.CompareString(pv_sSearchType, "FUNCTION", false) == 0);
							if (flag)
							{
								this.SearchNode(this.tvwAdminSystem.Nodes[0].Nodes[2], Conversions.ToString(pv_bSearchLike), pv_sValue);
							}
							else
							{
								flag = (Operators.CompareString(pv_sSearchType, "ROLE", false) == 0);
								if (flag)
								{
									this.SearchNode(this.tvwAdminSystem.Nodes[0].Nodes[3], Conversions.ToString(pv_bSearchLike), pv_sValue);
								}
								else
								{
									flag = (Operators.CompareString(pv_sSearchType, "PARAM", false) == 0);
									if (flag)
									{
										this.SearchNode(this.tvwAdminSystem.Nodes[0].Nodes[4], Conversions.ToString(pv_bSearchLike), pv_sValue);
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

		// Token: 0x06000756 RID: 1878 RVA: 0x0004FF34 File Offset: 0x0004E334
		private void SearchNode(TreeNode pv_oNode, string pv_sSearchLike, string pv_sValue)
		{
			try
			{
				foreach (object obj in pv_oNode.Nodes)
				{
					TreeNode oNode = (TreeNode)obj;
					bool flag = Conversions.ToBoolean(pv_sSearchLike);
					bool flag2;
					if (flag)
					{
						flag2 = (Strings.InStr(oNode.Text.ToUpper(), pv_sValue.ToUpper(), CompareMethod.Binary) > 0 & !this.mv_bFound);
						if (flag2)
						{
							this.tvwAdminSystem.SelectedNode = oNode;
							this.mv_bFound = true;
							break;
						}
					}
					else
					{
						flag2 = (Operators.CompareString(oNode.Text.Trim().ToUpper(), pv_sValue.ToUpper(), false) == 0 & !this.mv_bFound);
						if (flag2)
						{
							this.tvwAdminSystem.SelectedNode = oNode;
							this.mv_bFound = true;
							break;
						}
					}
					flag2 = !this.mv_bFound;
					if (flag2)
					{
						this.SearchNode(oNode, pv_sSearchLike, pv_sValue);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				bool flag2 = enumerator is IDisposable;
				if (flag2)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00050050 File Offset: 0x0004E450
		private void picSubSystem_Click(object sender, EventArgs e)
		{
			clsRole sv_clsRole = new clsRole();
			OpenFileDialog fileDiag = new OpenFileDialog();
			try
			{
				bool flag = fileDiag.ShowDialog() == DialogResult.OK;
				if (flag)
				{
					int sv_iRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(checked(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
					flag = sv_clsRole.bUpdateImgPath(sv_iRoleID, "sImgPath", fileDiag.FileName);
					if (flag)
					{
						this.picSubSystem.Image = Image.FromFile(fileDiag.FileName);
						globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID))[0]["sImgPath"] = fileDiag.FileName;
						globalModule.gv_dsRole.Tables[0].AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00050160 File Offset: 0x0004E560
		private void ShowCollection(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.TabControl1.SelectedIndex != 1;
				if (flag)
				{
					this.TabControl1.SelectedIndex = 1;
				}
				frm_TbrProperty sv_oForm = new frm_TbrProperty();
				sv_oForm.ShowDialog();
				flag = globalModule.gv_bChangeToolBar;
				if (flag)
				{
					Application.DoEvents();
					this.RefreshToolBar();
					globalModule.gv_bChangeToolBar = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x000501E0 File Offset: 0x0004E5E0
		private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
			try
			{
				switch (((TabControl)sender).SelectedIndex)
				{
				case 1:
					try
					{
						bool gv_bChangeToolBar = globalModule.gv_bChangeToolBar;
						if (gv_bChangeToolBar)
						{
							Application.DoEvents();
							this.RefreshToolBar();
							globalModule.gv_bChangeToolBar = false;
						}
					}
					catch (Exception ex)
					{
					}
					break;
				}
			}
			catch (Exception ex2)
			{
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00050274 File Offset: 0x0004E674
		private void RefreshToolBar()
		{
			ImageList _Img = new ImageList();
			checked
			{
				try
				{
					this.lblLoading.Text = "Removing old ToolBar...";
					this.lblLoading.Refresh();
					this.tbrforSubSys.ButtonClick -= this._ClickTbr;
					this.ms_GetAllToolBarButton(globalModule.gv_intSubSysID);
					bool flag = this.mv_dsIconPathForToolBarButton.Tables.Count > 0;
					if (flag)
					{
						this.mv_dsIconPathForToolBarButton.Tables[0].Clear();
					}
					this.mv_objImgForToolBarButton.Clear();
					try
					{
						int num = 0;
						int num2 = _Img.Images.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							_Img.Images.RemoveAt(0);
							i++;
						}
					}
					catch (Exception ex)
					{
					}
					this.mv_dsIconPathForToolBarButton = this.ms_dsIconList("Sys_TOOLBARBUTTON");
					int num5 = 0;
					int num6 = this.mv_dsIconPathForToolBarButton.Tables[0].Rows.Count - 1;
					int j = num5;
					for (;;)
					{
						int num7 = j;
						int num4 = num6;
						if (num7 > num4)
						{
							break;
						}
						flag = File.Exists(Conversions.ToString(this.mv_dsIconPathForToolBarButton.Tables[0].Rows[j]["sIconPath"]));
						if (flag)
						{
							try
							{
								_Img.Images.Add(Image.FromFile(Conversions.ToString(this.mv_dsIconPathForToolBarButton.Tables[0].Rows[j]["sIconPath"])));
							}
							catch (Exception ex2)
							{
							}
							this.mv_objImgForToolBarButton.Add(RuntimeHelpers.GetObjectValue(this.mv_dsIconPathForToolBarButton.Tables[0].Rows[j]["sIconPath"]));
						}
						j++;
					}
					this.tbrforSubSys.ImageList = null;
					this.tbrforSubSys.ImageList = _Img;
					this.lblLoading.Text = "Building new ToolBar...";
					this.lblLoading.Refresh();
					this.BuildToolBarButtons(globalModule.gv_intSubSysID);
					Application.DoEvents();
					this.lblLoading.Text = "DoubleClick here to show Toolbar Collection";
					this.lblLoading.Refresh();
					this.tbrforSubSys.ButtonClick += this._ClickTbr;
				}
				catch (Exception ex3)
				{
				}
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00050534 File Offset: 0x0004E934
		private void _ClickTbr(object sender, ToolBarButtonClickEventArgs e)
		{
			try
			{
				bool flag = ((ToolBarBtn)e.Button).DropDownMenu == null;
				if (flag)
				{
					this.ms_InvokeForm(((ToolBarBtn)e.Button).mv_sAssemblyName, ((ToolBarBtn)e.Button).mv_sDLLName, ((ToolBarBtn)e.Button).mv_sFormName, ((ToolBarBtn)e.Button).mv_sParameterList, ((ToolBarBtn)e.Button).mv_sRoleName);
				}
			}
			catch (Exception ex)
			{
				throw ex;
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000505D8 File Offset: 0x0004E9D8
		public void ms_InvokeForm(string pv_sAssemblyName, string pv_sDLLName, string pv_sFormName, string pv_sParameterList, string pv_sText)
		{
			try
			{
				string s = "Bạn đang thực hiện chức năng: " + pv_sText + "\r\n";
				bool flag = pv_sFormName.Trim().Equals(string.Empty);
				if (flag)
				{
					MessageBox.Show("Chưa gán Role cho nút này hoặc Role ứng với nút này chưa được gán chức năng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					s += "Các thông số cụ thể như sau: \r\n";
					s = s + "1.Tên DLL: " + pv_sDLLName + "\r\n";
					s = s + "2.Tên Form: " + pv_sFormName + "\r\n";
					s = Conversions.ToString(Operators.ConcatenateObject(s, Operators.ConcatenateObject("3.Danh sách tham số đầu vào của Form: ", Interaction.IIf(pv_sParameterList.Trim().Equals(string.Empty), "Không có", pv_sParameterList))));
					MessageBox.Show(s, "Chức năng", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Chưa gán Role cho nút này hoặc Role ứng với nút này chưa được gán chức năng", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000506D0 File Offset: 0x0004EAD0
		private DataSet ms_dsIconList(string pv_sTableName = "Sys_ROLES")
		{
			DataSet fv_ds = new DataSet();
			DataSet ms_dsIconList;
			try
			{
				string fv_sSql = "SELECT distinct sIconPath  FROM " + pv_sTableName + " WHERE sIconPath is not NUll AND  sIconPath<>N'UNKNOWN'";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(fv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(fv_ds, "Sys_ROLES");
				ms_dsIconList = fv_ds;
			}
			catch (Exception ex)
			{
			}
			return ms_dsIconList;
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00050738 File Offset: 0x0004EB38
		private void ms_GetAllToolBarButton(int pv_intSubSysID)
		{
			clsUser sv_oUser = new clsUser();
			try
			{
				this.mv_oDSForToolBarButton.Clear();
				string sv_sSql = "SELECT RFU.intOrder,RFU.intDisplayText, RFU.intStyle,RFU.sIconPath,RFU.FP_intRoleID,RFU.intRolePerformed,RFU.sText,RFU.sTTT,R.iOrder,R.intShortCutKey,R.sRoleName,R.sEngRoleName,F.sDLLName,F.sFormName,F.sAssemblyName,sParameterList,ISNull(F.bEnable,1) bEnable, R.sImgPath  from Sys_ToolBarButton RFU LEFT JOIN Sys_ROLES R  ON R.iRole=RFU.intRolePerformed LEFT JOIN Sys_FUNCTIONS F ON R.FK_iFunctionID=F.PK_iID  WHERE RFU.FP_intRoleID=" + Conversions.ToString(pv_intSubSysID) + " ORDER BY RFU.intOrder";
				SqlDataAdapter sv_oDA = new SqlDataAdapter(sv_sSql, globalVariables.SqlConn);
				sv_oDA.Fill(this.mv_oDSForToolBarButton, "Sys_ROLES");
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x000507B0 File Offset: 0x0004EBB0
		public void BuildToolBarButtons(int pv_iSubSystemID)
		{
			DVC_ToolBarButton sv_oDVCTbrBtn = new DVC_ToolBarButton();
			checked
			{
				try
				{
					try
					{
						int num = 0;
						int num2 = this.tbrforSubSys.Buttons.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							this.tbrforSubSys.Buttons.RemoveAt(0);
							i++;
						}
					}
					catch (Exception ex)
					{
					}
					sv_oDVCTbrBtn.mv_DS = globalModule.gv_dsRole;
					int num5 = 0;
					int num6 = this.mv_oDSForToolBarButton.Tables[0].Rows.Count - 1;
					int j = num5;
					for (;;)
					{
						int num7 = j;
						int num4 = num6;
						if (num7 > num4)
						{
							break;
						}
						DVC_ToolBarButton dvc_ToolBarButton = sv_oDVCTbrBtn;
						string pv_sRoleName = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sRoleName"]));
						string pv_sText = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sText"]));
						string pv_sToolTipText = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sTTT"]));
						int pv_iRole = Conversions.ToInteger(this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["intRolePerformed"])));
						string pv_sDLLName = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sDLLName"]));
						string pv_sFormName = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sFormName"]));
						string pv_sAssemblyName = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sAssemblyName"]));
						string pv_sParameterList = this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sParameterList"]));
						ImageList pv_oImgList = this.mv_objImageListForToolBarButton;
						string pv_sIconPath = Conversions.ToString(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sIconPath"]);
						int pv_intIgmIndex = Conversions.ToInteger(this.intGetImgIndexForToolBarButton(this.IsNull_VN(RuntimeHelpers.GetObjectValue(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["sIconPath"]))));
						int pv_intStyle = Conversions.ToInteger(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["intStyle"]);
						ToolBar tbrforSubSys = this.tbrforSubSys;
						ToolBarBtn toolBarButton = dvc_ToolBarButton.GetToolBarButton(pv_sRoleName, pv_sText, pv_sToolTipText, pv_iRole, pv_sDLLName, pv_sFormName, pv_sAssemblyName, pv_sParameterList, pv_oImgList, pv_sIconPath, pv_intIgmIndex, pv_intStyle, ref tbrforSubSys, Conversions.ToBoolean(Interaction.IIf(Operators.ConditionalCompareObjectEqual(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["intDisplayText"], 0, false), false, true)));
						this.tbrforSubSys = tbrforSubSys;
						ToolBarBtn sv_otbrBtn = toolBarButton;
						bool flag = !Conversions.ToBoolean(this.mv_oDSForToolBarButton.Tables[0].Rows[j]["bEnable"]);
						if (flag)
						{
							sv_otbrBtn.Enabled = false;
						}
						j++;
					}
				}
				catch (Exception ex2)
				{
				}
			}
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00050B74 File Offset: 0x0004EF74
		private object intGetImgIndexForToolBarButton(string pv_sIconPath)
		{
			checked
			{
				object intGetImgIndexForToolBarButton;
				try
				{
					int num = 0;
					int num2 = this.mv_objImgForToolBarButton.Count - 1;
					int i = num;
					for (;;)
					{
						int num3 = i;
						int num4 = num2;
						if (num3 > num4)
						{
							goto Block_3;
						}
						bool flag = Operators.ConditionalCompareObjectEqual(this.mv_objImgForToolBarButton[i], pv_sIconPath, false);
						if (flag)
						{
							break;
						}
						i++;
					}
					return i;
					Block_3:
					intGetImgIndexForToolBarButton = -1;
				}
				catch (Exception ex)
				{
					intGetImgIndexForToolBarButton = -1;
				}
				return intGetImgIndexForToolBarButton;
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00050C00 File Offset: 0x0004F000
		private string IsNull_VN(object pv_obj)
		{
			return Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)), " ", pv_obj.ToString()));
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00050C34 File Offset: 0x0004F034
		private void grdFunction_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdFunction.Select(this.grdFunction.CurrentRowIndex);
				DataGrid grdFunction = this.grdFunction;
				DataGridCell currentCell = new DataGridCell(this.grdFunction.CurrentRowIndex, 0);
				grdFunction.CurrentCell = currentCell;
				bool flag = Strings.InStr(Conversions.ToString(this.tvwAdminSystem.SelectedNode.Tag), "FUNCTION", CompareMethod.Binary) > 0;
				if (flag)
				{
					this.SearchFunctionOnTreeView(this.grdFunction[this.grdFunction.CurrentRowIndex, 2].ToString());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x00050CEC File Offset: 0x0004F0EC
		private void grdParamList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdParamList.Select(this.grdParamList.CurrentRowIndex);
				DataGrid grdParamList = this.grdParamList;
				DataGridCell currentCell = new DataGridCell(this.grdParamList.CurrentRowIndex, 0);
				grdParamList.CurrentCell = currentCell;
				bool flag = Strings.InStr(Conversions.ToString(this.tvwAdminSystem.SelectedNode.Tag), "PARAM", CompareMethod.Binary) > 0;
				if (flag)
				{
					this.SearchParamOnTreeView(this.grdParamList[this.grdParamList.CurrentRowIndex, 1].ToString());
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x00050DA4 File Offset: 0x0004F1A4
		private void grdRolesForUsers_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdRolesForUsers.Select(this.grdRolesForUsers.CurrentRowIndex);
				DataGrid grdRolesForUsers = this.grdRolesForUsers;
				DataGridCell currentCell = new DataGridCell(this.grdRolesForUsers.CurrentRowIndex, 0);
				grdRolesForUsers.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00050E10 File Offset: 0x0004F210
		private void grdUser_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdUser.Select(this.grdUser.CurrentRowIndex);
				DataGrid grdUser = this.grdUser;
				DataGridCell currentCell = new DataGridCell(this.grdUser.CurrentRowIndex, 0);
				grdUser.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00050E7C File Offset: 0x0004F27C
		private void grdChildRole_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdChildRole.Select(this.grdChildRole.CurrentRowIndex);
				DataGrid grdChildRole = this.grdChildRole;
				DataGridCell currentCell = new DataGridCell(this.grdChildRole.CurrentRowIndex, 0);
				grdChildRole.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00050EE8 File Offset: 0x0004F2E8
		private void grdUser_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool gv_bCanUpdateByDblClickOnGrid = globalModule.gv_bCanUpdateByDblClickOnGrid;
				if (gv_bCanUpdateByDblClickOnGrid)
				{
					globalModule.gv_bCallContextMenuFromTreeView = false;
					this.UpdateUser_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00050F38 File Offset: 0x0004F338
		private void grdFunction_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool gv_bCanUpdateByDblClickOnGrid = globalModule.gv_bCanUpdateByDblClickOnGrid;
				if (gv_bCanUpdateByDblClickOnGrid)
				{
					globalModule.gv_bCallContextMenuFromTreeView = false;
					this.UpdateFunction_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x00050F88 File Offset: 0x0004F388
		private void grdParamList_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				this.UpdateParam(RuntimeHelpers.GetObjectValue(sender), e);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00050FC8 File Offset: 0x0004F3C8
		private void grdUser_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				DataGrid.HitTestInfo hti = this.grdUser.HitTest(e.X, e.Y);
				bool flag = hti.Row >= 0;
				if (flag)
				{
					this.grdUser.UnSelect(this.grdUser.CurrentRowIndex);
					this.grdUser.CurrentRowIndex = hti.Row;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x0005104C File Offset: 0x0004F44C
		private void grdFunction_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				DataGrid.HitTestInfo hti = this.grdFunction.HitTest(e.X, e.Y);
				bool flag = hti.Row >= 0;
				if (flag)
				{
					this.grdFunction.UnSelect(this.grdFunction.CurrentRowIndex);
					this.grdFunction.CurrentRowIndex = hti.Row;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x000510D0 File Offset: 0x0004F4D0
		private void grdParamList_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				DataGrid.HitTestInfo hti = this.grdParamList.HitTest(e.X, e.Y);
				bool flag = hti.Row >= 0;
				if (flag)
				{
					this.grdParamList.UnSelect(this.grdParamList.CurrentRowIndex);
					this.grdParamList.CurrentRowIndex = hti.Row;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x00051154 File Offset: 0x0004F554
		private void grdChildRole_MouseDown(object sender, MouseEventArgs e)
		{
			try
			{
				DataGrid.HitTestInfo hti = this.grdChildRole.HitTest(e.X, e.Y);
				bool flag = hti.Row >= 0;
				if (flag)
				{
					this.grdChildRole.UnSelect(this.grdChildRole.CurrentRowIndex);
					this.grdChildRole.CurrentRowIndex = hti.Row;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000511D8 File Offset: 0x0004F5D8
		private void grdRolesForUsers_KeyDown(object sender, KeyEventArgs e)
		{
			try
			{
				bool flag = this.grdRolesForUsers.VisibleRowCount > 0;
				if (flag)
				{
					bool flag2 = e.KeyCode == Keys.Delete;
					if (flag2)
					{
						this.cmdMoveRight.PerformClick();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00051238 File Offset: 0x0004F638
		private void LinkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			frmSearchFunctions sv_oForm = new frmSearchFunctions();
			sv_oForm.ShowDialog();
			bool mv_bHasSearch = sv_oForm.mv_bHasSearch;
			if (mv_bHasSearch)
			{
				this.SearchFunctionForRole(sv_oForm.mv_sDLL, sv_oForm.mv_sFunction);
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00051274 File Offset: 0x0004F674
		private void SearchFunctionForRole(string pv_sDLLName, string pv_sFormName)
		{
			int i = -1;
			checked
			{
				try
				{
					bool flag = this.grdFunction.VisibleRowCount > 0;
					if (flag)
					{
						int num = 0;
						int num2 = ((DataView)this.grdFunction.DataSource).Table.Rows.Count - 1;
						int j = num;
						bool flag3;
						for (;;)
						{
							int num3 = j;
							int num4 = num2;
							if (num3 > num4)
							{
								goto IL_18D;
							}
							bool flag2 = Operators.CompareString(pv_sDLLName.Trim(), "", false) != 0 & Operators.CompareString(pv_sFormName.Trim(), "", false) != 0;
							if (flag2)
							{
								flag3 = (Strings.InStr(this.grdFunction[j, 3].ToString().ToUpper(), pv_sDLLName.ToUpper(), CompareMethod.Binary) > 0 & Strings.InStr(this.grdFunction[j, 4].ToString().ToUpper(), pv_sFormName.ToUpper(), CompareMethod.Binary) > 0);
								if (flag3)
								{
									break;
								}
							}
							else
							{
								flag3 = (Operators.CompareString(pv_sDLLName.Trim(), "", false) != 0 & Operators.CompareString(pv_sFormName.Trim(), "", false) == 0);
								if (flag3)
								{
									flag2 = (Strings.InStr(this.grdFunction[j, 3].ToString().ToUpper(), pv_sDLLName.ToUpper(), CompareMethod.Binary) > 0);
									if (flag2)
									{
										goto Block_7;
									}
								}
								else
								{
									flag3 = (Strings.InStr(this.grdFunction[j, 4].ToString().ToUpper(), pv_sFormName.ToUpper(), CompareMethod.Binary) > 0);
									if (flag3)
									{
										goto Block_8;
									}
								}
							}
							j++;
						}
						i = j;
						goto IL_18D;
						Block_7:
						i = j;
						goto IL_18D;
						Block_8:
						i = j;
						IL_18D:
						flag3 = (i != -1);
						if (flag3)
						{
							this.grdFunction.UnSelect(this.grdFunction.CurrentRowIndex);
							this.grdFunction.Select(i);
							DataGrid grdFunction = this.grdFunction;
							DataGridCell currentCell = new DataGridCell(i, 0);
							grdFunction.CurrentCell = currentCell;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0005148C File Offset: 0x0004F88C
		private void grdChildRole_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				int iRole = Conversions.ToInteger(this.grdChildRole[this.grdChildRole.CurrentRowIndex, 1]);
				try
				{
					foreach (object obj in this.tvwAdminSystem.SelectedNode.Nodes)
					{
						TreeNode node = (TreeNode)obj;
						int irole = Conversions.ToInteger(node.Tag.ToString().Substring(checked(node.Tag.ToString().IndexOf("#") + 1)));
						bool flag = irole == iRole;
						if (flag)
						{
							this.tvwAdminSystem.SelectedNode = node;
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					bool flag = enumerator is IDisposable;
					if (flag)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x0005158C File Offset: 0x0004F98C
		private void grdGroup_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool gv_bCanUpdateByDblClickOnGrid = globalModule.gv_bCanUpdateByDblClickOnGrid;
				if (gv_bCanUpdateByDblClickOnGrid)
				{
					globalModule.gv_bCallContextMenuFromTreeView = false;
					this.UpdateGroupUser_Click(RuntimeHelpers.GetObjectValue(sender), e);
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0400028B RID: 651
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400028C RID: 652
		private const byte CtrlMask = 8;

		// Token: 0x0400028D RID: 653
		private TreeNode mv_oNode;

		// Token: 0x0400028E RID: 654
		private ToolTip mv_oTTT;

		// Token: 0x0400028F RID: 655
		private string mv_sUID;

		// Token: 0x04000290 RID: 656
		private int mv_GroupID;

		// Token: 0x04000291 RID: 657
		private string mv_GroupName;

		// Token: 0x04000292 RID: 658
		private DataTable mv_oDT;

		// Token: 0x04000293 RID: 659
		private DataTable mv_oDTRolesForUser;

		// Token: 0x04000294 RID: 660
		private DataTable mv_oDTRolesForGroup;

		// Token: 0x04000295 RID: 661
		private ContextMenu mv_oContextMenuForRootFunction;

		// Token: 0x04000296 RID: 662
		private ContextMenu mv_oContextMenuForLeafFunction;

		// Token: 0x04000297 RID: 663
		private ContextMenu mv_oContextMenuForRootGroup;

		// Token: 0x04000298 RID: 664
		private ContextMenu mv_oContextMenuForLeafGroup;

		// Token: 0x04000299 RID: 665
		private ContextMenu mv_oContextMenuForRootUser;

		// Token: 0x0400029A RID: 666
		private ContextMenu mv_oContextMenuForLeafUser;

		// Token: 0x0400029B RID: 667
		private ContextMenu mv_oContextMenuForRootRole;

		// Token: 0x0400029C RID: 668
		private ContextMenu mv_oContextMenuForSubSystem;

		// Token: 0x0400029D RID: 669
		private ContextMenu mv_oContextMenuForMenuLevel1;

		// Token: 0x0400029E RID: 670
		private ContextMenu mv_oContextMenuForLeafRole;

		// Token: 0x0400029F RID: 671
		private ContextMenu mv_oContextMenuForLeafRoleWithoutFunction;

		// Token: 0x040002A0 RID: 672
		private ContextMenu mv_oContextMenuForLeafRoleHasChild;

		// Token: 0x040002A1 RID: 673
		private ContextMenu mv_oContextMenuForParam;

		// Token: 0x040002A2 RID: 674
		private ContextMenu mv_oContextMenuForTbr;

		// Token: 0x040002A3 RID: 675
		private ToolStripMenuItem mnuSystem;

		// Token: 0x040002A4 RID: 676
		private ToolStripMenuItem mnuGroupUser;

		// Token: 0x040002A5 RID: 677
		private ToolStripMenuItem mnuUser;

		// Token: 0x040002A6 RID: 678
		private ToolStripMenuItem mnuFunction;

		// Token: 0x040002A7 RID: 679
		private ToolStripMenuItem mnuRole;

		// Token: 0x040002A8 RID: 680
		private ToolStripMenuItem mnuParameter;

		// Token: 0x040002A9 RID: 681
		private ToolStripMenuItem mnuUtility;

		// Token: 0x040002AA RID: 682
		private ToolStripMenuItem mnuUpdateVersion;

		// Token: 0x040002AB RID: 683
		private ToolStripMenuItem mnuHelp;

		// Token: 0x040002AC RID: 684
		private int mv_intTabIndex;

		// Token: 0x040002AD RID: 685
		private int mv_intGroupTabIndex;

		// Token: 0x040002AE RID: 686
		private ArrayList mv_arrNode;

		// Token: 0x040002AF RID: 687
		private bool mv_bFound;

		// Token: 0x040002B0 RID: 688
		private bool mv_bLoading;

		// Token: 0x040002B1 RID: 689
		private Thread mv_objThreadFlash;

		// Token: 0x040002B2 RID: 690
		private frmSplash mv_oFlashForm;

		// Token: 0x040002B3 RID: 691
		public DataSet mv_dsIconPathForToolBarButton;

		// Token: 0x040002B4 RID: 692
		public ImageList mv_objImageListForToolBarButton;

		// Token: 0x040002B5 RID: 693
		public ArrayList mv_objImgForToolBarButton;

		// Token: 0x040002B6 RID: 694
		[AccessedThroughProperty("pnlGroupUser")]
		private Panel _pnlGroupUser;

		// Token: 0x040002B7 RID: 695
		[AccessedThroughProperty("Splitter3")]
		private Splitter _Splitter3;

		// Token: 0x040002B8 RID: 696
		[AccessedThroughProperty("Panel5")]
		private Panel _Panel5;

		// Token: 0x040002B9 RID: 697
		[AccessedThroughProperty("TabControl2")]
		private TabControl _TabControl2;

		// Token: 0x040002BA RID: 698
		[AccessedThroughProperty("TabPage3")]
		private TabPage _TabPage3;

		// Token: 0x040002BB RID: 699
		[AccessedThroughProperty("tvwRolesForGroup")]
		private TreeView _tvwRolesForGroup;

		// Token: 0x040002BC RID: 700
		[AccessedThroughProperty("TabPage4")]
		private TabPage _TabPage4;

		// Token: 0x040002BD RID: 701
		[AccessedThroughProperty("Panel6")]
		private Panel _Panel6;

		// Token: 0x040002BE RID: 702
		[AccessedThroughProperty("Panel7")]
		private Panel _Panel7;

		// Token: 0x040002BF RID: 703
		[AccessedThroughProperty("chkIsAdmin")]
		private CheckBox _chkIsAdmin;

		// Token: 0x040002C0 RID: 704
		[AccessedThroughProperty("cmdRemoveRightOfGroup")]
		private Button _cmdRemoveRightOfGroup;

		// Token: 0x040002C1 RID: 705
		[AccessedThroughProperty("cmdGetRightForGroup")]
		private Button _cmdGetRightForGroup;

		// Token: 0x040002C2 RID: 706
		[AccessedThroughProperty("grdRoleForGroup")]
		private DataGridView _grdRoleForGroup;

		// Token: 0x040002C3 RID: 707
		[AccessedThroughProperty("pnl1")]
		private Panel _pnl1;

		// Token: 0x040002C4 RID: 708
		[AccessedThroughProperty("Splitter2")]
		private Splitter _Splitter2;

		// Token: 0x040002C5 RID: 709
		[AccessedThroughProperty("Panel2")]
		private Panel _Panel2;

		// Token: 0x040002C6 RID: 710
		[AccessedThroughProperty("TabCtr")]
		private TabControl _TabCtr;

		// Token: 0x040002C7 RID: 711
		[AccessedThroughProperty("TabPageRole")]
		private TabPage _TabPageRole;

		// Token: 0x040002C8 RID: 712
		[AccessedThroughProperty("tvwRoleForUser")]
		private TreeView _tvwRoleForUser;

		// Token: 0x040002C9 RID: 713
		[AccessedThroughProperty("TabPageUser")]
		private TabPage _TabPageUser;

		// Token: 0x040002CA RID: 714
		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		// Token: 0x040002CB RID: 715
		[AccessedThroughProperty("Panel3")]
		private Panel _Panel3;

		// Token: 0x040002CC RID: 716
		[AccessedThroughProperty("chkAllRole")]
		private CheckBox _chkAllRole;

		// Token: 0x040002CD RID: 717
		[AccessedThroughProperty("cmdMoveRight")]
		private Button _cmdMoveRight;

		// Token: 0x040002CE RID: 718
		[AccessedThroughProperty("cmdGetRight")]
		private Button _cmdGetRight;

		// Token: 0x040002CF RID: 719
		[AccessedThroughProperty("grdGroup")]
		private DataGridView _grdGroup;

		// Token: 0x040002D0 RID: 720
		[AccessedThroughProperty("grdUser")]
		private DataGrid _grdUser;

		// Token: 0x040002D1 RID: 721
		[AccessedThroughProperty("Sys_Users")]
		private DataGridTableStyle _Sys_Users;

		// Token: 0x040002D2 RID: 722
		[AccessedThroughProperty("DataGridTextBoxColumn4")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn4;

		// Token: 0x040002D3 RID: 723
		[AccessedThroughProperty("DataGridTextBoxColumn3")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn3;

		// Token: 0x040002D4 RID: 724
		[AccessedThroughProperty("DataGridTextBoxColumn2")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn2;

		// Token: 0x040002D5 RID: 725
		[AccessedThroughProperty("DataGridTextBoxColumn1")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn1;

		// Token: 0x040002D6 RID: 726
		[AccessedThroughProperty("DataGridTextBoxColumn33")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn33;

		// Token: 0x040002D7 RID: 727
		[AccessedThroughProperty("grdRolesForUsers")]
		private DataGrid _grdRolesForUsers;

		// Token: 0x040002D8 RID: 728
		[AccessedThroughProperty("SysRFU")]
		private DataGridTableStyle _SysRFU;

		// Token: 0x040002D9 RID: 729
		[AccessedThroughProperty("DataGridTextBoxColumn10")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn10;

		// Token: 0x040002DA RID: 730
		[AccessedThroughProperty("DataGridTextBoxColumn11")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn11;

		// Token: 0x040002DB RID: 731
		[AccessedThroughProperty("DataGridTextBoxColumn12")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn12;

		// Token: 0x040002DC RID: 732
		[AccessedThroughProperty("DataGridTextBoxColumn13")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn13;

		// Token: 0x040002DD RID: 733
		[AccessedThroughProperty("DataGridTextBoxColumn36")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn36;

		// Token: 0x040002DE RID: 734
		[AccessedThroughProperty("DataGridTextBoxColumn39")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn39;

		// Token: 0x040002DF RID: 735
		[AccessedThroughProperty("DataGridTextBoxColumn40")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn40;

		// Token: 0x040002E0 RID: 736
		[AccessedThroughProperty("DataGridTextBoxColumn41")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn41;

		// Token: 0x040002E1 RID: 737
		[AccessedThroughProperty("DataGridTextBoxColumn42")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn42;

		// Token: 0x040002E2 RID: 738
		[AccessedThroughProperty("DataGridTextBoxColumn43")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn43;

		// Token: 0x040002E3 RID: 739
		[AccessedThroughProperty("DataGridTextBoxColumn44")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn44;

		// Token: 0x040002E4 RID: 740
		[AccessedThroughProperty("GroupID")]
		private DataGridViewTextBoxColumn _GroupID;

		// Token: 0x040002E5 RID: 741
		[AccessedThroughProperty("GroupName")]
		private DataGridViewTextBoxColumn _GroupName;

		// Token: 0x040002E6 RID: 742
		[AccessedThroughProperty("Column8")]
		private DataGridViewTextBoxColumn _Column8;

		// Token: 0x040002E7 RID: 743
		[AccessedThroughProperty("IsAdmin")]
		private DataGridViewTextBoxColumn _IsAdmin;

		// Token: 0x040002E8 RID: 744
		[AccessedThroughProperty("iRoleID")]
		private DataGridViewTextBoxColumn _iRoleID;

		// Token: 0x040002E9 RID: 745
		[AccessedThroughProperty("sRoleName")]
		private DataGridViewTextBoxColumn _sRoleName;

		// Token: 0x040002EA RID: 746
		[AccessedThroughProperty("Column3")]
		private DataGridViewTextBoxColumn _Column3;

		// Token: 0x040002EB RID: 747
		[AccessedThroughProperty("Column4")]
		private DataGridViewTextBoxColumn _Column4;

		// Token: 0x040002EC RID: 748
		[AccessedThroughProperty("Column5")]
		private DataGridViewTextBoxColumn _Column5;

		// Token: 0x040002ED RID: 749
		[AccessedThroughProperty("grdFunction")]
		private DataGrid _grdFunction;

		// Token: 0x040002EE RID: 750
		[AccessedThroughProperty("SysFunctions")]
		private DataGridTableStyle _SysFunctions;

		// Token: 0x040002EF RID: 751
		[AccessedThroughProperty("DataGridTextBoxColumn23")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn23;

		// Token: 0x040002F0 RID: 752
		[AccessedThroughProperty("DataGridTextBoxColumn24")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn24;

		// Token: 0x040002F1 RID: 753
		[AccessedThroughProperty("DataGridTextBoxColumn25")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn25;

		// Token: 0x040002F2 RID: 754
		[AccessedThroughProperty("DataGridTextBoxColumn26")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn26;

		// Token: 0x040002F3 RID: 755
		[AccessedThroughProperty("DataGridTextBoxColumn27")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn27;

		// Token: 0x040002F4 RID: 756
		[AccessedThroughProperty("DataGridTextBoxColumn34")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn34;

		// Token: 0x040002F5 RID: 757
		[AccessedThroughProperty("mnuMain")]
		private MenuStrip _mnuMain;

		// Token: 0x040002F6 RID: 758
		private DataSet mv_oDSForToolBarButton;

		// Token: 0x040002F8 RID: 760
		[AccessedThroughProperty("imgAdminnistration")]
		private ImageList _imgAdminnistration;

		// Token: 0x040002F9 RID: 761
		[AccessedThroughProperty("imlQuanTri")]
		private ImageList _imlQuanTri;

		// Token: 0x040002FA RID: 762
		[AccessedThroughProperty("ToolBarButton1")]
		private ToolBarButton _ToolBarButton1;

		// Token: 0x040002FB RID: 763
		[AccessedThroughProperty("ToolBarButton2")]
		private ToolBarButton _ToolBarButton2;

		// Token: 0x040002FC RID: 764
		[AccessedThroughProperty("ToolBarButton3")]
		private ToolBarButton _ToolBarButton3;

		// Token: 0x040002FD RID: 765
		[AccessedThroughProperty("ToolBarButton4")]
		private ToolBarButton _ToolBarButton4;

		// Token: 0x040002FE RID: 766
		[AccessedThroughProperty("tbrAdminSystem")]
		private ToolBar _tbrAdminSystem;

		// Token: 0x040002FF RID: 767
		[AccessedThroughProperty("StatusBar1")]
		private StatusBar _StatusBar1;

		// Token: 0x04000300 RID: 768
		[AccessedThroughProperty("pnl")]
		private Panel _pnl;

		// Token: 0x04000301 RID: 769
		[AccessedThroughProperty("grbRoleInfor")]
		private GroupBox _grbRoleInfor;

		// Token: 0x04000302 RID: 770
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x04000303 RID: 771
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x04000304 RID: 772
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x04000305 RID: 773
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x04000306 RID: 774
		[AccessedThroughProperty("lblRoleName")]
		private Label _lblRoleName;

		// Token: 0x04000307 RID: 775
		[AccessedThroughProperty("lblFunctionName")]
		private Label _lblFunctionName;

		// Token: 0x04000308 RID: 776
		[AccessedThroughProperty("lblDLLName")]
		private Label _lblDLLName;

		// Token: 0x04000309 RID: 777
		[AccessedThroughProperty("lblFormName")]
		private Label _lblFormName;

		// Token: 0x0400030A RID: 778
		[AccessedThroughProperty("cmdGetFunctionForRole")]
		private Button _cmdGetFunctionForRole;

		// Token: 0x0400030B RID: 779
		[AccessedThroughProperty("Timer1")]
		private System.Windows.Forms.Timer _Timer1;

		// Token: 0x0400030C RID: 780
		[AccessedThroughProperty("DataGridTextBoxColumn6")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn6;

		// Token: 0x0400030D RID: 781
		[AccessedThroughProperty("DataGridTextBoxColumn7")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn7;

		// Token: 0x0400030E RID: 782
		[AccessedThroughProperty("DataGridTextBoxColumn8")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn8;

		// Token: 0x0400030F RID: 783
		[AccessedThroughProperty("DataGridTextBoxColumn9")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn9;

		// Token: 0x04000310 RID: 784
		[AccessedThroughProperty("DataGridTableStyle1")]
		private DataGridTableStyle _DataGridTableStyle1;

		// Token: 0x04000311 RID: 785
		[AccessedThroughProperty("DataGridTextBoxColumn5")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn5;

		// Token: 0x04000312 RID: 786
		[AccessedThroughProperty("DataGridTextBoxColumn19")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn19;

		// Token: 0x04000313 RID: 787
		[AccessedThroughProperty("DataGridTextBoxColumn20")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn20;

		// Token: 0x04000314 RID: 788
		[AccessedThroughProperty("DataGridTextBoxColumn21")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn21;

		// Token: 0x04000315 RID: 789
		[AccessedThroughProperty("DataGridTextBoxColumn22")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn22;

		// Token: 0x04000316 RID: 790
		[AccessedThroughProperty("txtFunctionID")]
		private TextBox _txtFunctionID;

		// Token: 0x04000317 RID: 791
		[AccessedThroughProperty("grdChildRole")]
		private DataGrid _grdChildRole;

		// Token: 0x04000318 RID: 792
		[AccessedThroughProperty("DataGridTextBoxColumn28")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn28;

		// Token: 0x04000319 RID: 793
		[AccessedThroughProperty("DataGridTextBoxColumn29")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn29;

		// Token: 0x0400031A RID: 794
		[AccessedThroughProperty("DataGridTextBoxColumn30")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn30;

		// Token: 0x0400031B RID: 795
		[AccessedThroughProperty("DataGridTextBoxColumn31")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn31;

		// Token: 0x0400031C RID: 796
		[AccessedThroughProperty("DataGridTextBoxColumn32")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn32;

		// Token: 0x0400031D RID: 797
		[AccessedThroughProperty("SysRoles")]
		private DataGridTableStyle _SysRoles;

		// Token: 0x0400031E RID: 798
		[AccessedThroughProperty("grdParamList")]
		private DataGrid _grdParamList;

		// Token: 0x0400031F RID: 799
		[AccessedThroughProperty("SysParams")]
		private DataGridTableStyle _SysParams;

		// Token: 0x04000320 RID: 800
		[AccessedThroughProperty("DataGridTextBoxColumn14")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn14;

		// Token: 0x04000321 RID: 801
		[AccessedThroughProperty("DataGridTextBoxColumn15")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn15;

		// Token: 0x04000322 RID: 802
		[AccessedThroughProperty("DataGridTextBoxColumn16")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn16;

		// Token: 0x04000323 RID: 803
		[AccessedThroughProperty("DataGridTextBoxColumn17")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn17;

		// Token: 0x04000324 RID: 804
		[AccessedThroughProperty("cmdDelFunctionForRole")]
		private Button _cmdDelFunctionForRole;

		// Token: 0x04000325 RID: 805
		[AccessedThroughProperty("StatusBarPanel1")]
		private StatusBarPanel _StatusBarPanel1;

		// Token: 0x04000326 RID: 806
		[AccessedThroughProperty("StatusBarPanel2")]
		private StatusBarPanel _StatusBarPanel2;

		// Token: 0x04000327 RID: 807
		[AccessedThroughProperty("StatusBarPanel3")]
		private StatusBarPanel _StatusBarPanel3;

		// Token: 0x04000328 RID: 808
		[AccessedThroughProperty("ToolBarButton5")]
		private ToolBarButton _ToolBarButton5;

		// Token: 0x04000329 RID: 809
		[AccessedThroughProperty("ToolBarButton6")]
		private ToolBarButton _ToolBarButton6;

		// Token: 0x0400032A RID: 810
		[AccessedThroughProperty("ToolBarButton7")]
		private ToolBarButton _ToolBarButton7;

		// Token: 0x0400032B RID: 811
		[AccessedThroughProperty("ToolBarButton8")]
		private ToolBarButton _ToolBarButton8;

		// Token: 0x0400032C RID: 812
		[AccessedThroughProperty("PrintDocument1")]
		private PrintDocument _PrintDocument1;

		// Token: 0x0400032D RID: 813
		[AccessedThroughProperty("colEngName")]
		private DataGridTextBoxColumn _colEngName;

		// Token: 0x0400032E RID: 814
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x0400032F RID: 815
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x04000330 RID: 816
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x04000331 RID: 817
		[AccessedThroughProperty("picIcon")]
		private PictureBox _picIcon;

		// Token: 0x04000332 RID: 818
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x04000333 RID: 819
		[AccessedThroughProperty("CboValue")]
		private ComboBox _CboValue;

		// Token: 0x04000334 RID: 820
		[AccessedThroughProperty("CboName")]
		private ComboBox _CboName;

		// Token: 0x04000335 RID: 821
		[AccessedThroughProperty("tbrSearchTree")]
		private ToolBarButton _tbrSearchTree;

		// Token: 0x04000336 RID: 822
		[AccessedThroughProperty("grbSubSystemInfor")]
		private GroupBox _grbSubSystemInfor;

		// Token: 0x04000337 RID: 823
		[AccessedThroughProperty("picSubSystem")]
		private PictureBox _picSubSystem;

		// Token: 0x04000338 RID: 824
		[AccessedThroughProperty("TabControl1")]
		private TabControl _TabControl1;

		// Token: 0x04000339 RID: 825
		[AccessedThroughProperty("TabPage1")]
		private TabPage _TabPage1;

		// Token: 0x0400033A RID: 826
		[AccessedThroughProperty("DataGridTextBoxColumn18")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn18;

		// Token: 0x0400033B RID: 827
		[AccessedThroughProperty("DataGridTextBoxColumn35")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn35;

		// Token: 0x0400033C RID: 828
		[AccessedThroughProperty("TabPage2")]
		private TabPage _TabPage2;

		// Token: 0x0400033D RID: 829
		[AccessedThroughProperty("tbrforSubSys")]
		private ToolBar _tbrforSubSys;

		// Token: 0x0400033E RID: 830
		[AccessedThroughProperty("lblLoading")]
		private Label _lblLoading;

		// Token: 0x0400033F RID: 831
		[AccessedThroughProperty("label5")]
		private RichTextBox _label5;

		// Token: 0x04000340 RID: 832
		[AccessedThroughProperty("Splitter1")]
		private Splitter _Splitter1;

		// Token: 0x04000341 RID: 833
		[AccessedThroughProperty("tvwAdminSystem")]
		private TreeView _tvwAdminSystem;

		// Token: 0x04000342 RID: 834
		[AccessedThroughProperty("DataGridTextBoxColumn37")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn37;

		// Token: 0x04000343 RID: 835
		[AccessedThroughProperty("LinkLabel1")]
		private LinkLabel _LinkLabel1;

		// Token: 0x04000344 RID: 836
		[AccessedThroughProperty("DataGridTextBoxColumn38")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn38;
	}
}
