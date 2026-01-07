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
using AppLogger;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using VietBa.HISLink.CommonLibrary;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x02000027 RID: 39
	public partial class frmManSysApp_new : Form
	{
		// Token: 0x06000774 RID: 1908 RVA: 0x000515EC File Offset: 0x0004F9EC
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frmManSysApp_new.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frmManSysApp_new.__ENCList.Count == frmManSysApp_new.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frmManSysApp_new.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frmManSysApp_new.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frmManSysApp_new.__ENCList[num] = frmManSysApp_new.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frmManSysApp_new.__ENCList.RemoveRange(num, frmManSysApp_new.__ENCList.Count - num);
						frmManSysApp_new.__ENCList.Capacity = frmManSysApp_new.__ENCList.Count;
					}
					frmManSysApp_new.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000516FC File Offset: 0x0004FAFC
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x00051714 File Offset: 0x0004FB14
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

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00051720 File Offset: 0x0004FB20
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00051738 File Offset: 0x0004FB38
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

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x00051744 File Offset: 0x0004FB44
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x0005175C File Offset: 0x0004FB5C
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

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x00051768 File Offset: 0x0004FB68
		// (set) Token: 0x0600077C RID: 1916 RVA: 0x00051780 File Offset: 0x0004FB80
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

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x000517E0 File Offset: 0x0004FBE0
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x000517F8 File Offset: 0x0004FBF8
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

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00051804 File Offset: 0x0004FC04
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x0005181C File Offset: 0x0004FC1C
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

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0005187C File Offset: 0x0004FC7C
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x00051894 File Offset: 0x0004FC94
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

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x000518A0 File Offset: 0x0004FCA0
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x000518B8 File Offset: 0x0004FCB8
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

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x000518C4 File Offset: 0x0004FCC4
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x000518DC File Offset: 0x0004FCDC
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

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x000518E8 File Offset: 0x0004FCE8
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00051900 File Offset: 0x0004FD00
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

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00051960 File Offset: 0x0004FD60
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00051978 File Offset: 0x0004FD78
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

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x000519D8 File Offset: 0x0004FDD8
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x000519F0 File Offset: 0x0004FDF0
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

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00051A50 File Offset: 0x0004FE50
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x00051A68 File Offset: 0x0004FE68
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

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00051A74 File Offset: 0x0004FE74
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00051A8C File Offset: 0x0004FE8C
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

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00051A98 File Offset: 0x0004FE98
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00051AB0 File Offset: 0x0004FEB0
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

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00051ABC File Offset: 0x0004FEBC
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00051AD4 File Offset: 0x0004FED4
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

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00051AE0 File Offset: 0x0004FEE0
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00051AF8 File Offset: 0x0004FEF8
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

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00051B58 File Offset: 0x0004FF58
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00051B70 File Offset: 0x0004FF70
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

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00051B7C File Offset: 0x0004FF7C
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x00051B94 File Offset: 0x0004FF94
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

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00051BF4 File Offset: 0x0004FFF4
		// (set) Token: 0x0600079C RID: 1948 RVA: 0x00051C0C File Offset: 0x0005000C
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

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00051C18 File Offset: 0x00050018
		// (set) Token: 0x0600079E RID: 1950 RVA: 0x00051C30 File Offset: 0x00050030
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

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x00051C3C File Offset: 0x0005003C
		// (set) Token: 0x060007A0 RID: 1952 RVA: 0x00051C54 File Offset: 0x00050054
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

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x00051C60 File Offset: 0x00050060
		// (set) Token: 0x060007A2 RID: 1954 RVA: 0x00051C78 File Offset: 0x00050078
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

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x00051CD8 File Offset: 0x000500D8
		// (set) Token: 0x060007A4 RID: 1956 RVA: 0x00051CF0 File Offset: 0x000500F0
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

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x00051D50 File Offset: 0x00050150
		// (set) Token: 0x060007A6 RID: 1958 RVA: 0x00051D68 File Offset: 0x00050168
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

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x00051DC8 File Offset: 0x000501C8
		// (set) Token: 0x060007A8 RID: 1960 RVA: 0x00051DE0 File Offset: 0x000501E0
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

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x00051E40 File Offset: 0x00050240
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x00051E58 File Offset: 0x00050258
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

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x00051F08 File Offset: 0x00050308
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x00051F20 File Offset: 0x00050320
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

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x00051F2C File Offset: 0x0005032C
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x00051F44 File Offset: 0x00050344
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

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060007AF RID: 1967 RVA: 0x00051F50 File Offset: 0x00050350
		// (set) Token: 0x060007B0 RID: 1968 RVA: 0x00051F68 File Offset: 0x00050368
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

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060007B1 RID: 1969 RVA: 0x00051F74 File Offset: 0x00050374
		// (set) Token: 0x060007B2 RID: 1970 RVA: 0x00051F8C File Offset: 0x0005038C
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

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060007B3 RID: 1971 RVA: 0x00051F98 File Offset: 0x00050398
		// (set) Token: 0x060007B4 RID: 1972 RVA: 0x00051FB0 File Offset: 0x000503B0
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

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00051FBC File Offset: 0x000503BC
		// (set) Token: 0x060007B6 RID: 1974 RVA: 0x00051FD4 File Offset: 0x000503D4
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

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060007B7 RID: 1975 RVA: 0x00051FE0 File Offset: 0x000503E0
		// (set) Token: 0x060007B8 RID: 1976 RVA: 0x00051FF8 File Offset: 0x000503F8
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

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x00052080 File Offset: 0x00050480
		// (set) Token: 0x060007BA RID: 1978 RVA: 0x00052098 File Offset: 0x00050498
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

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x000520A4 File Offset: 0x000504A4
		// (set) Token: 0x060007BC RID: 1980 RVA: 0x000520BC File Offset: 0x000504BC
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

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x000520C8 File Offset: 0x000504C8
		// (set) Token: 0x060007BE RID: 1982 RVA: 0x000520E0 File Offset: 0x000504E0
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

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x000520EC File Offset: 0x000504EC
		// (set) Token: 0x060007C0 RID: 1984 RVA: 0x00052104 File Offset: 0x00050504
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

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x00052110 File Offset: 0x00050510
		// (set) Token: 0x060007C2 RID: 1986 RVA: 0x00052128 File Offset: 0x00050528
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

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x00052134 File Offset: 0x00050534
		// (set) Token: 0x060007C4 RID: 1988 RVA: 0x0005214C File Offset: 0x0005054C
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

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x00052158 File Offset: 0x00050558
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x00052170 File Offset: 0x00050570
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

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0005217C File Offset: 0x0005057C
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x00052194 File Offset: 0x00050594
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

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x000521A0 File Offset: 0x000505A0
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x000521B8 File Offset: 0x000505B8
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

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x000521C4 File Offset: 0x000505C4
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x000521DC File Offset: 0x000505DC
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x000521E8 File Offset: 0x000505E8
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x00052200 File Offset: 0x00050600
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

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060007CF RID: 1999 RVA: 0x0005220C File Offset: 0x0005060C
		// (set) Token: 0x060007D0 RID: 2000 RVA: 0x00052224 File Offset: 0x00050624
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

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060007D1 RID: 2001 RVA: 0x00052230 File Offset: 0x00050630
		// (set) Token: 0x060007D2 RID: 2002 RVA: 0x00052248 File Offset: 0x00050648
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

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060007D3 RID: 2003 RVA: 0x00052254 File Offset: 0x00050654
		// (set) Token: 0x060007D4 RID: 2004 RVA: 0x0005226C File Offset: 0x0005066C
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

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060007D5 RID: 2005 RVA: 0x00052278 File Offset: 0x00050678
		// (set) Token: 0x060007D6 RID: 2006 RVA: 0x00052290 File Offset: 0x00050690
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

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0005229C File Offset: 0x0005069C
		// (set) Token: 0x060007D8 RID: 2008 RVA: 0x000522B4 File Offset: 0x000506B4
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

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x000522C0 File Offset: 0x000506C0
		// (set) Token: 0x060007DA RID: 2010 RVA: 0x000522D8 File Offset: 0x000506D8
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

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x000522E4 File Offset: 0x000506E4
		// (set) Token: 0x060007DC RID: 2012 RVA: 0x000522FC File Offset: 0x000506FC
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

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x00052308 File Offset: 0x00050708
		// (set) Token: 0x060007DE RID: 2014 RVA: 0x00052320 File Offset: 0x00050720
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

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0005232C File Offset: 0x0005072C
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00052344 File Offset: 0x00050744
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

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00052350 File Offset: 0x00050750
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00052368 File Offset: 0x00050768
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

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x00052374 File Offset: 0x00050774
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x0005238C File Offset: 0x0005078C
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

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x00052398 File Offset: 0x00050798
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x000523B0 File Offset: 0x000507B0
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

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x000523BC File Offset: 0x000507BC
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x000523D4 File Offset: 0x000507D4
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

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000523E0 File Offset: 0x000507E0
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x000523F8 File Offset: 0x000507F8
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

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00052404 File Offset: 0x00050804
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0005241C File Offset: 0x0005081C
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

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00052428 File Offset: 0x00050828
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x00052440 File Offset: 0x00050840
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

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x0005244C File Offset: 0x0005084C
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00052464 File Offset: 0x00050864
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

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00052470 File Offset: 0x00050870
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00052488 File Offset: 0x00050888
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

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00052494 File Offset: 0x00050894
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x000524AC File Offset: 0x000508AC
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

		// Token: 0x060007F5 RID: 2037 RVA: 0x000524B8 File Offset: 0x000508B8
		public frmManSysApp_new()
		{
			base.Load += this.QTHT_Load;
			base.KeyDown += this.QTHT_KeyDown;
			base.Closing += this.frm_QTHT_Closing;
			frmManSysApp_new.__ENCAddToList(this);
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

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060007F7 RID: 2039 RVA: 0x00052700 File Offset: 0x00050B00
		// (set) Token: 0x060007F8 RID: 2040 RVA: 0x00052718 File Offset: 0x00050B18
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

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x00052724 File Offset: 0x00050B24
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x0005273C File Offset: 0x00050B3C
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

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x00052748 File Offset: 0x00050B48
		// (set) Token: 0x060007FC RID: 2044 RVA: 0x00052760 File Offset: 0x00050B60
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

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0005276C File Offset: 0x00050B6C
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00052784 File Offset: 0x00050B84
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

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00052790 File Offset: 0x00050B90
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x000527A8 File Offset: 0x00050BA8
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

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x000527B4 File Offset: 0x00050BB4
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x000527CC File Offset: 0x00050BCC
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

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x000527D8 File Offset: 0x00050BD8
		// (set) Token: 0x06000804 RID: 2052 RVA: 0x000527F0 File Offset: 0x00050BF0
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

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x00052850 File Offset: 0x00050C50
		// (set) Token: 0x06000806 RID: 2054 RVA: 0x00052868 File Offset: 0x00050C68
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

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x00052874 File Offset: 0x00050C74
		// (set) Token: 0x06000808 RID: 2056 RVA: 0x0005288C File Offset: 0x00050C8C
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

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x00052898 File Offset: 0x00050C98
		// (set) Token: 0x0600080A RID: 2058 RVA: 0x000528B0 File Offset: 0x00050CB0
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

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000528BC File Offset: 0x00050CBC
		// (set) Token: 0x0600080C RID: 2060 RVA: 0x000528D4 File Offset: 0x00050CD4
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

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x000528E0 File Offset: 0x00050CE0
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x000528F8 File Offset: 0x00050CF8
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

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x00052904 File Offset: 0x00050D04
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0005291C File Offset: 0x00050D1C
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

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00052928 File Offset: 0x00050D28
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x00052940 File Offset: 0x00050D40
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

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000813 RID: 2067 RVA: 0x0005294C File Offset: 0x00050D4C
		// (set) Token: 0x06000814 RID: 2068 RVA: 0x00052964 File Offset: 0x00050D64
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

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00052970 File Offset: 0x00050D70
		// (set) Token: 0x06000816 RID: 2070 RVA: 0x00052988 File Offset: 0x00050D88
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

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000817 RID: 2071 RVA: 0x00052994 File Offset: 0x00050D94
		// (set) Token: 0x06000818 RID: 2072 RVA: 0x000529AC File Offset: 0x00050DAC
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

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000819 RID: 2073 RVA: 0x000529B8 File Offset: 0x00050DB8
		// (set) Token: 0x0600081A RID: 2074 RVA: 0x000529D0 File Offset: 0x00050DD0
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

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x000529DC File Offset: 0x00050DDC
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x000529F4 File Offset: 0x00050DF4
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

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x00052A54 File Offset: 0x00050E54
		// (set) Token: 0x0600081E RID: 2078 RVA: 0x00052A6C File Offset: 0x00050E6C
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

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x00052A78 File Offset: 0x00050E78
		// (set) Token: 0x06000820 RID: 2080 RVA: 0x00052A90 File Offset: 0x00050E90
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

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00052A9C File Offset: 0x00050E9C
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x00052AB4 File Offset: 0x00050EB4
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

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00052AC0 File Offset: 0x00050EC0
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x00052AD8 File Offset: 0x00050ED8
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

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x00052AE4 File Offset: 0x00050EE4
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x00052AFC File Offset: 0x00050EFC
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

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x00052B08 File Offset: 0x00050F08
		// (set) Token: 0x06000828 RID: 2088 RVA: 0x00052B20 File Offset: 0x00050F20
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

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x00052B2C File Offset: 0x00050F2C
		// (set) Token: 0x0600082A RID: 2090 RVA: 0x00052B44 File Offset: 0x00050F44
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

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600082B RID: 2091 RVA: 0x00052B50 File Offset: 0x00050F50
		// (set) Token: 0x0600082C RID: 2092 RVA: 0x00052B68 File Offset: 0x00050F68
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

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600082D RID: 2093 RVA: 0x00052B74 File Offset: 0x00050F74
		// (set) Token: 0x0600082E RID: 2094 RVA: 0x00052B8C File Offset: 0x00050F8C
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

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x0600082F RID: 2095 RVA: 0x00052B98 File Offset: 0x00050F98
		// (set) Token: 0x06000830 RID: 2096 RVA: 0x00052BB0 File Offset: 0x00050FB0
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

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000831 RID: 2097 RVA: 0x00052BBC File Offset: 0x00050FBC
		// (set) Token: 0x06000832 RID: 2098 RVA: 0x00052BD4 File Offset: 0x00050FD4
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

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000833 RID: 2099 RVA: 0x00052BE0 File Offset: 0x00050FE0
		// (set) Token: 0x06000834 RID: 2100 RVA: 0x00052BF8 File Offset: 0x00050FF8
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

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00052C04 File Offset: 0x00051004
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x00052C1C File Offset: 0x0005101C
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

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00052CCC File Offset: 0x000510CC
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x00052CE4 File Offset: 0x000510E4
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

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00052CF0 File Offset: 0x000510F0
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x00052D08 File Offset: 0x00051108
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

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x00052D14 File Offset: 0x00051114
		// (set) Token: 0x0600083C RID: 2108 RVA: 0x00052D2C File Offset: 0x0005112C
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

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x00052D38 File Offset: 0x00051138
		// (set) Token: 0x0600083E RID: 2110 RVA: 0x00052D50 File Offset: 0x00051150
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

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x00052D5C File Offset: 0x0005115C
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x00052D74 File Offset: 0x00051174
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

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x00052D80 File Offset: 0x00051180
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x00052D98 File Offset: 0x00051198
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

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00052DA4 File Offset: 0x000511A4
		// (set) Token: 0x06000844 RID: 2116 RVA: 0x00052DBC File Offset: 0x000511BC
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

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x00052E6C File Offset: 0x0005126C
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00052E84 File Offset: 0x00051284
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

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00052E90 File Offset: 0x00051290
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x00052EA8 File Offset: 0x000512A8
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

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00052EB4 File Offset: 0x000512B4
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00052ECC File Offset: 0x000512CC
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

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00052ED8 File Offset: 0x000512D8
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x00052EF0 File Offset: 0x000512F0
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

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x00052EFC File Offset: 0x000512FC
		// (set) Token: 0x0600084E RID: 2126 RVA: 0x00052F14 File Offset: 0x00051314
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

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00052F20 File Offset: 0x00051320
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00052F38 File Offset: 0x00051338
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

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00052F98 File Offset: 0x00051398
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x00052FB0 File Offset: 0x000513B0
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

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00052FBC File Offset: 0x000513BC
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x00052FD4 File Offset: 0x000513D4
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

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00052FE0 File Offset: 0x000513E0
		// (set) Token: 0x06000856 RID: 2134 RVA: 0x00052FF8 File Offset: 0x000513F8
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

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00053004 File Offset: 0x00051404
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x0005301C File Offset: 0x0005141C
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00053028 File Offset: 0x00051428
		// (set) Token: 0x0600085A RID: 2138 RVA: 0x00053040 File Offset: 0x00051440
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

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x0005304C File Offset: 0x0005144C
		// (set) Token: 0x0600085C RID: 2140 RVA: 0x00053064 File Offset: 0x00051464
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

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00053070 File Offset: 0x00051470
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00053088 File Offset: 0x00051488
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

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00053094 File Offset: 0x00051494
		// (set) Token: 0x06000860 RID: 2144 RVA: 0x000530AC File Offset: 0x000514AC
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

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x000530B8 File Offset: 0x000514B8
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x000530D0 File Offset: 0x000514D0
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

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x000530DC File Offset: 0x000514DC
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x000530F4 File Offset: 0x000514F4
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

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x00053100 File Offset: 0x00051500
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00053118 File Offset: 0x00051518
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

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00053124 File Offset: 0x00051524
		// (set) Token: 0x06000868 RID: 2152 RVA: 0x0005313C File Offset: 0x0005153C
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

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00053148 File Offset: 0x00051548
		// (set) Token: 0x0600086A RID: 2154 RVA: 0x00053160 File Offset: 0x00051560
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
				EventHandler value2 = new EventHandler(this.cmdIcon_Click);
				MouseEventHandler value3 = new MouseEventHandler(this.picIcon_MouseDown);
				bool flag = this._picIcon != null;
				if (flag)
				{
					this._picIcon.Click -= value2;
					this._picIcon.MouseDown -= value3;
				}
				this._picIcon = value;
				flag = (this._picIcon != null);
				if (flag)
				{
					this._picIcon.Click += value2;
					this._picIcon.MouseDown += value3;
				}
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x000531E8 File Offset: 0x000515E8
		// (set) Token: 0x0600086C RID: 2156 RVA: 0x00053200 File Offset: 0x00051600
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

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0005320C File Offset: 0x0005160C
		// (set) Token: 0x0600086E RID: 2158 RVA: 0x00053224 File Offset: 0x00051624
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

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00053284 File Offset: 0x00051684
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x0005329C File Offset: 0x0005169C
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

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x000532FC File Offset: 0x000516FC
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00053314 File Offset: 0x00051714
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

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00053320 File Offset: 0x00051720
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00053338 File Offset: 0x00051738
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

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00053344 File Offset: 0x00051744
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x0005335C File Offset: 0x0005175C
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

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00053368 File Offset: 0x00051768
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00053380 File Offset: 0x00051780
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

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x0005338C File Offset: 0x0005178C
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x000533A4 File Offset: 0x000517A4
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

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x000533B0 File Offset: 0x000517B0
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x000533C8 File Offset: 0x000517C8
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
				KeyEventHandler value2 = new KeyEventHandler(this.tvwAdminSystem_KeyDown);
				DragEventHandler value3 = new DragEventHandler(this.tvwAdminSystem_DragDrop);
				ItemDragEventHandler value4 = new ItemDragEventHandler(this.tvwAdminSystem_ItemDrag);
				DragEventHandler value5 = new DragEventHandler(this.tvwAdminSystem_DragEnter);
				TreeViewEventHandler value6 = new TreeViewEventHandler(this.tvwAdminSystem_AfterSelect);
				EventHandler value7 = new EventHandler(this.tvwAdminSystem_DoubleClick);
				MouseEventHandler value8 = new MouseEventHandler(this.tvwFunction_MouseDown);
				EventHandler value9 = new EventHandler(this.tvwAdminSystem_Click);
				bool flag = this._tvwAdminSystem != null;
				if (flag)
				{
					this._tvwAdminSystem.KeyDown -= value2;
					this._tvwAdminSystem.DragDrop -= value3;
					this._tvwAdminSystem.ItemDrag -= value4;
					this._tvwAdminSystem.DragEnter -= value5;
					this._tvwAdminSystem.AfterSelect -= value6;
					this._tvwAdminSystem.DoubleClick -= value7;
					this._tvwAdminSystem.MouseDown -= value8;
					this._tvwAdminSystem.Click -= value9;
				}
				this._tvwAdminSystem = value;
				flag = (this._tvwAdminSystem != null);
				if (flag)
				{
					this._tvwAdminSystem.KeyDown += value2;
					this._tvwAdminSystem.DragDrop += value3;
					this._tvwAdminSystem.ItemDrag += value4;
					this._tvwAdminSystem.DragEnter += value5;
					this._tvwAdminSystem.AfterSelect += value6;
					this._tvwAdminSystem.DoubleClick += value7;
					this._tvwAdminSystem.MouseDown += value8;
					this._tvwAdminSystem.Click += value9;
				}
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00053550 File Offset: 0x00051950
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00053568 File Offset: 0x00051968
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

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00053574 File Offset: 0x00051974
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x0005358C File Offset: 0x0005198C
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

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x000535EC File Offset: 0x000519EC
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00053604 File Offset: 0x00051A04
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

		// Token: 0x06000884 RID: 2180 RVA: 0x0005833C File Offset: 0x0005673C
		private void Flashing()
		{
			this.mv_oFlashForm.ShowDialog();
		}

		// Token: 0x06000885 RID: 2181 RVA: 0x0005834C File Offset: 0x0005674C
		private void Initialize(object sender, EventArgs e)
		{
			try
			{
				clsBuildTreeView sv_clsBuildTreeView = new clsBuildTreeView();
				GC.Collect();
				NLogAction.Log.Trace("GetRegValueForOptions...");
				globalModule.GetRegValueForOptions();
				this.tvwAdminSystem.BeginUpdate();
				sv_clsBuildTreeView.BuildTreeView(this.tvwAdminSystem, this.imgAdminnistration);
				NLogAction.Log.Trace("CreateContextMenu...");
				this.CreateContextMenu();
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
				NLogAction.Log.Trace("tvwAdminSystem_Click...");
				this.tvwAdminSystem_Click(RuntimeHelpers.GetObjectValue(sender), e);
				NLogAction.Log.Trace("BuildMainMenu...");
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
				NLogAction.Log.Trace("Initialize.Exception..." + ex.Message);
			}
		}

		// Token: 0x06000886 RID: 2182 RVA: 0x000586F8 File Offset: 0x00056AF8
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

		// Token: 0x06000887 RID: 2183 RVA: 0x00058994 File Offset: 0x00056D94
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

		// Token: 0x06000888 RID: 2184 RVA: 0x000591BC File Offset: 0x000575BC
		private void QTHT_Load(object sender, EventArgs e)
		{
			this.grdFunction.MouseDown += this.grdFunction_MouseDown;
			this.grdFunction.DoubleClick += this.grdFunction_DoubleClick;
			this.grdFunction.CurrentCellChanged += this.grdFunction_CurrentCellChanged;
			globalModule.gv_oTTT.SetToolTip(this.picIcon, "Click vào đây để chọn Icon cho chức năng");
			NLogAction.Log.Trace("EnvisibleAllControls...");
			this.EnvisibleAllControls();
			bool flag = File.Exists(Application.StartupPath + "\\Introduction.rtf");
			if (flag)
			{
				this.label5.LoadFile(Application.StartupPath + "\\Introduction.rtf");
			}
			NLogAction.Log.Trace("Call LoginSystem...");
			flag = this.LoginSystem(RuntimeHelpers.GetObjectValue(sender), e);
			if (!flag)
			{
				Application.Exit();
			}
		}

		// Token: 0x06000889 RID: 2185 RVA: 0x000592A4 File Offset: 0x000576A4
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
				NLogAction.Log.Trace("CheckTable Sys_MANAGEMENTUNIT...");
				flag = !clsUtil.CheckTable("Sys_MANAGEMENTUNIT", "");
				if (flag)
				{
					new Frm_AddBranch
					{
						mv_bInsert = true
					}.ShowDialog();
				}
				NLogAction.Log.Trace("CheckTable Sys_MANAGEMENTUNIT-->Branch...");
				flag = !clsUtil.CheckTable("Sys_MANAGEMENTUNIT", "PK_sBranchID=N'" + globalModule.gv_sBranchID + "'");
				if (flag)
				{
					MessageBox.Show("Không tồn tại chi nhánh làm việc có mã: " + globalModule.gv_sBranchID + " trong CSDL. Đề nghị bạn chỉnh lại thông tin file cấu hình cho đúng", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					LoginSystem = false;
				}
				else
				{
					NLogAction.Log.Trace("CheckTable Sys_ADMINISTRATOR-->Thêm quản trị hệ thống...");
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
						catch (Exception ex)
						{
							NLogAction.Log.Trace("Exception Of CheckTable..." + ex.Message);
						}
					}
					frmLogin sv_oLoginForm = new frmLogin();
					NLogAction.Log.Trace("sv_oLoginForm.ShowDialog()...");
					sv_oLoginForm.ShowDialog();
					try
					{
						flag = globalModule.gv_bLoginSuccess;
						if (flag)
						{
							Application.DoEvents();
							NLogAction.Log.Trace("Prepare Initialize...");
							this.Initialize(RuntimeHelpers.GetObjectValue(sender), e);
							Application.DoEvents();
							this.tbrAdminSystem.Buttons[0].Enabled = false;
						}
						else
						{
							this.tbrAdminSystem.Buttons[0].Enabled = true;
						}
						this.getShortCutKey();
						this.Splitter2.Height = 3;
						LoginSystem = true;
					}
					catch (Exception ex2)
					{
						NLogAction.Log.Trace("LoginSystem.Exception-->" + ex2.Message);
						this.mv_oFlashForm.thre.Abort();
						this.mv_oFlashForm.Close();
					}
				}
			}
			return LoginSystem;
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00059538 File Offset: 0x00057938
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

		// Token: 0x0600088B RID: 2187 RVA: 0x0005979C File Offset: 0x00057B9C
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

		// Token: 0x0600088C RID: 2188 RVA: 0x0005980C File Offset: 0x00057C0C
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

		// Token: 0x0600088D RID: 2189 RVA: 0x000599A8 File Offset: 0x00057DA8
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

		// Token: 0x0600088E RID: 2190 RVA: 0x00059A7C File Offset: 0x00057E7C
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

		// Token: 0x0600088F RID: 2191 RVA: 0x00059E20 File Offset: 0x00058220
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

		// Token: 0x06000890 RID: 2192 RVA: 0x00059E70 File Offset: 0x00058270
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

		// Token: 0x06000891 RID: 2193 RVA: 0x0005A10C File Offset: 0x0005850C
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
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x0005A68C File Offset: 0x00058A8C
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

		// Token: 0x06000893 RID: 2195 RVA: 0x0005A884 File Offset: 0x00058C84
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

		// Token: 0x06000894 RID: 2196 RVA: 0x0005AA80 File Offset: 0x00058E80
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
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x0005AB10 File Offset: 0x00058F10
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
		}

		// Token: 0x06000896 RID: 2198 RVA: 0x0005ABBC File Offset: 0x00058FBC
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

		// Token: 0x06000897 RID: 2199 RVA: 0x0005AEFC File Offset: 0x000592FC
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

		// Token: 0x06000898 RID: 2200 RVA: 0x0005AF4C File Offset: 0x0005934C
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

		// Token: 0x06000899 RID: 2201 RVA: 0x0005B100 File Offset: 0x00059500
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

		// Token: 0x0600089A RID: 2202 RVA: 0x0005B190 File Offset: 0x00059590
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

		// Token: 0x0600089B RID: 2203 RVA: 0x0005B458 File Offset: 0x00059858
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

		// Token: 0x0600089C RID: 2204 RVA: 0x0005B504 File Offset: 0x00059904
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

		// Token: 0x0600089D RID: 2205 RVA: 0x0005B7B0 File Offset: 0x00059BB0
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

		// Token: 0x0600089E RID: 2206 RVA: 0x0005B800 File Offset: 0x00059C00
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

		// Token: 0x0600089F RID: 2207 RVA: 0x0005B8E4 File Offset: 0x00059CE4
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

		// Token: 0x060008A0 RID: 2208 RVA: 0x0005BBD0 File Offset: 0x00059FD0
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

		// Token: 0x060008A1 RID: 2209 RVA: 0x0005BC38 File Offset: 0x0005A038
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

		// Token: 0x060008A2 RID: 2210 RVA: 0x0005BE2C File Offset: 0x0005A22C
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

		// Token: 0x060008A3 RID: 2211 RVA: 0x0005C020 File Offset: 0x0005A420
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
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x0005C128 File Offset: 0x0005A528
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

		// Token: 0x060008A5 RID: 2213 RVA: 0x0005C1F0 File Offset: 0x0005A5F0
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

		// Token: 0x060008A6 RID: 2214 RVA: 0x0005C4A4 File Offset: 0x0005A8A4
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

		// Token: 0x060008A7 RID: 2215 RVA: 0x0005C850 File Offset: 0x0005AC50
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

		// Token: 0x060008A8 RID: 2216 RVA: 0x0005C8DC File Offset: 0x0005ACDC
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

		// Token: 0x060008A9 RID: 2217 RVA: 0x0005CA74 File Offset: 0x0005AE74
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

		// Token: 0x060008AA RID: 2218 RVA: 0x0005CBA4 File Offset: 0x0005AFA4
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

		// Token: 0x060008AB RID: 2219 RVA: 0x0005D194 File Offset: 0x0005B594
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

		// Token: 0x060008AC RID: 2220 RVA: 0x0005EC64 File Offset: 0x0005D064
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
					if (!flag2)
					{
						this.tvwAdminSystem.ContextMenu = this.mv_oContextMenuForLeafRole;
					}
					this.ms_ChooseContextMenu(this.tvwAdminSystem.SelectedNode, Conversions.ToString(this.tvwAdminSystem.SelectedNode.Tag));
					flag2 = (this.tvwAdminSystem.SelectedNode != this.tvwAdminSystem.TopNode);
					if (flag2)
					{
						this.mv_oNode = this.tvwAdminSystem.SelectedNode;
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x0005ED90 File Offset: 0x0005D190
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

		// Token: 0x060008AE RID: 2222 RVA: 0x0005EF10 File Offset: 0x0005D310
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

		// Token: 0x060008AF RID: 2223 RVA: 0x0005EFB4 File Offset: 0x0005D3B4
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

		// Token: 0x060008B0 RID: 2224 RVA: 0x0005FABC File Offset: 0x0005DEBC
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

		// Token: 0x060008B1 RID: 2225 RVA: 0x0005FC48 File Offset: 0x0005E048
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

		// Token: 0x060008B2 RID: 2226 RVA: 0x00060098 File Offset: 0x0005E498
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

		// Token: 0x060008B3 RID: 2227 RVA: 0x00060498 File Offset: 0x0005E898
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

		// Token: 0x060008B4 RID: 2228 RVA: 0x00060568 File Offset: 0x0005E968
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

		// Token: 0x060008B5 RID: 2229 RVA: 0x000605F4 File Offset: 0x0005E9F4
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

		// Token: 0x060008B6 RID: 2230 RVA: 0x000606C4 File Offset: 0x0005EAC4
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
							this.grdChildRole.Dock = DockStyle.Fill;
							flag = (globalModule.gv_intSubSysID == Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1)));
							if (!flag)
							{
								globalModule.gv_bChangeToolBar = true;
							}
							globalModule.gv_intCurrRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							globalModule.gv_intSubSysID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							globalModule.gv_sSubSysName = pv_oNode.Text;
							try
							{
								int sv_iParentRoleID = Conversions.ToInteger(this.tvwAdminSystem.SelectedNode.Tag.ToString().Substring(this.tvwAdminSystem.SelectedNode.Tag.ToString().IndexOf("#") + 1));
								string sPath = Conversions.ToString(globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iParentRoleID))[0]["sImgPath"]);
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

		// Token: 0x060008B7 RID: 2231 RVA: 0x00060A74 File Offset: 0x0005EE74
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

		// Token: 0x060008B8 RID: 2232 RVA: 0x00060B58 File Offset: 0x0005EF58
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

		// Token: 0x060008B9 RID: 2233 RVA: 0x00060C0C File Offset: 0x0005F00C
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

		// Token: 0x060008BA RID: 2234 RVA: 0x000610B4 File Offset: 0x0005F4B4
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

		// Token: 0x060008BB RID: 2235 RVA: 0x00061108 File Offset: 0x0005F508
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

		// Token: 0x060008BC RID: 2236 RVA: 0x0006135C File Offset: 0x0005F75C
		private void BackUpAndRestoreDB(object sender, EventArgs e)
		{
			MessageBox.Show("Bạn có thể chạy chức năng này bằng tiện ích BackupAndRestore.exe. Trong trường hợp RestoreDB bạn phải thoát khỏi mọi ứng dụng đang chạy trên CSDL muốn Restore", globalModule.gv_sAnnouncement, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00061374 File Offset: 0x0005F774
		private void GenCode(object sender, EventArgs e)
		{
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00061378 File Offset: 0x0005F778
		private void UpdateBranchInfor(object sender, EventArgs e)
		{
			new Frm_AddBranch
			{
				mv_bInsert = false
			}.ShowDialog();
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0006139C File Offset: 0x0005F79C
		private void InsertBranchInfor(object sender, EventArgs e)
		{
			new Frm_AddBranch
			{
				mv_bInsert = true
			}.ShowDialog();
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x000613C0 File Offset: 0x0005F7C0
		private void MsgMan(object sender, EventArgs e)
		{
			frmMessageList sv_oForm = new frmMessageList();
			sv_oForm.ShowDialog();
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x000613DC File Offset: 0x0005F7DC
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

		// Token: 0x060008C2 RID: 2242 RVA: 0x0006141C File Offset: 0x0005F81C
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

		// Token: 0x060008C3 RID: 2243 RVA: 0x00061454 File Offset: 0x0005F854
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

		// Token: 0x060008C4 RID: 2244 RVA: 0x000614A4 File Offset: 0x0005F8A4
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

		// Token: 0x060008C5 RID: 2245 RVA: 0x000614E4 File Offset: 0x0005F8E4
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

		// Token: 0x060008C6 RID: 2246 RVA: 0x00061524 File Offset: 0x0005F924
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

		// Token: 0x060008C7 RID: 2247 RVA: 0x00061564 File Offset: 0x0005F964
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

		// Token: 0x060008C8 RID: 2248 RVA: 0x000615D0 File Offset: 0x0005F9D0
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

		// Token: 0x060008C9 RID: 2249 RVA: 0x00061670 File Offset: 0x0005FA70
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

		// Token: 0x060008CA RID: 2250 RVA: 0x000616E4 File Offset: 0x0005FAE4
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

		// Token: 0x060008CB RID: 2251 RVA: 0x0006176C File Offset: 0x0005FB6C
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

		// Token: 0x060008CC RID: 2252 RVA: 0x000617AC File Offset: 0x0005FBAC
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

		// Token: 0x060008CD RID: 2253 RVA: 0x0006190C File Offset: 0x0005FD0C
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

		// Token: 0x060008CE RID: 2254 RVA: 0x000619C8 File Offset: 0x0005FDC8
		private void tvwRolesForGroup_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				bool gv_bCanDblClickToGetRolesForUser = globalModule.gv_bCanDblClickToGetRolesForUser;
				if (gv_bCanDblClickToGetRolesForUser)
				{
					this.GetRoles();
				}
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x060008CF RID: 2255 RVA: 0x00061A18 File Offset: 0x0005FE18
		public void GetRoles()
		{
			try
			{
				this.Cursor = Cursors.WaitCursor;
				this.ms_FindAllChildRolesOfGroup(this.tvwRolesForGroup.SelectedNode);
				this.ms_FindAllParentRolesOfGroup(this.tvwRolesForGroup.SelectedNode);
				this.Cursor = Cursors.Default;
			}
			catch (Exception ex)
			{
				this.Cursor = Cursors.Default;
			}
		}

		// Token: 0x060008D0 RID: 2256 RVA: 0x00061A94 File Offset: 0x0005FE94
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

		// Token: 0x060008D1 RID: 2257 RVA: 0x00061AD4 File Offset: 0x0005FED4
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

		// Token: 0x060008D2 RID: 2258 RVA: 0x00061B34 File Offset: 0x0005FF34
		private void lblLoading_Click(object sender, EventArgs e)
		{
			this.ShowCollection(RuntimeHelpers.GetObjectValue(sender), e);
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x00061B48 File Offset: 0x0005FF48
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

		// Token: 0x060008D4 RID: 2260 RVA: 0x00061FAC File Offset: 0x000603AC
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

		// Token: 0x060008D5 RID: 2261 RVA: 0x000626F8 File Offset: 0x00060AF8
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

		// Token: 0x060008D6 RID: 2262 RVA: 0x0006274C File Offset: 0x00060B4C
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

		// Token: 0x060008D7 RID: 2263 RVA: 0x00062A1C File Offset: 0x00060E1C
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

		// Token: 0x060008D8 RID: 2264 RVA: 0x00062B60 File Offset: 0x00060F60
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
				{
					bool flag = globalModule.gv_bCanDblClickToGetRolesForUser;
					if (flag)
					{
						this.tvwRolesForGroup_DoubleClick(RuntimeHelpers.GetObjectValue(sender), e);
					}
					else
					{
						this.GetRoles();
					}
					break;
				}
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

		// Token: 0x060008D9 RID: 2265 RVA: 0x00063018 File Offset: 0x00061418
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

		// Token: 0x060008DA RID: 2266 RVA: 0x000634BC File Offset: 0x000618BC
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

		// Token: 0x060008DB RID: 2267 RVA: 0x00063C4C File Offset: 0x0006204C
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

		// Token: 0x060008DC RID: 2268 RVA: 0x00063CA0 File Offset: 0x000620A0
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

		// Token: 0x060008DD RID: 2269 RVA: 0x00063CEC File Offset: 0x000620EC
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

		// Token: 0x060008DE RID: 2270 RVA: 0x00063D90 File Offset: 0x00062190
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

		// Token: 0x060008DF RID: 2271 RVA: 0x00064094 File Offset: 0x00062494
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

		// Token: 0x060008E0 RID: 2272 RVA: 0x000641D0 File Offset: 0x000625D0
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
				{
					bool temp = globalModule.gv_bCanDblClickToGetRolesForUser;
					globalModule.gv_bCanDblClickToGetRolesForUser = true;
					this.tvwRoleForUser_DoubleClick(RuntimeHelpers.GetObjectValue(sender), e);
					globalModule.gv_bCanDblClickToGetRolesForUser = temp;
					break;
				}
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

		// Token: 0x060008E1 RID: 2273 RVA: 0x000646D4 File Offset: 0x00062AD4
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

		// Token: 0x060008E2 RID: 2274 RVA: 0x00064850 File Offset: 0x00062C50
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

		// Token: 0x060008E3 RID: 2275 RVA: 0x000649DC File Offset: 0x00062DDC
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

		// Token: 0x060008E4 RID: 2276 RVA: 0x00064C30 File Offset: 0x00063030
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

		// Token: 0x060008E5 RID: 2277 RVA: 0x00064F08 File Offset: 0x00063308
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

		// Token: 0x060008E6 RID: 2278 RVA: 0x00065214 File Offset: 0x00063614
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

		// Token: 0x060008E7 RID: 2279 RVA: 0x00065518 File Offset: 0x00063918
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

		// Token: 0x060008E8 RID: 2280 RVA: 0x0006577C File Offset: 0x00063B7C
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

		// Token: 0x060008E9 RID: 2281 RVA: 0x000657E0 File Offset: 0x00063BE0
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

		// Token: 0x060008EA RID: 2282 RVA: 0x00065864 File Offset: 0x00063C64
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

		// Token: 0x060008EB RID: 2283 RVA: 0x00065E30 File Offset: 0x00064230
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

		// Token: 0x060008EC RID: 2284 RVA: 0x00065F48 File Offset: 0x00064348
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

		// Token: 0x060008ED RID: 2285 RVA: 0x000660BC File Offset: 0x000644BC
		private bool bIsLeafRoleHasChild(TreeNode pv_oNode)
		{
			return Strings.InStr(pv_oNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & this.bhasNoFunction(pv_oNode);
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x00066104 File Offset: 0x00064504
		private bool bIsLeafRole(TreeNode pv_oNode)
		{
			return Strings.InStr(pv_oNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & pv_oNode.GetNodeCount(false) == 0 & this.bhasNoFunction(pv_oNode);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x00066154 File Offset: 0x00064554
		private bool bIsSubSystemNode(TreeNode pv_oNode)
		{
			return Operators.ConditionalCompareObjectEqual(pv_oNode.Parent.Tag, "ROOTROLE#-2", false);
		}

		// Token: 0x060008F0 RID: 2288 RVA: 0x0006618C File Offset: 0x0006458C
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

		// Token: 0x060008F1 RID: 2289 RVA: 0x000662A8 File Offset: 0x000646A8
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

		// Token: 0x060008F2 RID: 2290 RVA: 0x00066360 File Offset: 0x00064760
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

		// Token: 0x060008F3 RID: 2291 RVA: 0x000663F8 File Offset: 0x000647F8
		private void TabCtr_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.mv_intTabIndex = this.TabCtr.SelectedTab.TabIndex;
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x00066414 File Offset: 0x00064814
		private void TabControl2_SelectedIndexChanged(object sender, EventArgs e)
		{
			this.mv_intGroupTabIndex = this.TabControl2.SelectedTab.TabIndex;
		}

		// Token: 0x060008F5 RID: 2293 RVA: 0x00066430 File Offset: 0x00064830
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

		// Token: 0x060008F6 RID: 2294 RVA: 0x000664CC File Offset: 0x000648CC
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

		// Token: 0x060008F7 RID: 2295 RVA: 0x00066640 File Offset: 0x00064A40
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

		// Token: 0x060008F8 RID: 2296 RVA: 0x000667D0 File Offset: 0x00064BD0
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

		// Token: 0x060008F9 RID: 2297 RVA: 0x000669B0 File Offset: 0x00064DB0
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

		// Token: 0x060008FA RID: 2298 RVA: 0x00066BC0 File Offset: 0x00064FC0
		private void cmdIcon_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x060008FB RID: 2299 RVA: 0x00066BC4 File Offset: 0x00064FC4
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

		// Token: 0x060008FC RID: 2300 RVA: 0x00066D20 File Offset: 0x00065120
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

		// Token: 0x060008FD RID: 2301 RVA: 0x00066E28 File Offset: 0x00065228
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

		// Token: 0x060008FE RID: 2302 RVA: 0x00066ED8 File Offset: 0x000652D8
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

		// Token: 0x060008FF RID: 2303 RVA: 0x00066F88 File Offset: 0x00065388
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

		// Token: 0x06000900 RID: 2304 RVA: 0x00067268 File Offset: 0x00065668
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

		// Token: 0x06000901 RID: 2305 RVA: 0x0006745C File Offset: 0x0006585C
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

		// Token: 0x06000902 RID: 2306 RVA: 0x00067614 File Offset: 0x00065A14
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

		// Token: 0x06000903 RID: 2307 RVA: 0x00067730 File Offset: 0x00065B30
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
						globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID))[0]["sImgPath"] = fileDiag.FileName;
						globalModule.gv_dsRole.Tables[0].AcceptChanges();
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x0006782C File Offset: 0x00065C2C
		private void ShowCollection(object sender, EventArgs e)
		{
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00067830 File Offset: 0x00065C30
		private void TabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00067834 File Offset: 0x00065C34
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

		// Token: 0x06000907 RID: 2311 RVA: 0x0006789C File Offset: 0x00065C9C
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

		// Token: 0x06000908 RID: 2312 RVA: 0x00067914 File Offset: 0x00065D14
		private string IsNull_VN(object pv_obj)
		{
			return Conversions.ToString(Interaction.IIf(Information.IsDBNull(RuntimeHelpers.GetObjectValue(pv_obj)), " ", pv_obj.ToString()));
		}

		// Token: 0x06000909 RID: 2313 RVA: 0x00067948 File Offset: 0x00065D48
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

		// Token: 0x0600090A RID: 2314 RVA: 0x00067A00 File Offset: 0x00065E00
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

		// Token: 0x0600090B RID: 2315 RVA: 0x00067AB8 File Offset: 0x00065EB8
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

		// Token: 0x0600090C RID: 2316 RVA: 0x00067B24 File Offset: 0x00065F24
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

		// Token: 0x0600090D RID: 2317 RVA: 0x00067B90 File Offset: 0x00065F90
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

		// Token: 0x0600090E RID: 2318 RVA: 0x00067BFC File Offset: 0x00065FFC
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

		// Token: 0x0600090F RID: 2319 RVA: 0x00067C4C File Offset: 0x0006604C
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

		// Token: 0x06000910 RID: 2320 RVA: 0x00067C9C File Offset: 0x0006609C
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

		// Token: 0x06000911 RID: 2321 RVA: 0x00067CDC File Offset: 0x000660DC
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

		// Token: 0x06000912 RID: 2322 RVA: 0x00067D60 File Offset: 0x00066160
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

		// Token: 0x06000913 RID: 2323 RVA: 0x00067DE4 File Offset: 0x000661E4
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

		// Token: 0x06000914 RID: 2324 RVA: 0x00067E68 File Offset: 0x00066268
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

		// Token: 0x06000915 RID: 2325 RVA: 0x00067EEC File Offset: 0x000662EC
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

		// Token: 0x06000916 RID: 2326 RVA: 0x00067F4C File Offset: 0x0006634C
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

		// Token: 0x06000917 RID: 2327 RVA: 0x00067F88 File Offset: 0x00066388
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

		// Token: 0x06000918 RID: 2328 RVA: 0x000681A0 File Offset: 0x000665A0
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

		// Token: 0x06000919 RID: 2329 RVA: 0x000682A0 File Offset: 0x000666A0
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

		// Token: 0x04000345 RID: 837
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000346 RID: 838
		private const byte CtrlMask = 8;

		// Token: 0x04000347 RID: 839
		private TreeNode mv_oNode;

		// Token: 0x04000348 RID: 840
		private ToolTip mv_oTTT;

		// Token: 0x04000349 RID: 841
		private string mv_sUID;

		// Token: 0x0400034A RID: 842
		private int mv_GroupID;

		// Token: 0x0400034B RID: 843
		private string mv_GroupName;

		// Token: 0x0400034C RID: 844
		private DataTable mv_oDT;

		// Token: 0x0400034D RID: 845
		private DataTable mv_oDTRolesForUser;

		// Token: 0x0400034E RID: 846
		private DataTable mv_oDTRolesForGroup;

		// Token: 0x0400034F RID: 847
		private ContextMenu mv_oContextMenuForRootFunction;

		// Token: 0x04000350 RID: 848
		private ContextMenu mv_oContextMenuForLeafFunction;

		// Token: 0x04000351 RID: 849
		private ContextMenu mv_oContextMenuForRootGroup;

		// Token: 0x04000352 RID: 850
		private ContextMenu mv_oContextMenuForLeafGroup;

		// Token: 0x04000353 RID: 851
		private ContextMenu mv_oContextMenuForRootUser;

		// Token: 0x04000354 RID: 852
		private ContextMenu mv_oContextMenuForLeafUser;

		// Token: 0x04000355 RID: 853
		private ContextMenu mv_oContextMenuForRootRole;

		// Token: 0x04000356 RID: 854
		private ContextMenu mv_oContextMenuForSubSystem;

		// Token: 0x04000357 RID: 855
		private ContextMenu mv_oContextMenuForMenuLevel1;

		// Token: 0x04000358 RID: 856
		private ContextMenu mv_oContextMenuForLeafRole;

		// Token: 0x04000359 RID: 857
		private ContextMenu mv_oContextMenuForLeafRoleWithoutFunction;

		// Token: 0x0400035A RID: 858
		private ContextMenu mv_oContextMenuForLeafRoleHasChild;

		// Token: 0x0400035B RID: 859
		private ContextMenu mv_oContextMenuForParam;

		// Token: 0x0400035C RID: 860
		private ContextMenu mv_oContextMenuForTbr;

		// Token: 0x0400035D RID: 861
		private ToolStripMenuItem mnuSystem;

		// Token: 0x0400035E RID: 862
		private ToolStripMenuItem mnuGroupUser;

		// Token: 0x0400035F RID: 863
		private ToolStripMenuItem mnuUser;

		// Token: 0x04000360 RID: 864
		private ToolStripMenuItem mnuFunction;

		// Token: 0x04000361 RID: 865
		private ToolStripMenuItem mnuRole;

		// Token: 0x04000362 RID: 866
		private ToolStripMenuItem mnuParameter;

		// Token: 0x04000363 RID: 867
		private ToolStripMenuItem mnuUtility;

		// Token: 0x04000364 RID: 868
		private ToolStripMenuItem mnuUpdateVersion;

		// Token: 0x04000365 RID: 869
		private ToolStripMenuItem mnuHelp;

		// Token: 0x04000366 RID: 870
		private int mv_intTabIndex;

		// Token: 0x04000367 RID: 871
		private int mv_intGroupTabIndex;

		// Token: 0x04000368 RID: 872
		private ArrayList mv_arrNode;

		// Token: 0x04000369 RID: 873
		private bool mv_bFound;

		// Token: 0x0400036A RID: 874
		private bool mv_bLoading;

		// Token: 0x0400036B RID: 875
		private Thread mv_objThreadFlash;

		// Token: 0x0400036C RID: 876
		private frmSplash mv_oFlashForm;

		// Token: 0x0400036D RID: 877
		public DataSet mv_dsIconPathForToolBarButton;

		// Token: 0x0400036E RID: 878
		public ImageList mv_objImageListForToolBarButton;

		// Token: 0x0400036F RID: 879
		public ArrayList mv_objImgForToolBarButton;

		// Token: 0x04000370 RID: 880
		[AccessedThroughProperty("pnlGroupUser")]
		private Panel _pnlGroupUser;

		// Token: 0x04000371 RID: 881
		[AccessedThroughProperty("Splitter3")]
		private Splitter _Splitter3;

		// Token: 0x04000372 RID: 882
		[AccessedThroughProperty("Panel5")]
		private Panel _Panel5;

		// Token: 0x04000373 RID: 883
		[AccessedThroughProperty("TabControl2")]
		private TabControl _TabControl2;

		// Token: 0x04000374 RID: 884
		[AccessedThroughProperty("TabPage3")]
		private TabPage _TabPage3;

		// Token: 0x04000375 RID: 885
		[AccessedThroughProperty("tvwRolesForGroup")]
		private TreeView _tvwRolesForGroup;

		// Token: 0x04000376 RID: 886
		[AccessedThroughProperty("TabPage4")]
		private TabPage _TabPage4;

		// Token: 0x04000377 RID: 887
		[AccessedThroughProperty("Panel6")]
		private Panel _Panel6;

		// Token: 0x04000378 RID: 888
		[AccessedThroughProperty("Panel7")]
		private Panel _Panel7;

		// Token: 0x04000379 RID: 889
		[AccessedThroughProperty("chkIsAdmin")]
		private CheckBox _chkIsAdmin;

		// Token: 0x0400037A RID: 890
		[AccessedThroughProperty("cmdRemoveRightOfGroup")]
		private Button _cmdRemoveRightOfGroup;

		// Token: 0x0400037B RID: 891
		[AccessedThroughProperty("cmdGetRightForGroup")]
		private Button _cmdGetRightForGroup;

		// Token: 0x0400037C RID: 892
		[AccessedThroughProperty("grdRoleForGroup")]
		private DataGridView _grdRoleForGroup;

		// Token: 0x0400037D RID: 893
		[AccessedThroughProperty("pnl1")]
		private Panel _pnl1;

		// Token: 0x0400037E RID: 894
		[AccessedThroughProperty("Splitter2")]
		private Splitter _Splitter2;

		// Token: 0x0400037F RID: 895
		[AccessedThroughProperty("Panel2")]
		private Panel _Panel2;

		// Token: 0x04000380 RID: 896
		[AccessedThroughProperty("TabCtr")]
		private TabControl _TabCtr;

		// Token: 0x04000381 RID: 897
		[AccessedThroughProperty("TabPageRole")]
		private TabPage _TabPageRole;

		// Token: 0x04000382 RID: 898
		[AccessedThroughProperty("tvwRoleForUser")]
		private TreeView _tvwRoleForUser;

		// Token: 0x04000383 RID: 899
		[AccessedThroughProperty("TabPageUser")]
		private TabPage _TabPageUser;

		// Token: 0x04000384 RID: 900
		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		// Token: 0x04000385 RID: 901
		[AccessedThroughProperty("Panel3")]
		private Panel _Panel3;

		// Token: 0x04000386 RID: 902
		[AccessedThroughProperty("chkAllRole")]
		private CheckBox _chkAllRole;

		// Token: 0x04000387 RID: 903
		[AccessedThroughProperty("cmdMoveRight")]
		private Button _cmdMoveRight;

		// Token: 0x04000388 RID: 904
		[AccessedThroughProperty("cmdGetRight")]
		private Button _cmdGetRight;

		// Token: 0x04000389 RID: 905
		[AccessedThroughProperty("grdGroup")]
		private DataGridView _grdGroup;

		// Token: 0x0400038A RID: 906
		[AccessedThroughProperty("grdUser")]
		private DataGrid _grdUser;

		// Token: 0x0400038B RID: 907
		[AccessedThroughProperty("Sys_Users")]
		private DataGridTableStyle _Sys_Users;

		// Token: 0x0400038C RID: 908
		[AccessedThroughProperty("DataGridTextBoxColumn4")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn4;

		// Token: 0x0400038D RID: 909
		[AccessedThroughProperty("DataGridTextBoxColumn3")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn3;

		// Token: 0x0400038E RID: 910
		[AccessedThroughProperty("DataGridTextBoxColumn2")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn2;

		// Token: 0x0400038F RID: 911
		[AccessedThroughProperty("DataGridTextBoxColumn1")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn1;

		// Token: 0x04000390 RID: 912
		[AccessedThroughProperty("DataGridTextBoxColumn33")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn33;

		// Token: 0x04000391 RID: 913
		[AccessedThroughProperty("grdRolesForUsers")]
		private DataGrid _grdRolesForUsers;

		// Token: 0x04000392 RID: 914
		[AccessedThroughProperty("SysRFU")]
		private DataGridTableStyle _SysRFU;

		// Token: 0x04000393 RID: 915
		[AccessedThroughProperty("DataGridTextBoxColumn10")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn10;

		// Token: 0x04000394 RID: 916
		[AccessedThroughProperty("DataGridTextBoxColumn11")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn11;

		// Token: 0x04000395 RID: 917
		[AccessedThroughProperty("DataGridTextBoxColumn12")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn12;

		// Token: 0x04000396 RID: 918
		[AccessedThroughProperty("DataGridTextBoxColumn13")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn13;

		// Token: 0x04000397 RID: 919
		[AccessedThroughProperty("DataGridTextBoxColumn36")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn36;

		// Token: 0x04000398 RID: 920
		[AccessedThroughProperty("DataGridTextBoxColumn39")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn39;

		// Token: 0x04000399 RID: 921
		[AccessedThroughProperty("DataGridTextBoxColumn40")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn40;

		// Token: 0x0400039A RID: 922
		[AccessedThroughProperty("DataGridTextBoxColumn41")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn41;

		// Token: 0x0400039B RID: 923
		[AccessedThroughProperty("DataGridTextBoxColumn42")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn42;

		// Token: 0x0400039C RID: 924
		[AccessedThroughProperty("DataGridTextBoxColumn43")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn43;

		// Token: 0x0400039D RID: 925
		[AccessedThroughProperty("DataGridTextBoxColumn44")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn44;

		// Token: 0x0400039E RID: 926
		[AccessedThroughProperty("GroupID")]
		private DataGridViewTextBoxColumn _GroupID;

		// Token: 0x0400039F RID: 927
		[AccessedThroughProperty("GroupName")]
		private DataGridViewTextBoxColumn _GroupName;

		// Token: 0x040003A0 RID: 928
		[AccessedThroughProperty("Column8")]
		private DataGridViewTextBoxColumn _Column8;

		// Token: 0x040003A1 RID: 929
		[AccessedThroughProperty("IsAdmin")]
		private DataGridViewTextBoxColumn _IsAdmin;

		// Token: 0x040003A2 RID: 930
		[AccessedThroughProperty("iRoleID")]
		private DataGridViewTextBoxColumn _iRoleID;

		// Token: 0x040003A3 RID: 931
		[AccessedThroughProperty("sRoleName")]
		private DataGridViewTextBoxColumn _sRoleName;

		// Token: 0x040003A4 RID: 932
		[AccessedThroughProperty("Column3")]
		private DataGridViewTextBoxColumn _Column3;

		// Token: 0x040003A5 RID: 933
		[AccessedThroughProperty("Column4")]
		private DataGridViewTextBoxColumn _Column4;

		// Token: 0x040003A6 RID: 934
		[AccessedThroughProperty("Column5")]
		private DataGridViewTextBoxColumn _Column5;

		// Token: 0x040003A7 RID: 935
		[AccessedThroughProperty("grdFunction")]
		private DataGrid _grdFunction;

		// Token: 0x040003A8 RID: 936
		[AccessedThroughProperty("SysFunctions")]
		private DataGridTableStyle _SysFunctions;

		// Token: 0x040003A9 RID: 937
		[AccessedThroughProperty("DataGridTextBoxColumn23")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn23;

		// Token: 0x040003AA RID: 938
		[AccessedThroughProperty("DataGridTextBoxColumn24")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn24;

		// Token: 0x040003AB RID: 939
		[AccessedThroughProperty("DataGridTextBoxColumn25")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn25;

		// Token: 0x040003AC RID: 940
		[AccessedThroughProperty("DataGridTextBoxColumn26")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn26;

		// Token: 0x040003AD RID: 941
		[AccessedThroughProperty("DataGridTextBoxColumn27")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn27;

		// Token: 0x040003AE RID: 942
		[AccessedThroughProperty("DataGridTextBoxColumn34")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn34;

		// Token: 0x040003AF RID: 943
		[AccessedThroughProperty("mnuMain")]
		private MenuStrip _mnuMain;

		// Token: 0x040003B0 RID: 944
		private DataSet mv_oDSForToolBarButton;

		// Token: 0x040003B2 RID: 946
		[AccessedThroughProperty("imgAdminnistration")]
		private ImageList _imgAdminnistration;

		// Token: 0x040003B3 RID: 947
		[AccessedThroughProperty("imlQuanTri")]
		private ImageList _imlQuanTri;

		// Token: 0x040003B4 RID: 948
		[AccessedThroughProperty("ToolBarButton1")]
		private ToolBarButton _ToolBarButton1;

		// Token: 0x040003B5 RID: 949
		[AccessedThroughProperty("ToolBarButton2")]
		private ToolBarButton _ToolBarButton2;

		// Token: 0x040003B6 RID: 950
		[AccessedThroughProperty("ToolBarButton3")]
		private ToolBarButton _ToolBarButton3;

		// Token: 0x040003B7 RID: 951
		[AccessedThroughProperty("ToolBarButton4")]
		private ToolBarButton _ToolBarButton4;

		// Token: 0x040003B8 RID: 952
		[AccessedThroughProperty("tbrAdminSystem")]
		private ToolBar _tbrAdminSystem;

		// Token: 0x040003B9 RID: 953
		[AccessedThroughProperty("StatusBar1")]
		private StatusBar _StatusBar1;

		// Token: 0x040003BA RID: 954
		[AccessedThroughProperty("pnl")]
		private Panel _pnl;

		// Token: 0x040003BB RID: 955
		[AccessedThroughProperty("grbRoleInfor")]
		private GroupBox _grbRoleInfor;

		// Token: 0x040003BC RID: 956
		[AccessedThroughProperty("Label1")]
		private Label _Label1;

		// Token: 0x040003BD RID: 957
		[AccessedThroughProperty("Label2")]
		private Label _Label2;

		// Token: 0x040003BE RID: 958
		[AccessedThroughProperty("Label3")]
		private Label _Label3;

		// Token: 0x040003BF RID: 959
		[AccessedThroughProperty("Label4")]
		private Label _Label4;

		// Token: 0x040003C0 RID: 960
		[AccessedThroughProperty("lblRoleName")]
		private Label _lblRoleName;

		// Token: 0x040003C1 RID: 961
		[AccessedThroughProperty("lblFunctionName")]
		private Label _lblFunctionName;

		// Token: 0x040003C2 RID: 962
		[AccessedThroughProperty("lblDLLName")]
		private Label _lblDLLName;

		// Token: 0x040003C3 RID: 963
		[AccessedThroughProperty("lblFormName")]
		private Label _lblFormName;

		// Token: 0x040003C4 RID: 964
		[AccessedThroughProperty("cmdGetFunctionForRole")]
		private Button _cmdGetFunctionForRole;

		// Token: 0x040003C5 RID: 965
		[AccessedThroughProperty("Timer1")]
		private System.Windows.Forms.Timer _Timer1;

		// Token: 0x040003C6 RID: 966
		[AccessedThroughProperty("DataGridTextBoxColumn6")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn6;

		// Token: 0x040003C7 RID: 967
		[AccessedThroughProperty("DataGridTextBoxColumn7")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn7;

		// Token: 0x040003C8 RID: 968
		[AccessedThroughProperty("DataGridTextBoxColumn8")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn8;

		// Token: 0x040003C9 RID: 969
		[AccessedThroughProperty("DataGridTextBoxColumn9")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn9;

		// Token: 0x040003CA RID: 970
		[AccessedThroughProperty("DataGridTableStyle1")]
		private DataGridTableStyle _DataGridTableStyle1;

		// Token: 0x040003CB RID: 971
		[AccessedThroughProperty("DataGridTextBoxColumn5")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn5;

		// Token: 0x040003CC RID: 972
		[AccessedThroughProperty("DataGridTextBoxColumn19")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn19;

		// Token: 0x040003CD RID: 973
		[AccessedThroughProperty("DataGridTextBoxColumn20")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn20;

		// Token: 0x040003CE RID: 974
		[AccessedThroughProperty("DataGridTextBoxColumn21")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn21;

		// Token: 0x040003CF RID: 975
		[AccessedThroughProperty("DataGridTextBoxColumn22")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn22;

		// Token: 0x040003D0 RID: 976
		[AccessedThroughProperty("txtFunctionID")]
		private TextBox _txtFunctionID;

		// Token: 0x040003D1 RID: 977
		[AccessedThroughProperty("grdChildRole")]
		private DataGrid _grdChildRole;

		// Token: 0x040003D2 RID: 978
		[AccessedThroughProperty("DataGridTextBoxColumn28")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn28;

		// Token: 0x040003D3 RID: 979
		[AccessedThroughProperty("DataGridTextBoxColumn29")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn29;

		// Token: 0x040003D4 RID: 980
		[AccessedThroughProperty("DataGridTextBoxColumn30")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn30;

		// Token: 0x040003D5 RID: 981
		[AccessedThroughProperty("DataGridTextBoxColumn31")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn31;

		// Token: 0x040003D6 RID: 982
		[AccessedThroughProperty("DataGridTextBoxColumn32")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn32;

		// Token: 0x040003D7 RID: 983
		[AccessedThroughProperty("SysRoles")]
		private DataGridTableStyle _SysRoles;

		// Token: 0x040003D8 RID: 984
		[AccessedThroughProperty("grdParamList")]
		private DataGrid _grdParamList;

		// Token: 0x040003D9 RID: 985
		[AccessedThroughProperty("SysParams")]
		private DataGridTableStyle _SysParams;

		// Token: 0x040003DA RID: 986
		[AccessedThroughProperty("DataGridTextBoxColumn14")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn14;

		// Token: 0x040003DB RID: 987
		[AccessedThroughProperty("DataGridTextBoxColumn15")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn15;

		// Token: 0x040003DC RID: 988
		[AccessedThroughProperty("DataGridTextBoxColumn16")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn16;

		// Token: 0x040003DD RID: 989
		[AccessedThroughProperty("DataGridTextBoxColumn17")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn17;

		// Token: 0x040003DE RID: 990
		[AccessedThroughProperty("cmdDelFunctionForRole")]
		private Button _cmdDelFunctionForRole;

		// Token: 0x040003DF RID: 991
		[AccessedThroughProperty("StatusBarPanel1")]
		private StatusBarPanel _StatusBarPanel1;

		// Token: 0x040003E0 RID: 992
		[AccessedThroughProperty("StatusBarPanel2")]
		private StatusBarPanel _StatusBarPanel2;

		// Token: 0x040003E1 RID: 993
		[AccessedThroughProperty("StatusBarPanel3")]
		private StatusBarPanel _StatusBarPanel3;

		// Token: 0x040003E2 RID: 994
		[AccessedThroughProperty("ToolBarButton5")]
		private ToolBarButton _ToolBarButton5;

		// Token: 0x040003E3 RID: 995
		[AccessedThroughProperty("ToolBarButton6")]
		private ToolBarButton _ToolBarButton6;

		// Token: 0x040003E4 RID: 996
		[AccessedThroughProperty("ToolBarButton7")]
		private ToolBarButton _ToolBarButton7;

		// Token: 0x040003E5 RID: 997
		[AccessedThroughProperty("ToolBarButton8")]
		private ToolBarButton _ToolBarButton8;

		// Token: 0x040003E6 RID: 998
		[AccessedThroughProperty("PrintDocument1")]
		private PrintDocument _PrintDocument1;

		// Token: 0x040003E7 RID: 999
		[AccessedThroughProperty("colEngName")]
		private DataGridTextBoxColumn _colEngName;

		// Token: 0x040003E8 RID: 1000
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x040003E9 RID: 1001
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x040003EA RID: 1002
		[AccessedThroughProperty("Label6")]
		private Label _Label6;

		// Token: 0x040003EB RID: 1003
		[AccessedThroughProperty("picIcon")]
		private PictureBox _picIcon;

		// Token: 0x040003EC RID: 1004
		[AccessedThroughProperty("Label7")]
		private Label _Label7;

		// Token: 0x040003ED RID: 1005
		[AccessedThroughProperty("CboValue")]
		private ComboBox _CboValue;

		// Token: 0x040003EE RID: 1006
		[AccessedThroughProperty("CboName")]
		private ComboBox _CboName;

		// Token: 0x040003EF RID: 1007
		[AccessedThroughProperty("tbrSearchTree")]
		private ToolBarButton _tbrSearchTree;

		// Token: 0x040003F0 RID: 1008
		[AccessedThroughProperty("DataGridTextBoxColumn18")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn18;

		// Token: 0x040003F1 RID: 1009
		[AccessedThroughProperty("DataGridTextBoxColumn35")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn35;

		// Token: 0x040003F2 RID: 1010
		[AccessedThroughProperty("label5")]
		private RichTextBox _label5;

		// Token: 0x040003F3 RID: 1011
		[AccessedThroughProperty("Splitter1")]
		private Splitter _Splitter1;

		// Token: 0x040003F4 RID: 1012
		[AccessedThroughProperty("tvwAdminSystem")]
		private TreeView _tvwAdminSystem;

		// Token: 0x040003F5 RID: 1013
		[AccessedThroughProperty("DataGridTextBoxColumn37")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn37;

		// Token: 0x040003F6 RID: 1014
		[AccessedThroughProperty("LinkLabel1")]
		private LinkLabel _LinkLabel1;

		// Token: 0x040003F7 RID: 1015
		[AccessedThroughProperty("DataGridTextBoxColumn38")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn38;
	}
}
