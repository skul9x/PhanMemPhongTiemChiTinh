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
	// Token: 0x02000019 RID: 25
	public partial class frm_ConfigurationOutput : Form
	{
		// Token: 0x060001B5 RID: 437 RVA: 0x00012258 File Offset: 0x00010658
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_ConfigurationOutput.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_ConfigurationOutput.__ENCList.Count == frm_ConfigurationOutput.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_ConfigurationOutput.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_ConfigurationOutput.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_ConfigurationOutput.__ENCList[num] = frm_ConfigurationOutput.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_ConfigurationOutput.__ENCList.RemoveRange(num, frm_ConfigurationOutput.__ENCList.Count - num);
						frm_ConfigurationOutput.__ENCList.Capacity = frm_ConfigurationOutput.__ENCList.Count;
					}
					frm_ConfigurationOutput.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x060001B6 RID: 438 RVA: 0x00012368 File Offset: 0x00010768
		public frm_ConfigurationOutput()
		{
			base.Load += this.frm_ConfigurationOutput_Load;
			frm_ConfigurationOutput.__ENCAddToList(this);
			this.mv_DSRoleForUsers = new DataSet();
			this.mv_DSRoleExport = new DataSet();
			this.mv_DSFunctions = new DataSet();
			this.mv_DSParams = new DataSet();
			this.mv_DSTbrBtn = new DataSet();
			this.mv_DSXML = new DataSet();
			this.mv_DS = new DataSet();
			this.mv_arrNode = new ArrayList();
			this.mv_bOutIn = false;
			this.mv_DSForImport = new DataSet();
			this.mv_DTNeededRoles = new DataTable();
			this.mv_sInsertUser = string.Empty;
			this.mv_bCancel = true;
			this.InitializeComponent();
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00012464 File Offset: 0x00010864
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x0001247C File Offset: 0x0001087C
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
				KeyEventHandler value2 = new KeyEventHandler(this.TabControl1_KeyDown);
				bool flag = this._TabControl1 != null;
				if (flag)
				{
					this._TabControl1.KeyDown -= value2;
				}
				this._TabControl1 = value;
				flag = (this._TabControl1 != null);
				if (flag)
				{
					this._TabControl1.KeyDown += value2;
				}
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000124DC File Offset: 0x000108DC
		// (set) Token: 0x060001BB RID: 443 RVA: 0x000124F4 File Offset: 0x000108F4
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

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00012500 File Offset: 0x00010900
		// (set) Token: 0x060001BD RID: 445 RVA: 0x00012518 File Offset: 0x00010918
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

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00012524 File Offset: 0x00010924
		// (set) Token: 0x060001BF RID: 447 RVA: 0x0001253C File Offset: 0x0001093C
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

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00012548 File Offset: 0x00010948
		// (set) Token: 0x060001C1 RID: 449 RVA: 0x00012560 File Offset: 0x00010960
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0001256C File Offset: 0x0001096C
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x00012584 File Offset: 0x00010984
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

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00012590 File Offset: 0x00010990
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x000125A8 File Offset: 0x000109A8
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

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x000125B4 File Offset: 0x000109B4
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x000125CC File Offset: 0x000109CC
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

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x000125D8 File Offset: 0x000109D8
		// (set) Token: 0x060001C9 RID: 457 RVA: 0x000125F0 File Offset: 0x000109F0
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

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060001CA RID: 458 RVA: 0x000125FC File Offset: 0x000109FC
		// (set) Token: 0x060001CB RID: 459 RVA: 0x00012614 File Offset: 0x00010A14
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

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001CC RID: 460 RVA: 0x00012620 File Offset: 0x00010A20
		// (set) Token: 0x060001CD RID: 461 RVA: 0x00012638 File Offset: 0x00010A38
		internal virtual TreeView tvwRoleOutput
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwRoleOutput;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				TreeViewEventHandler value2 = new TreeViewEventHandler(this.tvwRoleOutput_AfterCheck);
				MouseEventHandler value3 = new MouseEventHandler(this.tvwRoleOutput_MouseDown);
				TreeViewEventHandler value4 = new TreeViewEventHandler(this.tvwRoleOutput_AfterSelect);
				DragEventHandler value5 = new DragEventHandler(this.tvwRoleOutput_DragEnter);
				ItemDragEventHandler value6 = new ItemDragEventHandler(this.tvwRoleOutput_ItemDrag);
				bool flag = this._tvwRoleOutput != null;
				if (flag)
				{
					this._tvwRoleOutput.AfterCheck -= value2;
					this._tvwRoleOutput.MouseDown -= value3;
					this._tvwRoleOutput.AfterSelect -= value4;
					this._tvwRoleOutput.DragEnter -= value5;
					this._tvwRoleOutput.ItemDrag -= value6;
				}
				this._tvwRoleOutput = value;
				flag = (this._tvwRoleOutput != null);
				if (flag)
				{
					this._tvwRoleOutput.AfterCheck += value2;
					this._tvwRoleOutput.MouseDown += value3;
					this._tvwRoleOutput.AfterSelect += value4;
					this._tvwRoleOutput.DragEnter += value5;
					this._tvwRoleOutput.ItemDrag += value6;
				}
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00012740 File Offset: 0x00010B40
		// (set) Token: 0x060001CF RID: 463 RVA: 0x00012758 File Offset: 0x00010B58
		internal virtual TreeView tvwUserOutput
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwUserOutput;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.tvwUserOutput_Click);
				TreeViewEventHandler value3 = new TreeViewEventHandler(this.tvwUserOutput_AfterCheck);
				MouseEventHandler value4 = new MouseEventHandler(this.tvwUserOutput_MouseDown);
				bool flag = this._tvwUserOutput != null;
				if (flag)
				{
					this._tvwUserOutput.Click -= value2;
					this._tvwUserOutput.AfterCheck -= value3;
					this._tvwUserOutput.MouseDown -= value4;
				}
				this._tvwUserOutput = value;
				flag = (this._tvwUserOutput != null);
				if (flag)
				{
					this._tvwUserOutput.Click += value2;
					this._tvwUserOutput.AfterCheck += value3;
					this._tvwUserOutput.MouseDown += value4;
				}
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x00012808 File Offset: 0x00010C08
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x00012820 File Offset: 0x00010C20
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

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001D2 RID: 466 RVA: 0x00012880 File Offset: 0x00010C80
		// (set) Token: 0x060001D3 RID: 467 RVA: 0x00012898 File Offset: 0x00010C98
		internal virtual DataGrid grdListFunction_Output
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdListFunction_Output;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.grdListFunction_Output_Mouseup);
				EventHandler value3 = new EventHandler(this.grdListFunction_Output_CurrentCellChanged);
				NavigateEventHandler value4 = new NavigateEventHandler(this.grdListFunction_Output_Navigate);
				bool flag = this._grdListFunction_Output != null;
				if (flag)
				{
					this._grdListFunction_Output.MouseUp -= value2;
					this._grdListFunction_Output.CurrentCellChanged -= value3;
					this._grdListFunction_Output.Navigate -= value4;
				}
				this._grdListFunction_Output = value;
				flag = (this._grdListFunction_Output != null);
				if (flag)
				{
					this._grdListFunction_Output.MouseUp += value2;
					this._grdListFunction_Output.CurrentCellChanged += value3;
					this._grdListFunction_Output.Navigate += value4;
				}
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00012948 File Offset: 0x00010D48
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00012960 File Offset: 0x00010D60
		internal virtual DataGrid grdListParam_output
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdListParam_output;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.grdListParam_output_Mouseup);
				EventHandler value3 = new EventHandler(this.grdListParam_output_CurrentCellChanged);
				bool flag = this._grdListParam_output != null;
				if (flag)
				{
					this._grdListParam_output.MouseUp -= value2;
					this._grdListParam_output.CurrentCellChanged -= value3;
				}
				this._grdListParam_output = value;
				flag = (this._grdListParam_output != null);
				if (flag)
				{
					this._grdListParam_output.MouseUp += value2;
					this._grdListParam_output.CurrentCellChanged += value3;
				}
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x000129E8 File Offset: 0x00010DE8
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00012A00 File Offset: 0x00010E00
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

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00012A0C File Offset: 0x00010E0C
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00012A24 File Offset: 0x00010E24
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

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00012A30 File Offset: 0x00010E30
		// (set) Token: 0x060001DB RID: 475 RVA: 0x00012A48 File Offset: 0x00010E48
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

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001DC RID: 476 RVA: 0x00012A54 File Offset: 0x00010E54
		// (set) Token: 0x060001DD RID: 477 RVA: 0x00012A6C File Offset: 0x00010E6C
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

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00012A78 File Offset: 0x00010E78
		// (set) Token: 0x060001DF RID: 479 RVA: 0x00012A90 File Offset: 0x00010E90
		internal virtual DataGridBoolColumn DataGridBoolColumn2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridBoolColumn2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridBoolColumn2 = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x00012A9C File Offset: 0x00010E9C
		// (set) Token: 0x060001E1 RID: 481 RVA: 0x00012AB4 File Offset: 0x00010EB4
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

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x00012AC0 File Offset: 0x00010EC0
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x00012AD8 File Offset: 0x00010ED8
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

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x00012AE4 File Offset: 0x00010EE4
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x00012AFC File Offset: 0x00010EFC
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

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00012B08 File Offset: 0x00010F08
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x00012B20 File Offset: 0x00010F20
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

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00012B2C File Offset: 0x00010F2C
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x00012B44 File Offset: 0x00010F44
		internal virtual CheckBox chkReserved1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkReserved1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkReserved1_CheckedChanged);
				bool flag = this._chkReserved1 != null;
				if (flag)
				{
					this._chkReserved1.CheckedChanged -= value2;
				}
				this._chkReserved1 = value;
				flag = (this._chkReserved1 != null);
				if (flag)
				{
					this._chkReserved1.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00012BA4 File Offset: 0x00010FA4
		// (set) Token: 0x060001EB RID: 491 RVA: 0x00012BBC File Offset: 0x00010FBC
		internal virtual CheckBox chkCheckAll1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCheckAll1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkCheckAll1_CheckedChanged);
				bool flag = this._chkCheckAll1 != null;
				if (flag)
				{
					this._chkCheckAll1.CheckedChanged -= value2;
				}
				this._chkCheckAll1 = value;
				flag = (this._chkCheckAll1 != null);
				if (flag)
				{
					this._chkCheckAll1.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00012C1C File Offset: 0x0001101C
		// (set) Token: 0x060001ED RID: 493 RVA: 0x00012C34 File Offset: 0x00011034
		internal virtual CheckBox chkReserved2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkReserved2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkReserved2_CheckedChanged);
				bool flag = this._chkReserved2 != null;
				if (flag)
				{
					this._chkReserved2.CheckedChanged -= value2;
				}
				this._chkReserved2 = value;
				flag = (this._chkReserved2 != null);
				if (flag)
				{
					this._chkReserved2.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00012C94 File Offset: 0x00011094
		// (set) Token: 0x060001EF RID: 495 RVA: 0x00012CAC File Offset: 0x000110AC
		internal virtual CheckBox chkCheckAll2
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCheckAll2;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkCheckAll2_CheckedChanged);
				bool flag = this._chkCheckAll2 != null;
				if (flag)
				{
					this._chkCheckAll2.CheckedChanged -= value2;
				}
				this._chkCheckAll2 = value;
				flag = (this._chkCheckAll2 != null);
				if (flag)
				{
					this._chkCheckAll2.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00012D0C File Offset: 0x0001110C
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x00012D24 File Offset: 0x00011124
		internal virtual CheckBox chkCheckAll3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkCheckAll3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkCheckAll3_CheckedChanged);
				bool flag = this._chkCheckAll3 != null;
				if (flag)
				{
					this._chkCheckAll3.CheckedChanged -= value2;
				}
				this._chkCheckAll3 = value;
				flag = (this._chkCheckAll3 != null);
				if (flag)
				{
					this._chkCheckAll3.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00012D84 File Offset: 0x00011184
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x00012D9C File Offset: 0x0001119C
		internal virtual CheckBox chkReserved3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._chkReserved3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.chkReserved3_CheckedChanged);
				bool flag = this._chkReserved3 != null;
				if (flag)
				{
					this._chkReserved3.CheckedChanged -= value2;
				}
				this._chkReserved3 = value;
				flag = (this._chkReserved3 != null);
				if (flag)
				{
					this._chkReserved3.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x00012DFC File Offset: 0x000111FC
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x00012E14 File Offset: 0x00011214
		internal virtual GroupBox grbRoleForUserOption
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grbRoleForUserOption;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grbRoleForUserOption = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00012E20 File Offset: 0x00011220
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x00012E38 File Offset: 0x00011238
		internal virtual RadioButton optIncludingRolesOfUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optIncludingRolesOfUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.optIncludingRolesOfUser_CheckedChanged);
				bool flag = this._optIncludingRolesOfUser != null;
				if (flag)
				{
					this._optIncludingRolesOfUser.CheckedChanged -= value2;
				}
				this._optIncludingRolesOfUser = value;
				flag = (this._optIncludingRolesOfUser != null);
				if (flag)
				{
					this._optIncludingRolesOfUser.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00012E98 File Offset: 0x00011298
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x00012EB0 File Offset: 0x000112B0
		internal virtual RadioButton optOnlyUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optOnlyUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.optIncludingRolesOfUser_CheckedChanged);
				bool flag = this._optOnlyUser != null;
				if (flag)
				{
					this._optOnlyUser.CheckedChanged -= value2;
				}
				this._optOnlyUser = value;
				flag = (this._optOnlyUser != null);
				if (flag)
				{
					this._optOnlyUser.CheckedChanged += value2;
				}
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00012F10 File Offset: 0x00011310
		// (set) Token: 0x060001FB RID: 507 RVA: 0x00012F28 File Offset: 0x00011328
		internal virtual RadioButton optOnlySelectedRoles
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optOnlySelectedRoles;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._optOnlySelectedRoles = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00012F34 File Offset: 0x00011334
		// (set) Token: 0x060001FD RID: 509 RVA: 0x00012F4C File Offset: 0x0001134C
		internal virtual RadioButton optAllRoles
		{
			[DebuggerNonUserCode]
			get
			{
				return this._optAllRoles;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._optAllRoles = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00012F58 File Offset: 0x00011358
		// (set) Token: 0x060001FF RID: 511 RVA: 0x00012F70 File Offset: 0x00011370
		internal virtual DataGridBoolColumn DataGridBoolColumn3
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridBoolColumn3;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridBoolColumn3 = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00012F7C File Offset: 0x0001137C
		// (set) Token: 0x06000201 RID: 513 RVA: 0x00012F94 File Offset: 0x00011394
		internal virtual DataGridTableStyle SysFunctions_OUT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SysFunctions_OUT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SysFunctions_OUT = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00012FA0 File Offset: 0x000113A0
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00012FB8 File Offset: 0x000113B8
		internal virtual DataGridTableStyle SysParams_OUT
		{
			[DebuggerNonUserCode]
			get
			{
				return this._SysParams_OUT;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._SysParams_OUT = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00012FC4 File Offset: 0x000113C4
		// (set) Token: 0x06000205 RID: 517 RVA: 0x00012FDC File Offset: 0x000113DC
		internal virtual DataGrid grdRoleForUser_output
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdRoleForUser_output;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.grdRoleForUser_output_MouseUp);
				EventHandler value3 = new EventHandler(this.grdRoleForUser_output_CurrentCellChanged);
				bool flag = this._grdRoleForUser_output != null;
				if (flag)
				{
					this._grdRoleForUser_output.MouseUp -= value2;
					this._grdRoleForUser_output.CurrentCellChanged -= value3;
				}
				this._grdRoleForUser_output = value;
				flag = (this._grdRoleForUser_output != null);
				if (flag)
				{
					this._grdRoleForUser_output.MouseUp += value2;
					this._grdRoleForUser_output.CurrentCellChanged += value3;
				}
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00013064 File Offset: 0x00011464
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0001307C File Offset: 0x0001147C
		internal virtual DataGrid grdRoleForUser
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdRoleForUser;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._grdRoleForUser = value;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000208 RID: 520 RVA: 0x00013088 File Offset: 0x00011488
		// (set) Token: 0x06000209 RID: 521 RVA: 0x000130A0 File Offset: 0x000114A0
		internal virtual DataGridBoolColumn DataGridBoolColumn4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridBoolColumn4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridBoolColumn4 = value;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600020A RID: 522 RVA: 0x000130AC File Offset: 0x000114AC
		// (set) Token: 0x0600020B RID: 523 RVA: 0x000130C4 File Offset: 0x000114C4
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

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000130D0 File Offset: 0x000114D0
		// (set) Token: 0x0600020D RID: 525 RVA: 0x000130E8 File Offset: 0x000114E8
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

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000130F4 File Offset: 0x000114F4
		// (set) Token: 0x0600020F RID: 527 RVA: 0x0001310C File Offset: 0x0001150C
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

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00013118 File Offset: 0x00011518
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00013130 File Offset: 0x00011530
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

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000212 RID: 530 RVA: 0x0001313C File Offset: 0x0001153C
		// (set) Token: 0x06000213 RID: 531 RVA: 0x00013154 File Offset: 0x00011554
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

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000214 RID: 532 RVA: 0x00013160 File Offset: 0x00011560
		// (set) Token: 0x06000215 RID: 533 RVA: 0x00013178 File Offset: 0x00011578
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

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00013184 File Offset: 0x00011584
		// (set) Token: 0x06000217 RID: 535 RVA: 0x0001319C File Offset: 0x0001159C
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

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000131A8 File Offset: 0x000115A8
		// (set) Token: 0x06000219 RID: 537 RVA: 0x000131C0 File Offset: 0x000115C0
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

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000131CC File Offset: 0x000115CC
		// (set) Token: 0x0600021B RID: 539 RVA: 0x000131E4 File Offset: 0x000115E4
		internal virtual DataGridBoolColumn DataGridBoolColumn1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._DataGridBoolColumn1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._DataGridBoolColumn1 = value;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600021C RID: 540 RVA: 0x000131F0 File Offset: 0x000115F0
		// (set) Token: 0x0600021D RID: 541 RVA: 0x00013208 File Offset: 0x00011608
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

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00013214 File Offset: 0x00011614
		// (set) Token: 0x0600021F RID: 543 RVA: 0x0001322C File Offset: 0x0001162C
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

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00013238 File Offset: 0x00011638
		// (set) Token: 0x06000221 RID: 545 RVA: 0x00013250 File Offset: 0x00011650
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

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000222 RID: 546 RVA: 0x0001325C File Offset: 0x0001165C
		// (set) Token: 0x06000223 RID: 547 RVA: 0x00013274 File Offset: 0x00011674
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

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000224 RID: 548 RVA: 0x00013280 File Offset: 0x00011680
		// (set) Token: 0x06000225 RID: 549 RVA: 0x00013298 File Offset: 0x00011698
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000132A4 File Offset: 0x000116A4
		// (set) Token: 0x06000227 RID: 551 RVA: 0x000132BC File Offset: 0x000116BC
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

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000228 RID: 552 RVA: 0x000132C8 File Offset: 0x000116C8
		// (set) Token: 0x06000229 RID: 553 RVA: 0x000132E0 File Offset: 0x000116E0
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

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600022A RID: 554 RVA: 0x000132EC File Offset: 0x000116EC
		// (set) Token: 0x0600022B RID: 555 RVA: 0x00013304 File Offset: 0x00011704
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

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600022C RID: 556 RVA: 0x00013310 File Offset: 0x00011710
		// (set) Token: 0x0600022D RID: 557 RVA: 0x00013328 File Offset: 0x00011728
		internal virtual Button cmdXMLOutput
		{
			[DebuggerNonUserCode]
			get
			{
				return this._cmdXMLOutput;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.cmdXMLOutput_Click);
				bool flag = this._cmdXMLOutput != null;
				if (flag)
				{
					this._cmdXMLOutput.Click -= value2;
				}
				this._cmdXMLOutput = value;
				flag = (this._cmdXMLOutput != null);
				if (flag)
				{
					this._cmdXMLOutput.Click += value2;
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00013388 File Offset: 0x00011788
		// (set) Token: 0x0600022F RID: 559 RVA: 0x000133A0 File Offset: 0x000117A0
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

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000230 RID: 560 RVA: 0x000133AC File Offset: 0x000117AC
		// (set) Token: 0x06000231 RID: 561 RVA: 0x000133C4 File Offset: 0x000117C4
		internal virtual Label lblPercent
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblPercent;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblPercent = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000232 RID: 562 RVA: 0x000133D0 File Offset: 0x000117D0
		// (set) Token: 0x06000233 RID: 563 RVA: 0x000133E8 File Offset: 0x000117E8
		internal virtual ProgressBar pgrBar
		{
			[DebuggerNonUserCode]
			get
			{
				return this._pgrBar;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._pgrBar = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000234 RID: 564 RVA: 0x000133F4 File Offset: 0x000117F4
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0001340C File Offset: 0x0001180C
		internal virtual Label lblStatus
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblStatus;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblStatus = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00013418 File Offset: 0x00011818
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00013430 File Offset: 0x00011830
		internal virtual TreeView tvwDbRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._tvwDbRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				MouseEventHandler value2 = new MouseEventHandler(this.tvwDbRole_MouseDown);
				KeyEventHandler value3 = new KeyEventHandler(this.tvwDbRole_KeyDown);
				DragEventHandler value4 = new DragEventHandler(this.tvwDbRole_DragDrop);
				DragEventHandler value5 = new DragEventHandler(this.tvwRoleOutput_DragEnter);
				bool flag = this._tvwDbRole != null;
				if (flag)
				{
					this._tvwDbRole.MouseDown -= value2;
					this._tvwDbRole.KeyDown -= value3;
					this._tvwDbRole.DragDrop -= value4;
					this._tvwDbRole.DragEnter -= value5;
				}
				this._tvwDbRole = value;
				flag = (this._tvwDbRole != null);
				if (flag)
				{
					this._tvwDbRole.MouseDown += value2;
					this._tvwDbRole.KeyDown += value3;
					this._tvwDbRole.DragDrop += value4;
					this._tvwDbRole.DragEnter += value5;
				}
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000238 RID: 568 RVA: 0x0001350C File Offset: 0x0001190C
		// (set) Token: 0x06000239 RID: 569 RVA: 0x00013524 File Offset: 0x00011924
		internal virtual Label lblDBRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblDBRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblDBRole = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00013530 File Offset: 0x00011930
		// (set) Token: 0x0600023B RID: 571 RVA: 0x00013548 File Offset: 0x00011948
		internal virtual Label lblXMLRole
		{
			[DebuggerNonUserCode]
			get
			{
				return this._lblXMLRole;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._lblXMLRole = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00013554 File Offset: 0x00011954
		// (set) Token: 0x0600023D RID: 573 RVA: 0x0001356C File Offset: 0x0001196C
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

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600023E RID: 574 RVA: 0x00013578 File Offset: 0x00011978
		// (set) Token: 0x0600023F RID: 575 RVA: 0x00013590 File Offset: 0x00011990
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

		// Token: 0x06000241 RID: 577 RVA: 0x00015FC0 File Offset: 0x000143C0
		private void frm_ConfigurationOutput_Load(object sender, EventArgs e)
		{
			this.mv_bCancel = true;
			this.tvwRoleOutput.ImageList = globalModule.gv_oMainForm.tvwAdminSystem.ImageList;
			this.tvwDbRole.ImageList = globalModule.gv_oMainForm.tvwAdminSystem.ImageList;
			bool flag = this.mv_bOutIn;
			if (flag)
			{
				Control tvwRoleOutput = this.tvwRoleOutput;
				Size size = new Size(672, 384);
				tvwRoleOutput.Size = size;
				Control tvwRoleOutput2 = this.tvwRoleOutput;
				Point location = new Point(3, 3);
				tvwRoleOutput2.Location = location;
				this.tvwRoleOutput.Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
				this.lblDBRole.Visible = false;
				this.Label1.Visible = false;
				this.lblXMLRole.Visible = false;
				this.tvwRoleOutput.BringToFront();
				this.tvwRoleOutput.AllowDrop = false;
				this.mv_DSXML.Clear();
				this.mv_DSXML.Tables.Clear();
				this.mv_DSTbrBtn = globalModule.dsGetAllTbrBtnForOutputConfig(globalModule.gv_sBranchID);
				this.CopyData();
				Application.DoEvents();
				TreeView treeView = this.tvwRoleOutput;
				this.BuildTreeView(ref treeView);
				this.tvwRoleOutput = treeView;
				Application.DoEvents();
			}
			else
			{
				this.Label1.Visible = true;
				this.lblDBRole.Visible = true;
				this.lblXMLRole.Visible = true;
				this.tvwRoleOutput.BringToFront();
				this.tvwRoleOutput.AllowDrop = true;
				this.cmdXMLOutput.Visible = false;
				TreeView treeView = this.tvwDbRole;
				this.BuildTreeView(ref treeView);
				this.tvwDbRole = treeView;
				this.GetDataReadyForImport();
			}
			this.pgrBar.Visible = false;
			this.lblPercent.Visible = false;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00016188 File Offset: 0x00014588
		private void GetDataReadyForImport()
		{
			try
			{
				this.mv_DSForImport.ReadXml(globalModule.gv_sXMLFilePath);
				try
				{
					foreach (object obj in this.mv_DSForImport.Tables)
					{
						DataTable _oDT = (DataTable)obj;
						bool flag = _oDT.Columns.Contains("CHON");
						if (flag)
						{
							try
							{
								foreach (object obj2 in _oDT.Rows)
								{
									DataRow _dr = (DataRow)obj2;
									_dr["CHON"] = "F";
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
							_oDT.AcceptChanges();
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
				this.mv_DSForImport.AcceptChanges();
				TreeNode sv_oUserNode = new TreeNode("Users");
				TreeNode treeNode = sv_oUserNode;
				treeNode.Text = "Users";
				treeNode.Tag = "ROOTUSER";
				treeNode.SelectedImageIndex = 1;
				treeNode.ImageIndex = 1;
				treeNode.ForeColor = Color.DarkBlue;
				treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				this.CreateUserNode(this.tvwUserOutput, sv_oUserNode, globalModule.ImageIndex.NodeUser, globalModule.ImageIndex.NodeUser);
				sv_oUserNode.Expand();
				this.tvwUserOutput.Nodes.Add(sv_oUserNode);
				TreeNode sv_oRoleNode = new TreeNode("Roles");
				TreeNode treeNode2 = sv_oRoleNode;
				treeNode2.Text = "Roles";
				treeNode2.Tag = "ROOTROLE#-2";
				treeNode2.SelectedImageIndex = 5;
				treeNode2.ImageIndex = 5;
				treeNode2.ForeColor = Color.DarkBlue;
				treeNode2.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
				this.tvwRoleOutput.Nodes.Add(sv_oRoleNode);
				TreeView tvwRoleOutput = this.tvwRoleOutput;
				this.CreateRoleNode(ref tvwRoleOutput, sv_oRoleNode, globalModule.ImageIndex.LeafRole, globalModule.ImageIndex.LeafRole);
				this.tvwRoleOutput = tvwRoleOutput;
				this.tvwRoleOutput.SelectedNode = this.tvwRoleOutput.Nodes[0];
				this.tvwRoleOutput.Nodes[0].Expand();
				DataGrid grdListFunction_Output = this.grdListFunction_Output;
				grdListFunction_Output.TableStyles[0].MappingName = this.mv_DSForImport.Tables["Sys_Functions"].TableName;
				grdListFunction_Output.DataSource = this.mv_DSForImport.Tables["Sys_Functions"].DefaultView;
				this.mv_DSForImport.Tables["Sys_Functions"].DefaultView.AllowNew = false;
				this.mv_DSForImport.Tables["Sys_Functions"].DefaultView.AllowDelete = false;
				this.mv_DSForImport.Tables["Sys_Functions"].DefaultView.AllowEdit = true;
				DataGrid grdListParam_output = this.grdListParam_output;
				grdListParam_output.TableStyles[0].MappingName = this.mv_DSForImport.Tables["Sys_Params"].TableName;
				grdListParam_output.DataSource = this.mv_DSForImport.Tables["Sys_Params"].DefaultView;
				this.mv_DSForImport.Tables["Sys_Params"].DefaultView.AllowNew = false;
				this.mv_DSForImport.Tables["Sys_Params"].DefaultView.AllowDelete = false;
				this.mv_DSForImport.Tables["Sys_Params"].DefaultView.AllowEdit = true;
				DataGrid grdRoleForUser_output = this.grdRoleForUser_output;
				grdRoleForUser_output.TableStyles[0].MappingName = this.mv_DSForImport.Tables["Sys_RFU"].TableName;
				grdRoleForUser_output.DataSource = this.mv_DSForImport.Tables["Sys_RFU"].DefaultView;
				this.mv_DSForImport.Tables["Sys_RFU"].DefaultView.AllowNew = false;
				this.mv_DSForImport.Tables["Sys_RFU"].DefaultView.AllowDelete = false;
				this.mv_DSForImport.Tables["Sys_RFU"].DefaultView.AllowEdit = true;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00016678 File Offset: 0x00014A78
		private void CreateRoleNode(ref TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = this.mv_DSForImport.Tables["Sys_ROLES"].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = this.mv_DSForImport.Tables["Sys_ROLES"].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							bool flag2 = Conversions.ToInteger(this.mv_DSForImport.Tables["Sys_ROLES"].Rows[i]["iParentRole"]) == -2;
							if (flag2)
							{
								this.AddNewTreeNode(ref pv_otvw, pv_oNode, Conversions.ToInteger(this.mv_DSForImport.Tables["Sys_ROLES"].Rows[i]["iRole"]), Conversions.ToString(this.mv_DSForImport.Tables["Sys_ROLES"].Rows[i]["sRoleName"]), Conversions.ToInteger(Interaction.IIf(this.mv_DSForImport.Tables["Sys_ROLES"].Rows[i]["FK_iFunctionID"].Equals(DBNull.Value) | this.mv_DSForImport.Tables["Sys_ROLES"].Rows[i]["FK_iFunctionID"].Equals(null), -1, RuntimeHelpers.GetObjectValue(this.mv_DSForImport.Tables["Sys_ROLES"].Rows[i]["FK_iFunctionID"]))), globalModule.ImageIndex.NodeRole, globalModule.ImageIndex.NodeRole, -2);
								this.CreateChildNode(pv_otvw, pv_otvw.SelectedNode, Conversions.ToInteger(pv_otvw.SelectedNode.Tag.ToString().Substring(pv_otvw.SelectedNode.Tag.ToString().IndexOf("#") + 1)));
							}
							i++;
						}
					}
				}
				catch (Exception ex)
				{
					Interaction.MsgBox(ex.Message, MsgBoxStyle.OkOnly, null);
				}
			}
		}

		// Token: 0x06000244 RID: 580 RVA: 0x000168C0 File Offset: 0x00014CC0
		private void AddNewTreeNode(ref TreeView pv_oTvw, TreeNode pv_oParentNode, int pv_iRole, string pv_sRoleName, int pv_iFunctionID, globalModule.ImageIndex pv_oIndex, globalModule.ImageIndex pv_oSelectedIndex, int pv_iParentRole = -1)
		{
			TreeNode sv_oNode = new TreeNode();
			try
			{
				TreeNode treeNode = sv_oNode;
				treeNode.Text = pv_sRoleName;
				treeNode.Tag = "LEAFROLES|" + Conversions.ToString(pv_iFunctionID) + "#" + Conversions.ToString(pv_iRole);
				treeNode.SelectedImageIndex = (int)pv_oSelectedIndex;
				treeNode.ImageIndex = (int)pv_oIndex;
				treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
				pv_oParentNode.Nodes.Add(sv_oNode);
				pv_oTvw.SelectedNode = sv_oNode;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00016968 File Offset: 0x00014D68
		private void CreateChildNode(TreeView pv_oTvw, TreeNode pv_oNode, int pv_iRole)
		{
			checked
			{
				try
				{
					DataRow[] arrDR = this.mv_DSForImport.Tables["Sys_ROLES"].Select("iParentRole=" + Conversions.ToString(pv_iRole), "iOrder");
					bool flag = Information.UBound(arrDR, 1) >= 0;
					if (flag)
					{
						int num = 0;
						int num2 = arrDR.Length - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode(Conversions.ToString(arrDR[i]["sRoleName"]));
							sv_oNode.Tag = RuntimeHelpers.GetObjectValue(arrDR[i]["iRole"]);
							sv_oNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							this.AddNewTreeNode(ref pv_oTvw, pv_oNode, Conversions.ToInteger(sv_oNode.Tag), sv_oNode.Text, Conversions.ToInteger(Interaction.IIf(arrDR[i]["FK_iFunctionID"].Equals(null) | arrDR[i]["FK_iFunctionID"].Equals(DBNull.Value), -1, RuntimeHelpers.GetObjectValue(arrDR[i]["FK_iFunctionID"]))), globalModule.ImageIndex.LeafRole, globalModule.ImageIndex.LeafRole, -1);
							this.CreateChildNode(pv_oTvw, pv_oTvw.SelectedNode, Conversions.ToInteger(sv_oNode.Tag));
							i++;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00016ADC File Offset: 0x00014EDC
		private void CreateUserNode(TreeView pv_otvw, TreeNode pv_oNode, globalModule.ImageIndex pv_oImgIndex, globalModule.ImageIndex pv_oSelectedImageIndex)
		{
			checked
			{
				try
				{
					bool flag = this.mv_DSForImport.Tables["Sys_USERS"].Rows.Count > 0;
					if (flag)
					{
						int num = 0;
						int num2 = this.mv_DSForImport.Tables["Sys_USERS"].Rows.Count - 1;
						int i = num;
						for (;;)
						{
							int num3 = i;
							int num4 = num2;
							if (num3 > num4)
							{
								break;
							}
							TreeNode sv_oNode = new TreeNode();
							TreeNode treeNode = sv_oNode;
							treeNode.Text = this.mv_DSForImport.Tables["Sys_USERS"].Rows[i]["PK_sUID"].ToString();
							treeNode.Tag = "LEAFUSER#";
							treeNode.ForeColor = Color.Navy;
							treeNode.SelectedImageIndex = (int)pv_oSelectedImageIndex;
							treeNode.ImageIndex = (int)pv_oImgIndex;
							treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Regular, GraphicsUnit.Point);
							pv_oNode.Nodes.Add(sv_oNode);
							i++;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000247 RID: 583 RVA: 0x00016C0C File Offset: 0x0001500C
		private void BuildTreeView(ref TreeView pv_oTvw)
		{
			try
			{
				bool flag = this.mv_oUserNode != null;
				if (flag)
				{
					NewLateBinding.LateCall(this.tvwUserOutput.Nodes, null, "Add", new object[]
					{
						RuntimeHelpers.GetObjectValue(this.mv_oUserNode.Clone())
					}, null, null, null, true);
					this.tvwUserOutput.SelectedNode = this.tvwUserOutput.Nodes[0];
					this.tvwUserOutput.Nodes[0].Expand();
				}
				flag = (this.mv_oRoleNode != null);
				if (flag)
				{
					NewLateBinding.LateCall(pv_oTvw.Nodes, null, "Add", new object[]
					{
						RuntimeHelpers.GetObjectValue(this.mv_oRoleNode.Clone())
					}, null, null, null, true);
					pv_oTvw.Nodes[0].Expand();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00016D14 File Offset: 0x00015114
		private void RecursiveNode(TreeNode oNode)
		{
			try
			{
				foreach (object obj in oNode.Nodes)
				{
					TreeNode _node = (TreeNode)obj;
					_node.Checked = oNode.Checked;
					this.RecursiveNode(_node);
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

		// Token: 0x06000249 RID: 585 RVA: 0x00016D90 File Offset: 0x00015190
		private void tvwUserOutput_MouseDown(object sender, MouseEventArgs e)
		{
			bool flag = this.tvwUserOutput.SelectedNode != this.tvwUserOutput.GetNodeAt(e.X, e.Y);
			if (flag)
			{
				this.tvwUserOutput.SelectedNode = this.tvwUserOutput.GetNodeAt(e.X, e.Y);
			}
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00016DF0 File Offset: 0x000151F0
		private void tvwRoleOutput_MouseDown(object sender, MouseEventArgs e)
		{
			bool flag = this.tvwRoleOutput.SelectedNode != this.tvwRoleOutput.GetNodeAt(e.X, e.Y);
			if (flag)
			{
				this.tvwRoleOutput.SelectedNode = this.tvwRoleOutput.GetNodeAt(e.X, e.Y);
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00016E50 File Offset: 0x00015250
		private void tvwDbRole_MouseDown(object sender, MouseEventArgs e)
		{
			bool flag = this.tvwDbRole.SelectedNode != this.tvwDbRole.GetNodeAt(e.X, e.Y);
			if (flag)
			{
				this.tvwDbRole.SelectedNode = this.tvwDbRole.GetNodeAt(e.X, e.Y);
			}
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00016EB0 File Offset: 0x000152B0
		private void tvwUserOutput_AfterCheck(object sender, TreeViewEventArgs e)
		{
			this.RecursiveNode(e.Node);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00016EC4 File Offset: 0x000152C4
		private void tvwRoleOutput_AfterCheck(object sender, TreeViewEventArgs e)
		{
			try
			{
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00016EF8 File Offset: 0x000152F8
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00016F04 File Offset: 0x00015304
		private void TabControl1_KeyDown(object sender, KeyEventArgs e)
		{
			checked
			{
				try
				{
					bool flag = e.KeyCode == Keys.Return;
					if (flag)
					{
						bool flag2 = this.TabControl1.SelectedIndex == this.TabControl1.TabCount - 1;
						if (flag2)
						{
							this.TabControl1.SelectedIndex = 0;
						}
						else
						{
							TabControl tabControl = this.TabControl1;
							tabControl.SelectedIndex++;
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000250 RID: 592 RVA: 0x00016F8C File Offset: 0x0001538C
		private void grdListFunction_Output_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdListFunction_Output.Select(this.grdListFunction_Output.CurrentRowIndex);
				DataGrid grdListFunction_Output = this.grdListFunction_Output;
				DataGridCell currentCell = new DataGridCell(this.grdListFunction_Output.CurrentRowIndex, 0);
				grdListFunction_Output.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00016FF8 File Offset: 0x000153F8
		private void grdListFunction_Output_Mouseup(object sender, MouseEventArgs e)
		{
			try
			{
				bool flag = e.Button == MouseButtons.Left;
				if (flag)
				{
					bool flag2 = this.grdListFunction_Output.VisibleRowCount > 0;
					if (flag2)
					{
						DataGrid.HitTestInfo hti = this.grdListFunction_Output.HitTest(e.X, e.Y);
						flag2 = (hti.Row >= 0);
						if (flag2)
						{
							this.grdListFunction_Output.CurrentRowIndex = hti.Row;
							this.grdListFunction_Output[hti.Row, 1] = Operators.NotObject(this.grdListFunction_Output[hti.Row, 1]);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000252 RID: 594 RVA: 0x000170B4 File Offset: 0x000154B4
		private void grdListParam_output_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdListParam_output.Select(this.grdListParam_output.CurrentRowIndex);
				DataGrid grdListParam_output = this.grdListParam_output;
				DataGridCell currentCell = new DataGridCell(this.grdListParam_output.CurrentRowIndex, 0);
				grdListParam_output.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00017120 File Offset: 0x00015520
		private void grdListParam_output_Mouseup(object sender, MouseEventArgs e)
		{
			try
			{
				bool flag = this.grdListParam_output.VisibleRowCount > 0;
				if (flag)
				{
					DataGrid.HitTestInfo hti = this.grdListParam_output.HitTest(e.X, e.Y);
					flag = (hti.Row >= 0);
					if (flag)
					{
						this.grdListParam_output[hti.Row, 1] = Operators.NotObject(this.grdListParam_output[hti.Row, 1]);
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000254 RID: 596 RVA: 0x000171B8 File Offset: 0x000155B8
		private void ClickUser(string pv_sUserName = "")
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					bool flag2 = Operators.CompareString(pv_sUserName.Trim(), string.Empty, false) == 0;
					if (flag2)
					{
						this.mv_DSRoleForUsers.Tables[0].DefaultView.RowFilter = "1=1";
					}
					else
					{
						this.mv_DSRoleForUsers.Tables[0].DefaultView.RowFilter = "sUID='" + pv_sUserName + "'";
					}
				}
				else
				{
					bool flag2 = Operators.CompareString(pv_sUserName.Trim(), string.Empty, false) == 0;
					if (flag2)
					{
						this.mv_DSForImport.Tables["Sys_RFU"].DefaultView.RowFilter = "1=1";
					}
					else
					{
						this.mv_DSForImport.Tables["Sys_RFU"].DefaultView.RowFilter = "sUID='" + pv_sUserName + "'";
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000255 RID: 597 RVA: 0x000172D4 File Offset: 0x000156D4
		private void tvwUserOutput_Click(object sender, EventArgs e)
		{
			try
			{
				bool flag = Operators.ConditionalCompareObjectEqual(this.tvwUserOutput.SelectedNode.Tag, "ROOTUSER", false);
				string sv_sUID;
				if (flag)
				{
					sv_sUID = string.Empty;
					this.chkCheckAll3.Visible = false;
					this.chkReserved3.Visible = false;
				}
				else
				{
					this.chkCheckAll3.Visible = true;
					this.chkReserved3.Visible = true;
					sv_sUID = this.tvwUserOutput.SelectedNode.Text;
				}
				this.ClickUser(sv_sUID);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0001737C File Offset: 0x0001577C
		private void grdRoleForUser_output_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdRoleForUser_output.Select(this.grdRoleForUser_output.CurrentRowIndex);
				DataGrid grdRoleForUser_output = this.grdRoleForUser_output;
				DataGridCell currentCell = new DataGridCell(this.grdRoleForUser_output.CurrentRowIndex, 0);
				grdRoleForUser_output.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000173E8 File Offset: 0x000157E8
		private void grdRoleForUser_output_MouseUp(object sender, MouseEventArgs e)
		{
			try
			{
				bool flag = e.Button == MouseButtons.Left;
				if (flag)
				{
					bool flag2 = this.grdRoleForUser_output.VisibleRowCount > 0;
					if (flag2)
					{
						DataGrid.HitTestInfo hti = this.grdRoleForUser_output.HitTest(e.X, e.Y);
						flag2 = (hti.Row >= 0);
						if (flag2)
						{
							this.grdRoleForUser_output.CurrentRowIndex = hti.Row;
							this.grdRoleForUser_output[hti.Row, 1] = Operators.NotObject(this.grdRoleForUser_output[hti.Row, 1]);
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000174A4 File Offset: 0x000158A4
		private void chkCheckAll1_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.mv_DSFunctions.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							dr["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkCheckAll1.Checked, "T", "F"));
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
					this.mv_DSFunctions.Tables[0].AcceptChanges();
				}
				else
				{
					try
					{
						foreach (object obj2 in this.mv_DSForImport.Tables["Sys_Functions"].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							dr2["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkCheckAll1.Checked, "T", "F"));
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
					this.mv_DSForImport.Tables["Sys_Functions"].AcceptChanges();
				}
				this.grdListFunction_Output.Refresh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0001767C File Offset: 0x00015A7C
		private void chkReserved1_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.mv_DSFunctions.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							dr["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false), "F", "T"));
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
					this.mv_DSFunctions.Tables[0].AcceptChanges();
				}
				else
				{
					try
					{
						foreach (object obj2 in this.mv_DSForImport.Tables["Sys_Functions"].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							dr2["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr2["CHON"], "T", false), "F", "T"));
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
					this.mv_DSForImport.Tables["Sys_Functions"].AcceptChanges();
				}
				this.grdListFunction_Output.Refresh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0001786C File Offset: 0x00015C6C
		private void chkCheckAll2_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.mv_DSParams.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							dr["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkCheckAll2.Checked, "T", "F"));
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
					this.mv_DSParams.Tables[0].AcceptChanges();
				}
				else
				{
					try
					{
						foreach (object obj2 in this.mv_DSForImport.Tables["Sys_Params"].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							dr2["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkCheckAll2.Checked, "T", "F"));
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
					this.mv_DSForImport.Tables["Sys_Params"].AcceptChanges();
				}
				this.grdListParam_output.Refresh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600025B RID: 603 RVA: 0x00017A44 File Offset: 0x00015E44
		private void chkReserved2_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.mv_DSParams.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							dr["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false), "F", "T"));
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
					this.mv_DSParams.Tables[0].AcceptChanges();
				}
				else
				{
					try
					{
						foreach (object obj2 in this.mv_DSForImport.Tables["Sys_Params"].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							dr2["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr2["CHON"], "T", false), "F", "T"));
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
					this.mv_DSForImport.Tables["Sys_Params"].AcceptChanges();
				}
				this.grdListParam_output.Refresh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x00017C34 File Offset: 0x00016034
		private void chkCheckAll3_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.mv_DSRoleForUsers.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							bool flag2 = Operators.ConditionalCompareObjectEqual(dr["sUID"], this.tvwUserOutput.SelectedNode.Text, false);
							if (flag2)
							{
								dr["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkCheckAll3.Checked, "T", "F"));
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
					this.mv_DSForImport.Tables["Sys_RFU"].AcceptChanges();
				}
				else
				{
					try
					{
						foreach (object obj2 in this.mv_DSForImport.Tables["Sys_RFU"].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							bool flag2 = Operators.ConditionalCompareObjectEqual(dr2["sUID"], this.tvwUserOutput.SelectedNode.Text, false);
							if (flag2)
							{
								dr2["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(this.chkCheckAll3.Checked, "T", "F"));
							}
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
					this.mv_DSForImport.Tables["Sys_RFU"].AcceptChanges();
				}
				this.grdRoleForUser_output.Refresh();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x00017E60 File Offset: 0x00016260
		private void chkReserved3_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.mv_DSRoleForUsers.Tables[0].Rows)
						{
							DataRow dr = (DataRow)obj;
							bool flag2 = Operators.ConditionalCompareObjectEqual(dr["sUID"], this.tvwUserOutput.SelectedNode.Text, false);
							if (flag2)
							{
								dr["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false), "F", "T"));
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
				else
				{
					try
					{
						foreach (object obj2 in this.mv_DSForImport.Tables["Sys_RFU"].Rows)
						{
							DataRow dr2 = (DataRow)obj2;
							bool flag2 = Operators.ConditionalCompareObjectEqual(dr2["sUID"], this.tvwUserOutput.SelectedNode.Text, false);
							if (flag2)
							{
								dr2["CHON"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.ConditionalCompareObjectEqual(dr2["CHON"], "T", false), "F", "T"));
							}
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
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x00018060 File Offset: 0x00016460
		private void optIncludingRolesOfUser_CheckedChanged(object sender, EventArgs e)
		{
			try
			{
				bool flag = Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null), this.optIncludingRolesOfUser.Name, false);
				if (flag)
				{
					this.grbRoleForUserOption.Enabled = true;
				}
				else
				{
					this.grbRoleForUserOption.Enabled = false;
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x000180DC File Offset: 0x000164DC
		private void CopyData()
		{
			try
			{
				this.mv_DSRoleForUsers.Tables.Add(globalModule.gv_dsRolesForUsers.Tables[0].Clone());
				bool flag;
				try
				{
					foreach (object obj in globalModule.gv_dsRolesForUsers.Tables[0].Rows)
					{
						DataRow dr = (DataRow)obj;
						DataRow _DR = this.mv_DSRoleForUsers.Tables[0].NewRow();
						try
						{
							foreach (object obj2 in globalModule.gv_dsRolesForUsers.Tables[0].Columns)
							{
								DataColumn dc = (DataColumn)obj2;
								_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(dr[dc.ColumnName]);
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
						this.mv_DSRoleForUsers.Tables[0].Rows.Add(_DR);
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
				this.mv_DSRoleForUsers.Tables[0].AcceptChanges();
				this.mv_DSRoleExport.Tables.Add(globalModule.gv_dsRole.Tables[0].Clone());
				try
				{
					foreach (object obj3 in globalModule.gv_dsRole.Tables[0].Rows)
					{
						DataRow dr2 = (DataRow)obj3;
						DataRow _DR2 = this.mv_DSRoleExport.Tables[0].NewRow();
						try
						{
							foreach (object obj4 in globalModule.gv_dsRole.Tables[0].Columns)
							{
								DataColumn dc2 = (DataColumn)obj4;
								_DR2[dc2.ColumnName] = RuntimeHelpers.GetObjectValue(dr2[dc2.ColumnName]);
							}
						}
						finally
						{
							IEnumerator enumerator4;
							flag = (enumerator4 is IDisposable);
							if (flag)
							{
								(enumerator4 as IDisposable).Dispose();
							}
						}
						this.mv_DSRoleExport.Tables[0].Rows.Add(_DR2);
					}
				}
				finally
				{
					IEnumerator enumerator3;
					flag = (enumerator3 is IDisposable);
					if (flag)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				this.mv_DSRoleExport.Tables[0].AcceptChanges();
				this.mv_DSFunctions.Tables.Add(globalModule.gv_dsFunction.Tables[0].Clone());
				try
				{
					foreach (object obj5 in globalModule.gv_dsFunction.Tables[0].Rows)
					{
						DataRow dr3 = (DataRow)obj5;
						DataRow _DR3 = this.mv_DSFunctions.Tables[0].NewRow();
						try
						{
							foreach (object obj6 in globalModule.gv_dsFunction.Tables[0].Columns)
							{
								DataColumn dc3 = (DataColumn)obj6;
								_DR3[dc3.ColumnName] = RuntimeHelpers.GetObjectValue(dr3[dc3.ColumnName]);
							}
						}
						finally
						{
							IEnumerator enumerator6;
							flag = (enumerator6 is IDisposable);
							if (flag)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
						this.mv_DSFunctions.Tables[0].Rows.Add(_DR3);
					}
				}
				finally
				{
					IEnumerator enumerator5;
					flag = (enumerator5 is IDisposable);
					if (flag)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
				this.mv_DSFunctions.Tables[0].AcceptChanges();
				this.mv_DSParams.Tables.Add(globalModule.gv_dsParam.Tables[0].Clone());
				try
				{
					foreach (object obj7 in globalModule.gv_dsParam.Tables[0].Rows)
					{
						DataRow dr4 = (DataRow)obj7;
						DataRow _DR4 = this.mv_DSParams.Tables[0].NewRow();
						try
						{
							foreach (object obj8 in globalModule.gv_dsParam.Tables[0].Columns)
							{
								DataColumn dc4 = (DataColumn)obj8;
								_DR4[dc4.ColumnName] = RuntimeHelpers.GetObjectValue(dr4[dc4.ColumnName]);
							}
						}
						finally
						{
							IEnumerator enumerator8;
							flag = (enumerator8 is IDisposable);
							if (flag)
							{
								(enumerator8 as IDisposable).Dispose();
							}
						}
						this.mv_DSParams.Tables[0].Rows.Add(_DR4);
					}
				}
				finally
				{
					IEnumerator enumerator7;
					flag = (enumerator7 is IDisposable);
					if (flag)
					{
						(enumerator7 as IDisposable).Dispose();
					}
				}
				this.mv_DSParams.Tables[0].AcceptChanges();
				DataGrid grdListFunction_Output = this.grdListFunction_Output;
				grdListFunction_Output.TableStyles[0].MappingName = this.mv_DSFunctions.Tables[0].TableName;
				grdListFunction_Output.DataSource = this.mv_DSFunctions.Tables[0].DefaultView;
				this.mv_DSFunctions.Tables[0].DefaultView.AllowNew = false;
				this.mv_DSFunctions.Tables[0].DefaultView.AllowDelete = false;
				this.mv_DSFunctions.Tables[0].DefaultView.AllowEdit = true;
				DataGrid grdListParam_output = this.grdListParam_output;
				grdListParam_output.TableStyles[0].MappingName = this.mv_DSParams.Tables[0].TableName;
				grdListParam_output.DataSource = this.mv_DSParams.Tables[0].DefaultView;
				this.mv_DSParams.Tables[0].DefaultView.AllowNew = false;
				this.mv_DSParams.Tables[0].DefaultView.AllowDelete = false;
				this.mv_DSParams.Tables[0].DefaultView.AllowEdit = true;
				DataGrid grdRoleForUser_output = this.grdRoleForUser_output;
				grdRoleForUser_output.TableStyles[0].MappingName = this.mv_DSRoleForUsers.Tables[0].TableName;
				grdRoleForUser_output.DataSource = this.mv_DSRoleForUsers.Tables[0].DefaultView;
				this.mv_DSRoleForUsers.Tables[0].DefaultView.AllowNew = false;
				this.mv_DSRoleForUsers.Tables[0].DefaultView.AllowDelete = false;
				this.mv_DSRoleForUsers.Tables[0].DefaultView.AllowEdit = true;
				flag = (this.mv_DSTbrBtn == null);
				if (!flag)
				{
					this.mv_DSXML.Tables.Add(this.mv_DSTbrBtn.Tables[0].Copy());
				}
				this.mv_DSXML.Tables.Add(this.mv_DSFunctions.Tables[0].Copy());
				this.mv_DSXML.Tables.Add(this.mv_DSParams.Tables[0].Copy());
				this.mv_DSXML.Tables.Add(this.mv_DSRoleForUsers.Tables[0].Copy());
				this.mv_DSXML.Tables.Add(globalModule.gv_dsUser.Tables[0].Copy());
				this.mv_DSXML.Tables.Add(this.mv_DSRoleExport.Tables[0].Copy());
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000260 RID: 608 RVA: 0x00018A34 File Offset: 0x00016E34
		private void grdListFunction_Output_Navigate(object sender, NavigateEventArgs ne)
		{
		}

		// Token: 0x06000261 RID: 609 RVA: 0x00018A38 File Offset: 0x00016E38
		private void cmdXMLOutput_Click(object sender, EventArgs e)
		{
			SaveFileDialog SaveDiag = new SaveFileDialog();
			SaveDiag.Title = "Chọn thư mục lưu file cấu hình";
			SaveDiag.FileName = "BKSystem.XML";
			SaveDiag.Filter = "XML files|*.xml";
			bool flag = SaveDiag.ShowDialog() == DialogResult.OK;
			if (flag)
			{
				this.mv_sFileName = SaveDiag.FileName;
				new Thread(new ThreadStart(this.SaveAllConfig))
				{
					ApartmentState = ApartmentState.STA,
					IsBackground = true
				}.Start();
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x00018AB8 File Offset: 0x00016EB8
		private void SaveAllConfig()
		{
			this.mv_DSXML.WriteXml(this.mv_sFileName, XmlWriteMode.WriteSchema);
			MessageBox.Show("Đã lưu file cấu hình thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06000263 RID: 611 RVA: 0x00018AE4 File Offset: 0x00016EE4
		private void cmdSave_Click(object sender, EventArgs e)
		{
			bool flag = this.mv_bOutIn;
			if (flag)
			{
				SaveFileDialog SaveDiag = new SaveFileDialog();
				SaveDiag.Title = "Chọn thư mục lưu file cấu hình";
				SaveDiag.FileName = "BKSystem.XML";
				SaveDiag.Filter = "XML files|*.xml";
				flag = (SaveDiag.ShowDialog() == DialogResult.OK);
				if (flag)
				{
					this.mv_sFileName = SaveDiag.FileName;
					Thread t = new Thread(new ThreadStart(this.SaveXMLSelected));
					t.Start();
				}
			}
			else
			{
				this.pgrBar.Visible = true;
				this.lblPercent.Visible = true;
				this.mv_DTNeededRoles.Clear();
				this.InsertParam();
				this.InsertFunction();
				this.InsertUser();
				this.GetRolesData();
				this.mv_intAllRoleImport = 0;
				this.GetAllRoleImport(this.tvwDbRole.Nodes[0]);
				this.lblStatus.Text = "Đang cập nhật Role...";
				this.pgrBar.Visible = true;
				this.pgrBar.Maximum = checked(this.mv_intAllRoleImport + 1);
				this.pgrBar.Step = 1;
				this.pgrBar.Value = 0;
				this.pgrBar.Minimum = 0;
				this.InsertRoles(this.tvwDbRole.Nodes[0]);
				this.pgrBar.Visible = false;
				this.InsertTbrBtnr();
				this.InsertRolesOfUsers(!this.optAllRoles.Checked);
				this.lblPercent.Visible = false;
				this.mv_bCancel = false;
				globalModule.gv_bRoleHasChanged = true;
				flag = (MessageBox.Show("Qúa trình cập nhật cấu hình thành công. Nhấn OK để quay trở về mà hình quản trị. Nhấn Cancel để quay lại màn hình cập nhật", "Thông báo", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk) == DialogResult.OK);
				if (flag)
				{
					this.Close();
				}
			}
		}

		// Token: 0x06000264 RID: 612 RVA: 0x00018C98 File Offset: 0x00017098
		private void SaveXMLSelected()
		{
			this.mv_DS.Tables.Clear();
			this.mv_DS.Clear();
			bool flag = this.DTFunctions != null;
			if (flag)
			{
				this.DTFunctions.Clear();
			}
			else
			{
				this.DTFunctions = this.mv_DSFunctions.Tables[0].Clone();
			}
			flag = (this.DTUsers != null);
			if (flag)
			{
				this.DTUsers.Clear();
			}
			else
			{
				this.DTUsers = globalModule.gv_dsUser.Tables[0].Clone();
			}
			flag = (this.DTRoleForUsers != null);
			if (flag)
			{
				this.DTRoleForUsers.Clear();
			}
			else
			{
				this.DTRoleForUsers = this.mv_DSRoleForUsers.Tables[0].Clone();
			}
			flag = (this.DTRoles != null);
			if (flag)
			{
				this.DTRoles.Clear();
			}
			else
			{
				this.DTRoles = globalModule.gv_dsRole.Tables[0].Clone();
			}
			flag = (this.DTParams != null);
			if (flag)
			{
				this.DTParams.Clear();
			}
			else
			{
				this.DTParams = this.mv_DSParams.Tables[0].Clone();
			}
			this.lblStatus.Visible = true;
			this.lblStatus.Text = "Lấy thông tin người dùng và quyền người dùng....";
			this.lblStatus.Refresh();
			this.GetUserInfor();
			this.lblStatus.Text = "Lấy thông tin chức năng....";
			this.lblStatus.Refresh();
			this.GetSelectedData(ref this.DTFunctions, this.mv_DSFunctions.Tables[0]);
			this.lblStatus.Text = "Lấy thông tin tham số....";
			this.lblStatus.Refresh();
			this.GetSelectedData(ref this.DTParams, this.mv_DSParams.Tables[0]);
			this.lblStatus.Text = "Lấy thông tin Roles....";
			this.lblStatus.Refresh();
			this.GetRolesData();
			this.lblStatus.Text = "Đã lấy xong toàn bộ dữ liệu";
			this.lblStatus.Refresh();
			flag = (this.mv_DSTbrBtn == null);
			if (!flag)
			{
				this.mv_DS.Tables.Add(this.mv_DSTbrBtn.Tables[0].Copy());
			}
			this.mv_DS.Tables.Add(this.DTFunctions.Copy());
			this.mv_DS.Tables.Add(this.DTParams.Copy());
			this.mv_DS.Tables.Add(this.DTRoleForUsers.Copy());
			this.mv_DS.Tables.Add(this.DTUsers.Copy());
			this.mv_DS.Tables.Add(this.DTRoles.Copy());
			this.mv_DS.WriteXml(this.mv_sFileName, XmlWriteMode.WriteSchema);
			MessageBox.Show("Đã lưu file cấu hình thành công", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			this.lblStatus.Visible = false;
			this.mv_bCancel = false;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00018FD4 File Offset: 0x000173D4
		private void InsertRoles(TreeNode pv_oNode)
		{
			checked
			{
				try
				{
					try
					{
						foreach (object obj in pv_oNode.Nodes)
						{
							TreeNode node = (TreeNode)obj;
							bool flag = node.ForeColor.Equals(Color.DarkGreen);
							if (flag)
							{
								clsRole _clsRole = new clsRole();
								ProgressBar pgrBar = this.pgrBar;
								pgrBar.Value++;
								this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
								this.lblPercent.Refresh();
								int intRoleID = Conversions.ToInteger(node.Tag.ToString().Substring(node.Tag.ToString().IndexOf("#") + 1));
								flag = Operators.ConditionalCompareObjectEqual(node.Parent.Tag, "ROOTROLE#-2", false);
								int intParentRoleID;
								if (flag)
								{
									intParentRoleID = -2;
								}
								else
								{
									intParentRoleID = Conversions.ToInteger(node.Parent.Tag.ToString().Substring(node.Parent.Tag.ToString().IndexOf("#") + 1));
								}
								DataRow[] dr = this.mv_DSForImport.Tables["Sys_ROLES"].Select("iRole=" + Conversions.ToString(intRoleID));
								flag = (dr.GetLength(0) > 0);
								if (flag)
								{
									bool flag2 = _clsRole.InsertRoleFromXML(intParentRoleID, globalModule.gv_sBranchID, Conversions.ToString(dr[0]["sRoleName"]), globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dr[0]["sEngRoleName"])), Conversions.ToInteger(dr[0]["iOrder"]), globalModule.Int_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dr[0]["FK_iFunctionID"]), -1), Conversions.ToInteger(dr[0]["intShortCutKey"]), globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dr[0]["sIconPath"])), globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dr[0]["sImgPath"])), globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(dr[0]["sDesc"])));
									if (flag2)
									{
										node.Tag = node.Tag.ToString().Substring(0, node.Tag.ToString().IndexOf("#") + 1) + Conversions.ToString(_clsRole.iGetNewestRole());
									}
								}
								this.InsertRoles(node);
							}
							else
							{
								this.InsertRoles(node);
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
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000192F8 File Offset: 0x000176F8
		private int intGetIndexOfNode(TreeNode pv_oNode)
		{
			int intGetIndexOfNode;
			try
			{
				bool flag = pv_oNode.PrevNode != null;
				if (!flag)
				{
					intGetIndexOfNode = 1;
				}
			}
			catch (Exception ex)
			{
			}
			return intGetIndexOfNode;
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00019344 File Offset: 0x00017744
		private void InsertRolesOfUsers(bool pv_bOnlySelected)
		{
			checked
			{
				try
				{
					this.lblStatus.Text = "Đang cập nhật Roles for Users...";
					this.pgrBar.Visible = true;
					this.pgrBar.Maximum = this.mv_DSForImport.Tables["Sys_RFU"].Rows.Count;
					this.pgrBar.Step = 1;
					this.pgrBar.Value = 0;
					this.pgrBar.Minimum = 0;
					if (pv_bOnlySelected)
					{
						clsRole _clsRole = new clsRole();
						try
						{
							foreach (object obj in this.mv_DSForImport.Tables["Sys_RFU"].Rows)
							{
								DataRow dr = (DataRow)obj;
								ProgressBar pgrBar = this.pgrBar;
								pgrBar.Value++;
								this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
								this.lblPercent.Refresh();
								bool flag = Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false);
								if (flag)
								{
									bool flag2 = Strings.InStr("|" + this.mv_sInsertUser + "|", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("|", dr["sUID"]), "|")), CompareMethod.Binary) > 0;
									if (flag2)
									{
										_clsRole.bAddRoleForUser(Conversions.ToString(dr["sUID"]), Conversions.ToInteger(dr["iROLEID"]), Conversions.ToInteger(dr["iParentRoleID"]), globalModule.gv_sBranchID);
										this.InsertAllParentRole(Conversions.ToInteger(dr["iParentRoleID"]), Conversions.ToString(dr["sUID"]), this.mv_DSForImport.Tables["Sys_RFU"]);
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
					}
					else
					{
						clsRole _clsRole2 = new clsRole();
						try
						{
							foreach (object obj2 in this.mv_DSForImport.Tables["Sys_RFU"].Rows)
							{
								DataRow dr2 = (DataRow)obj2;
								ProgressBar pgrBar = this.pgrBar;
								pgrBar.Value++;
								this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
								this.lblPercent.Refresh();
								bool flag2 = Strings.InStr("|" + this.mv_sInsertUser + "|", Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("|", dr2["sUID"]), "|")), CompareMethod.Binary) > 0;
								if (flag2)
								{
									_clsRole2.bAddRoleForUser(Conversions.ToString(dr2["sUID"]), Conversions.ToInteger(dr2["iROLEID"]), Conversions.ToInteger(dr2["iParentRoleID"]), globalModule.gv_sBranchID);
									this.InsertAllParentRole(Conversions.ToInteger(dr2["iParentRoleID"]), Conversions.ToString(dr2["sUID"]), this.mv_DSForImport.Tables["Sys_RFU"]);
								}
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
					}
					this.lblStatus.Text = "Đã cập nhật xong toàn bộ cấu hình được chọn...";
					this.pgrBar.Visible = false;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x000197A0 File Offset: 0x00017BA0
		private void InsertAllParentRole(int pv_iParentRole, string pv_sUID, DataTable pv_DT)
		{
			try
			{
				try
				{
					foreach (object obj in pv_DT.Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dr["iROLEID"], pv_iParentRole, false), Operators.CompareObjectEqual(dr["sUID"], pv_sUID, false)));
						if (flag)
						{
							clsRole _clsRole = new clsRole();
							_clsRole.bAddRoleForUser(Conversions.ToString(dr["sUID"]), Conversions.ToInteger(dr["iROLEID"]), Conversions.ToInteger(dr["iParentRoleID"]), globalModule.gv_sBranchID);
							this.InsertAllParentRole(Conversions.ToInteger(dr["iParentRoleID"]), Conversions.ToString(dr["sUID"]), pv_DT);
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

		// Token: 0x06000269 RID: 617 RVA: 0x000198D8 File Offset: 0x00017CD8
		private void GetAllRoleImport(TreeNode pv_oNode)
		{
			checked
			{
				try
				{
					try
					{
						foreach (object obj in pv_oNode.Nodes)
						{
							TreeNode node = (TreeNode)obj;
							bool flag = node.ForeColor.Equals(Color.DarkGreen);
							if (flag)
							{
								this.mv_intAllRoleImport += node.GetNodeCount(true) + 1;
							}
							else
							{
								this.GetAllRoleImport(node);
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
		}

		// Token: 0x0600026A RID: 618 RVA: 0x000199A8 File Offset: 0x00017DA8
		private void UpdateRoleID(int pv_oldID, int pv_NewID)
		{
			try
			{
				try
				{
					foreach (object obj in this.mv_DTNeededRoles.Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dr["iParentRole"], pv_oldID, false);
						if (flag)
						{
							dr["iParentRole"] = pv_NewID;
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
				this.mv_DTNeededRoles.AcceptChanges();
				try
				{
					foreach (object obj2 in this.mv_DSForImport.Tables["Sys_RFU"].Rows)
					{
						DataRow dr2 = (DataRow)obj2;
						bool flag = Operators.ConditionalCompareObjectEqual(dr2["iRole"], pv_oldID, false);
						if (flag)
						{
							dr2["iRole"] = pv_NewID;
						}
						flag = Operators.ConditionalCompareObjectEqual(dr2["iParentRoleID"], pv_oldID, false);
						if (flag)
						{
							dr2["iParentRoleID"] = pv_NewID;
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
				this.mv_DSForImport.Tables["Sys_RFU"].AcceptChanges();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00019B84 File Offset: 0x00017F84
		private void InsertFunction()
		{
			checked
			{
				try
				{
					this.lblStatus.Text = "Đang cập nhật chức năng...";
					this.pgrBar.Visible = true;
					this.pgrBar.Maximum = this.mv_DSForImport.Tables["Sys_Functions"].Rows.Count;
					this.pgrBar.Value = 0;
					this.pgrBar.Minimum = 0;
					clsFunction _clsFunction = new clsFunction();
					bool flag = !this.mv_DSForImport.Tables["Sys_Functions"].Columns.Contains("newID");
					if (flag)
					{
					}
					try
					{
						foreach (object obj in this.mv_DSForImport.Tables["Sys_Functions"].Rows)
						{
							DataRow dr = (DataRow)obj;
							ProgressBar pgrBar = this.pgrBar;
							pgrBar.Value++;
							this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
							this.lblPercent.Refresh();
							flag = Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false);
							if (flag)
							{
								bool flag2 = _clsFunction.bIsexited(Conversions.ToString(dr["sFunctionName"]), globalModule.gv_sBranchID);
								if (flag2)
								{
									_clsFunction.bUpdate(globalModule.gv_sBranchID, Conversions.ToString(dr["sFunctionName"]), Conversions.ToString(dr["sDLLname"]), Conversions.ToString(dr["sFormName"]), Conversions.ToString(dr["sAssemblyName"]), Conversions.ToBoolean(dr["bEnable"]), Conversions.ToString(dr["sParameterList"]), Conversions.ToString(dr["sDesc"]));
								}
								else
								{
									_clsFunction.bAddNew(globalModule.gv_sBranchID, Conversions.ToInteger(dr["PK_iID"]), Conversions.ToString(dr["sFunctionName"]), Conversions.ToString(dr["sDLLname"]), Conversions.ToString(dr["sFormName"]), Conversions.ToString(dr["sAssemblyName"]), Conversions.ToBoolean(dr["bEnable"]), Conversions.ToString(dr["sDesc"]), false, 1);
									int mv_iID = _clsFunction.GetBiggestID();
									dr["newID"] = mv_iID;
									DataRow[] arrdr = this.mv_DSForImport.Tables["Sys_ROLES"].Select(Conversions.ToString(Operators.ConcatenateObject("FK_iFunctionID=", dr["PK_iID"])));
									flag2 = (arrdr.GetLength(0) > 0);
									if (flag2)
									{
										arrdr[0]["FK_iFunctionID"] = mv_iID;
										this.mv_DSForImport.Tables["Sys_ROLES"].AcceptChanges();
									}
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
					this.pgrBar.Visible = false;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00019F24 File Offset: 0x00018324
		private void InsertUser()
		{
			checked
			{
				try
				{
					this.mv_sInsertUser = string.Empty;
					this.lblStatus.Text = "Đang cập nhật người dùng...";
					this.pgrBar.Visible = true;
					this.pgrBar.Maximum = this.mv_DSForImport.Tables["Sys_USERS"].Rows.Count;
					this.pgrBar.Value = 0;
					this.pgrBar.Minimum = 0;
					clsUser _clsUser = new clsUser();
					bool flag;
					try
					{
						foreach (object obj in this.tvwUserOutput.Nodes[0].Nodes)
						{
							TreeNode _node = (TreeNode)obj;
							flag = _node.Checked;
							if (flag)
							{
								string sv_sUID = _node.Text;
								DataRow[] dr = this.mv_DSForImport.Tables["Sys_USERS"].Select("PK_sUID='" + sv_sUID + "'");
								flag = (dr.GetLength(0) > 0);
								if (flag)
								{
									ProgressBar pgrBar = this.pgrBar;
									pgrBar.Value++;
									this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
									this.lblPercent.Refresh();
									flag = _clsUser.bIsExisted(Conversions.ToString(dr[0]["PK_sUID"]), globalModule.gv_sBranchID);
									if (flag)
									{
										_clsUser.UpdateUser(globalModule.gv_sBranchID, Conversions.ToString(dr[0]["PK_sUID"]), Conversions.ToString(dr[0]["sFullName"]), Conversions.ToString(dr[0]["sDepart"]), Conversions.ToString(dr[0]["sDesc"]));
									}
									else
									{
										_clsUser.InsertUser(globalModule.gv_sBranchID, Conversions.ToString(dr[0]["PK_sUID"]), Conversions.ToString(dr[0]["sFullName"]), Conversions.ToString(dr[0]["sPwd"]), Conversions.ToInteger(dr[0]["iSecurityLevel"]), Conversions.ToString(dr[0]["sDepart"]), Conversions.ToString(dr[0]["sDesc"]), false);
									}
									this.mv_sInsertUser = this.mv_sInsertUser + sv_sUID + "|";
								}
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
					flag = (Operators.CompareString(this.mv_sInsertUser.Trim(), string.Empty, false) != 0);
					if (flag)
					{
						this.mv_sInsertUser = this.mv_sInsertUser.Substring(0, this.mv_sInsertUser.Length - 1);
					}
					this.pgrBar.Visible = false;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0001A26C File Offset: 0x0001866C
		private void InsertTbrBtnr()
		{
			checked
			{
				try
				{
					this.lblStatus.Text = "Đang cập nhật ToolbarCollection...";
					this.pgrBar.Visible = true;
					this.pgrBar.Maximum = this.mv_DSForImport.Tables["Sys_ToolBarButton"].Rows.Count;
					this.pgrBar.Value = 0;
					this.pgrBar.Minimum = 0;
					clsTbrButton _clsTbrButton = new clsTbrButton();
					try
					{
						foreach (object obj in this.mv_DSForImport.Tables["Sys_ToolBarButton"].Rows)
						{
							DataRow dr = (DataRow)obj;
							bool flag = !_clsTbrButton.bIsExisted(Conversions.ToString(dr["sName"]), Conversions.ToInteger(dr["FP_intRoleID"]));
							if (flag)
							{
								ProgressBar pgrBar = this.pgrBar;
								pgrBar.Value++;
								_clsTbrButton.InsertButton(Conversions.ToInteger(dr["FP_intRoleID"]), globalModule.gv_sBranchID, Conversions.ToString(dr["sText"]), Conversions.ToString(dr["sIconPath"]), Conversions.ToString(dr["sDesc"]), Conversions.ToString(dr["sTTT"]), Conversions.ToInteger(dr["intRolePerformed"]), Conversions.ToInteger(dr["intOrder"]), Conversions.ToString(dr["sName"]), Conversions.ToInteger(dr["intStyle"]), Conversions.ToString(dr["sRoleName"]), Conversions.ToInteger(dr["intDisplayText"]));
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
					this.pgrBar.Visible = false;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0001A4A8 File Offset: 0x000188A8
		private void InsertParam()
		{
			checked
			{
				try
				{
					this.lblStatus.Text = "Đang cập nhật tham số...";
					this.pgrBar.Visible = true;
					this.pgrBar.Maximum = this.mv_DSForImport.Tables["Sys_Params"].Rows.Count;
					this.pgrBar.Value = 0;
					this.pgrBar.Minimum = 0;
					cls_Parameter clsParam = new cls_Parameter();
					try
					{
						foreach (object obj in this.mv_DSForImport.Tables["Sys_Params"].Rows)
						{
							DataRow dr = (DataRow)obj;
							ProgressBar pgrBar = this.pgrBar;
							pgrBar.Value++;
							this.lblPercent.Text = ((int)Math.Round((double)(this.pgrBar.Value * 100) / (double)this.pgrBar.Maximum)).ToString() + " %";
							this.lblPercent.Refresh();
							bool flag = Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false);
							if (flag)
							{
								bool flag2 = clsParam.bIsexited(Conversions.ToString(dr["sName"]), globalModule.gv_sBranchID);
								if (flag2)
								{
									clsParam.bUpdate(globalModule.gv_sBranchID, Conversions.ToString(dr["sName"]), Conversions.ToString(dr["sValue"]), Conversions.ToString(dr["sDataType"]), Conversions.ToString(dr["sDesc"]), Conversions.ToInteger(dr["iMonth"]), Conversions.ToInteger(dr["iYear"]), Conversions.ToInteger(dr["iStatus"]));
								}
								else
								{
									clsParam.bAddNew(Conversions.ToInteger(dr["ID"]), globalModule.gv_sBranchID, Conversions.ToString(dr["sName"]), Conversions.ToString(dr["sValue"]), Conversions.ToString(dr["sDataType"]), Conversions.ToString(dr["sDesc"]), Conversions.ToInteger(dr["iMonth"]), Conversions.ToInteger(dr["iYear"]), 1, "OPTIONAL");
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
					this.pgrBar.Visible = false;
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0001A788 File Offset: 0x00018B88
		private void GetUserInfor()
		{
			try
			{
				foreach (object obj in this.tvwUserOutput.Nodes[0].Nodes)
				{
					TreeNode _node = (TreeNode)obj;
					bool flag = _node.Checked;
					if (flag)
					{
						string sv_sUID = _node.Text;
						flag = this.optIncludingRolesOfUser.Checked;
						if (flag)
						{
							this.GetDataFromUserTableToUserTable(ref this.DTUsers, globalModule.gv_dsUser.Tables[0], sv_sUID);
							flag = this.optAllRoles.Checked;
							if (flag)
							{
								this.GetDataFromRFUTableToRFUTable(ref this.DTRoleForUsers, this.mv_DSRoleForUsers.Tables[0], sv_sUID, false);
							}
							else
							{
								this.GetDataFromRFUTableToRFUTable(ref this.DTRoleForUsers, this.mv_DSRoleForUsers.Tables[0], sv_sUID, true);
							}
						}
						else
						{
							this.GetDataFromUserTableToUserTable(ref this.DTUsers, globalModule.gv_dsUser.Tables[0], sv_sUID);
						}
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

		// Token: 0x06000270 RID: 624 RVA: 0x0001A8CC File Offset: 0x00018CCC
		private void GetDataFromRFUTableToRFUTable(ref DataTable _DesTable, DataTable _SourceTable, string pv_sUID, bool bOnlySelected = false)
		{
			try
			{
				if (bOnlySelected)
				{
					try
					{
						foreach (object obj in _SourceTable.Rows)
						{
							DataRow dr = (DataRow)obj;
							bool flag = Conversions.ToBoolean(Operators.AndObject(Operators.CompareObjectEqual(dr["CHON"], "T", false), Operators.CompareObjectEqual(dr["sUID"], pv_sUID, false)));
							if (flag)
							{
								DataRow _DR = _DesTable.NewRow();
								try
								{
									foreach (object obj2 in _SourceTable.Columns)
									{
										DataColumn dc = (DataColumn)obj2;
										_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(dr[dc.ColumnName]);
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
								_DesTable.Rows.Add(_DR);
								DataRow[] _DR2 = globalModule.gv_dsRole.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("iRole=", dr["iROLEID"])));
								flag = (_DR2.GetLength(0) > 0);
								if (flag)
								{
									bool flag2 = this.DTRoles.Select(Conversions.ToString(Operators.ConcatenateObject("iRole=", dr["iROLEID"]))).GetLength(0) > 0;
									if (!flag2)
									{
										DataRow _DR3 = this.DTRoles.NewRow();
										try
										{
											foreach (object obj3 in globalModule.gv_dsRole.Tables[0].Columns)
											{
												DataColumn dc2 = (DataColumn)obj3;
												_DR3[dc2.ColumnName] = RuntimeHelpers.GetObjectValue(_DR2[0][dc2.ColumnName]);
											}
										}
										finally
										{
											IEnumerator enumerator3;
											flag = (enumerator3 is IDisposable);
											if (flag)
											{
												(enumerator3 as IDisposable).Dispose();
											}
										}
										this.DTRoles.Rows.Add(_DR3);
										this.ms_FindAllParentRoles(ref _DesTable, _SourceTable, Conversions.ToInteger(_DR2[0]["iParentRole"]));
									}
								}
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
					this.DTRoles.AcceptChanges();
					_DesTable.AcceptChanges();
				}
				else
				{
					try
					{
						foreach (object obj4 in _SourceTable.Rows)
						{
							DataRow dr2 = (DataRow)obj4;
							bool flag = Operators.ConditionalCompareObjectEqual(dr2["sUID"], pv_sUID, false);
							if (flag)
							{
								DataRow _DR4 = _DesTable.NewRow();
								try
								{
									foreach (object obj5 in _SourceTable.Columns)
									{
										DataColumn dc3 = (DataColumn)obj5;
										_DR4[dc3.ColumnName] = RuntimeHelpers.GetObjectValue(dr2[dc3.ColumnName]);
									}
								}
								finally
								{
									IEnumerator enumerator5;
									flag = (enumerator5 is IDisposable);
									if (flag)
									{
										(enumerator5 as IDisposable).Dispose();
									}
								}
								_DesTable.Rows.Add(_DR4);
								DataRow[] _DR5 = globalModule.gv_dsRole.Tables[0].Select(Conversions.ToString(Operators.ConcatenateObject("iRole=", dr2["iROLEID"])));
								flag = (_DR5.GetLength(0) > 0);
								if (flag)
								{
									bool flag2 = this.DTRoles.Select(Conversions.ToString(Operators.ConcatenateObject("iRole=", dr2["iROLEID"]))).GetLength(0) > 0;
									if (!flag2)
									{
										DataRow _DR6 = this.DTRoles.NewRow();
										try
										{
											foreach (object obj6 in globalModule.gv_dsRole.Tables[0].Columns)
											{
												DataColumn dc4 = (DataColumn)obj6;
												_DR6[dc4.ColumnName] = RuntimeHelpers.GetObjectValue(_DR5[0][dc4.ColumnName]);
											}
										}
										finally
										{
											IEnumerator enumerator6;
											flag = (enumerator6 is IDisposable);
											if (flag)
											{
												(enumerator6 as IDisposable).Dispose();
											}
										}
										this.DTRoles.Rows.Add(_DR6);
										this.ms_FindAllParentRoles(ref _DesTable, _SourceTable, Conversions.ToInteger(_DR5[0]["iParentRole"]));
									}
								}
							}
						}
					}
					finally
					{
						IEnumerator enumerator4;
						bool flag = enumerator4 is IDisposable;
						if (flag)
						{
							(enumerator4 as IDisposable).Dispose();
						}
					}
					this.DTRoles.AcceptChanges();
					_DesTable.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0001AE6C File Offset: 0x0001926C
		private void GetDataFromUserTableToUserTable(ref DataTable _DesTable, DataTable _SourceTable, string pv_sUID)
		{
			try
			{
				try
				{
					foreach (object obj in _SourceTable.Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dr["PK_sUID"], pv_sUID, false);
						if (flag)
						{
							DataRow _DR = _DesTable.NewRow();
							try
							{
								foreach (object obj2 in _SourceTable.Columns)
								{
									DataColumn dc = (DataColumn)obj2;
									_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(dr[dc.ColumnName]);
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
							_DesTable.Rows.Add(_DR);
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
				_DesTable.AcceptChanges();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0001AFD8 File Offset: 0x000193D8
		private void GetSelectedData(ref DataTable _DesTable, DataTable _SourceTable)
		{
			try
			{
				try
				{
					foreach (object obj in _SourceTable.Rows)
					{
						DataRow dr = (DataRow)obj;
						bool flag = Operators.ConditionalCompareObjectEqual(dr["CHON"], "T", false);
						if (flag)
						{
							DataRow _DR = _DesTable.NewRow();
							try
							{
								foreach (object obj2 in _SourceTable.Columns)
								{
									DataColumn dc = (DataColumn)obj2;
									_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(dr[dc.ColumnName]);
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
							_DesTable.Rows.Add(_DR);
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
				_DesTable.AcceptChanges();
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0001B148 File Offset: 0x00019548
		private void GetRolesData()
		{
			try
			{
				bool flag = this.mv_bOutIn;
				if (flag)
				{
					try
					{
						foreach (object obj in this.tvwRoleOutput.Nodes)
						{
							TreeNode _node = (TreeNode)obj;
							bool flag2 = _node.Checked;
							if (flag2)
							{
								this.RecurSiveNodeForRole(_node);
								this.ms_FindAllParentRoles(_node);
							}
							else
							{
								this.RecurSiveNodeForRoleNotSelected(_node);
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
					this.DTRoles.AcceptChanges();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0001B21C File Offset: 0x0001961C
		private void RecurSiveNodeForRole(TreeNode pv_oNode)
		{
			checked
			{
				try
				{
					bool flag = this.mv_bOutIn;
					if (flag)
					{
						try
						{
							foreach (object obj in pv_oNode.Nodes)
							{
								TreeNode _node = (TreeNode)obj;
								int intRole = Conversions.ToInteger(_node.Tag.ToString().Substring(_node.Tag.ToString().IndexOf("#") + 1));
								DataRow[] DR = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(intRole));
								flag = (DR.GetLength(0) > 0);
								if (flag)
								{
									bool flag2 = this.DTRoles.Select("iRole=" + Conversions.ToString(intRole)).GetLength(0) > 0;
									if (!flag2)
									{
										DataRow _DR = this.DTRoles.NewRow();
										try
										{
											foreach (object obj2 in globalModule.gv_dsRole.Tables[0].Columns)
											{
												DataColumn dc = (DataColumn)obj2;
												_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(DR[0][dc.ColumnName]);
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
										this.DTRoles.Rows.Add(_DR);
									}
								}
								this.RecurSiveNodeForRole(_node);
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
					else
					{
						try
						{
							foreach (object obj3 in pv_oNode.Nodes)
							{
								TreeNode _node2 = (TreeNode)obj3;
								int intRole2 = Conversions.ToInteger(_node2.Tag.ToString().Substring(_node2.Tag.ToString().IndexOf("#") + 1));
								DataRow[] DR2 = this.mv_DSForImport.Tables["Sys_ROLES"].Select("iRole=" + Conversions.ToString(intRole2));
								bool flag2 = DR2.GetLength(0) > 0;
								if (flag2)
								{
									flag = (this.mv_DTNeededRoles.Select("iRole=" + Conversions.ToString(intRole2)).GetLength(0) > 0);
									if (!flag)
									{
										DataRow _DR2 = this.mv_DTNeededRoles.NewRow();
										try
										{
											foreach (object obj4 in this.mv_DSForImport.Tables["Sys_ROLES"].Columns)
											{
												DataColumn dc2 = (DataColumn)obj4;
												_DR2[dc2.ColumnName] = RuntimeHelpers.GetObjectValue(DR2[0][dc2.ColumnName]);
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
										this.mv_DTNeededRoles.Rows.Add(_DR2);
									}
								}
								this.RecurSiveNodeForRole(_node2);
							}
						}
						finally
						{
							IEnumerator enumerator3;
							bool flag2 = enumerator3 is IDisposable;
							if (flag2)
							{
								(enumerator3 as IDisposable).Dispose();
							}
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0001B614 File Offset: 0x00019A14
		private void RecurSiveNodeForRoleNotSelected(TreeNode pv_oNode)
		{
			try
			{
				try
				{
					foreach (object obj in pv_oNode.Nodes)
					{
						TreeNode _node = (TreeNode)obj;
						bool flag = _node.Checked;
						if (flag)
						{
							this.RecurSiveNodeForRole(_node);
							this.ms_FindAllParentRoles(_node);
						}
						else
						{
							this.RecurSiveNodeForRoleNotSelected(_node);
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

		// Token: 0x06000276 RID: 630 RVA: 0x0001B6C0 File Offset: 0x00019AC0
		private void ms_FindAllParentRoles(TreeNode pv_oNode)
		{
			checked
			{
				try
				{
					bool flag = this.mv_bOutIn;
					if (flag)
					{
						bool flag2 = pv_oNode.Text.ToUpper().Equals("ROLES");
						if (!flag2)
						{
							int sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							flag2 = !pv_oNode.Parent.Text.ToUpper().Equals("ROLES");
							if (flag2)
							{
								flag = (this.DTRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) == 0);
								if (flag)
								{
									DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
									flag2 = (sv_oDRRole.GetLength(0) > 0);
									if (flag2)
									{
										flag = (this.DTRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) > 0);
										if (!flag)
										{
											DataRow _DR = this.DTRoles.NewRow();
											try
											{
												foreach (object obj in globalModule.gv_dsRole.Tables[0].Columns)
												{
													DataColumn dc = (DataColumn)obj;
													_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(sv_oDRRole[0][dc.ColumnName]);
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
											this.DTRoles.Rows.Add(_DR);
										}
									}
								}
								this.ms_FindAllParentRoles(pv_oNode.Parent);
							}
							else
							{
								sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
								flag2 = (this.DTRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) == 0);
								if (flag2)
								{
									DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(sv_iRoleID));
									flag2 = (sv_oDRRole.GetLength(0) > 0);
									if (flag2)
									{
										flag = (this.DTRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) > 0);
										if (!flag)
										{
											DataRow _DR2 = this.DTRoles.NewRow();
											try
											{
												foreach (object obj2 in globalModule.gv_dsRole.Tables[0].Columns)
												{
													DataColumn dc2 = (DataColumn)obj2;
													_DR2[dc2.ColumnName] = RuntimeHelpers.GetObjectValue(sv_oDRRole[0][dc2.ColumnName]);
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
											this.DTRoles.Rows.Add(_DR2);
										}
									}
								}
							}
						}
					}
					else
					{
						bool flag2 = pv_oNode.Text.ToUpper().Equals("ROLES");
						if (!flag2)
						{
							int sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
							flag2 = !pv_oNode.Parent.Text.ToUpper().Equals("ROLES");
							if (flag2)
							{
								flag = (this.mv_DTNeededRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) == 0);
								if (flag)
								{
									DataRow[] sv_oDRRole = this.mv_DSForImport.Tables["Sys_ROLES"].Select("iRole=" + Conversions.ToString(sv_iRoleID));
									flag2 = (sv_oDRRole.GetLength(0) > 0);
									if (flag2)
									{
										flag = (this.mv_DTNeededRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) > 0);
										if (!flag)
										{
											DataRow _DR3 = this.mv_DTNeededRoles.NewRow();
											try
											{
												foreach (object obj3 in this.mv_DSForImport.Tables["Sys_ROLES"].Columns)
												{
													DataColumn dc3 = (DataColumn)obj3;
													_DR3[dc3.ColumnName] = RuntimeHelpers.GetObjectValue(sv_oDRRole[0][dc3.ColumnName]);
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
											this.mv_DTNeededRoles.Rows.Add(_DR3);
										}
									}
								}
								this.ms_FindAllParentRoles(pv_oNode.Parent);
							}
							else
							{
								sv_iRoleID = Conversions.ToInteger(pv_oNode.Tag.ToString().Substring(pv_oNode.Tag.ToString().IndexOf("#") + 1));
								flag2 = (this.mv_DTNeededRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) == 0);
								if (flag2)
								{
									DataRow[] sv_oDRRole = this.mv_DSForImport.Tables["Sys_ROLES"].Select("iRole=" + Conversions.ToString(sv_iRoleID));
									flag2 = (sv_oDRRole.GetLength(0) > 0);
									if (flag2)
									{
										flag = (this.mv_DTNeededRoles.Select("iRole=" + Conversions.ToString(sv_iRoleID)).GetLength(0) > 0);
										if (!flag)
										{
											DataRow _DR4 = this.mv_DTNeededRoles.NewRow();
											try
											{
												foreach (object obj4 in this.mv_DSForImport.Tables["Sys_ROLES"].Columns)
												{
													DataColumn dc4 = (DataColumn)obj4;
													_DR4[dc4.ColumnName] = RuntimeHelpers.GetObjectValue(sv_oDRRole[0][dc4.ColumnName]);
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
											this.mv_DTNeededRoles.Rows.Add(_DR4);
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
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0001BDE8 File Offset: 0x0001A1E8
		public void ms_FindAllParentRoles(ref DataTable DesTable, DataTable SourceTable, int pv_intParentRole)
		{
			try
			{
				DataRow[] sv_oDRRole = globalModule.gv_dsRole.Tables[0].Select("iRole=" + Conversions.ToString(pv_intParentRole));
				bool flag = sv_oDRRole.GetLength(0) > 0;
				if (flag)
				{
					bool flag2 = this.DTRoles.Select("iRole=" + Conversions.ToString(pv_intParentRole)).GetLength(0) > 0;
					if (!flag2)
					{
						DataRow _DR = this.DTRoles.NewRow();
						try
						{
							foreach (object obj in globalModule.gv_dsRole.Tables[0].Columns)
							{
								DataColumn dc = (DataColumn)obj;
								_DR[dc.ColumnName] = RuntimeHelpers.GetObjectValue(sv_oDRRole[0][dc.ColumnName]);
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
						this.DTRoles.Rows.Add(_DR);
						DataRow[] ArrdrRFU = SourceTable.Select("iRoleID=" + Conversions.ToString(pv_intParentRole));
						flag2 = (ArrdrRFU.GetLength(0) > 0);
						if (flag2)
						{
							flag = (DesTable.Select("iRoleID=" + Conversions.ToString(pv_intParentRole)).GetLength(0) > 0);
							if (!flag)
							{
								DataRow _DrRFU = DesTable.NewRow();
								try
								{
									foreach (object obj2 in SourceTable.Columns)
									{
										DataColumn dc2 = (DataColumn)obj2;
										_DrRFU[dc2.ColumnName] = RuntimeHelpers.GetObjectValue(ArrdrRFU[0][dc2.ColumnName]);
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
								DesTable.Rows.Add(_DrRFU);
							}
						}
						this.ms_FindAllParentRoles(ref DesTable, SourceTable, Conversions.ToInteger(sv_oDRRole[0]["iParentRole"]));
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0001C064 File Offset: 0x0001A464
		private void tvwRoleOutput_ItemDrag(object sender, ItemDragEventArgs e)
		{
			try
			{
				bool flag = e.Button == MouseButtons.Left;
				if (flag)
				{
					bool flag2 = Strings.InStr(((TreeNode)e.Item).Tag.ToString().ToUpper(), "ROOTROLE", CompareMethod.Binary) <= 0;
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

		// Token: 0x06000279 RID: 633 RVA: 0x0001C0EC File Offset: 0x0001A4EC
		private void tvwRoleOutput_DragEnter(object sender, DragEventArgs e)
		{
			bool dataPresent = e.Data.GetDataPresent("System.Windows.Forms.TreeNode", false);
			if (dataPresent)
			{
				bool flag = Strings.InStr(((TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode")).Tag.ToString().ToUpper(), "ROOTROLE", CompareMethod.Binary) <= 0;
				if (flag)
				{
					e.Effect = DragDropEffects.Copy;
				}
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0001C154 File Offset: 0x0001A554
		private void tvwDbRole_DragDrop(object sender, DragEventArgs e)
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
					flag = (DestinationNode == null);
					bool flag2;
					if (flag)
					{
						flag2 = (this.tvwDbRole.GetNodeCount(true) > 0);
						if (flag2)
						{
							DestinationNode = this.tvwDbRole.Nodes[0];
						}
					}
					this.mv_arrNode.Clear();
					this.getAllChildNode(DragNode);
					flag2 = (DestinationNode != null);
					if (flag2)
					{
						flag = !DestinationNode.ForeColor.Equals(Color.DarkGreen);
						if (flag)
						{
							bool flag3 = DestinationNode != DragNode;
							if (flag3)
							{
								bool flag4 = DestinationNode != DragNode.Parent;
								if (flag4)
								{
									bool flag5 = Conversions.ToBoolean(Operators.OrObject(Operators.AndObject(Operators.CompareObjectEqual(DestinationNode.Tag, "ROOTROLE#-2", false), Operators.CompareObjectEqual(DragNode.Parent.Tag, "ROOTROLE#-2", false)), Operators.AndObject(Operators.CompareObjectNotEqual(DestinationNode.Tag, "ROOTROLE#-2", false), Operators.CompareObjectNotEqual(DragNode.Parent.Tag, "ROOTROLE#-2", false))));
									if (flag5)
									{
										bool flag6 = this.bIsLeafRoleHasChild(DestinationNode);
										if (flag6)
										{
											int intSourceRoleID = Conversions.ToInteger(DragNode.Tag.ToString().Substring(DragNode.Tag.ToString().IndexOf("#") + 1));
											int intSourceParentRoleID = Conversions.ToInteger(DestinationNode.Tag.ToString().Substring(DestinationNode.Tag.ToString().IndexOf("#") + 1));
											TreeNode TemNode = (TreeNode)((TreeNode)e.Data.GetData("System.Windows.Forms.TreeNode", false)).Clone();
											TreeNode treeNode = TemNode;
											treeNode.ForeColor = Color.DarkGreen;
											treeNode.NodeFont = new Font("Arial", 10f, FontStyle.Bold, GraphicsUnit.Point);
											this.ChangeColor(TemNode);
											DestinationNode.Nodes.Add(TemNode);
											this.tvwDbRole.SelectedNode = DestinationNode;
											DestinationNode.Expand();
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0001C3D8 File Offset: 0x0001A7D8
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

		// Token: 0x0600027C RID: 636 RVA: 0x0001C474 File Offset: 0x0001A874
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

		// Token: 0x0600027D RID: 637 RVA: 0x0001C58C File Offset: 0x0001A98C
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

		// Token: 0x0600027E RID: 638 RVA: 0x0001C700 File Offset: 0x0001AB00
		private void ChangeColor(TreeNode pv_oNode)
		{
			try
			{
				try
				{
					foreach (object obj in pv_oNode.Nodes)
					{
						TreeNode node = (TreeNode)obj;
						TreeNode treeNode = node;
						treeNode.ForeColor = pv_oNode.ForeColor;
						this.ChangeColor(node);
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

		// Token: 0x0600027F RID: 639 RVA: 0x0001C7A4 File Offset: 0x0001ABA4
		private bool bIsLeafRoleHasChild(TreeNode pv_oNode)
		{
			return Conversions.ToBoolean(Operators.OrObject(Operators.CompareObjectEqual(pv_oNode.Tag, "ROOTROLE#-2", false), Strings.InStr(pv_oNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & this.bhasNoFunction(pv_oNode)));
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0001C80C File Offset: 0x0001AC0C
		private bool bIsLeafRole(TreeNode pv_oNode)
		{
			return Strings.InStr(pv_oNode.Tag.ToString().ToUpper(), "LEAFROLES", CompareMethod.Binary) > 0 & pv_oNode.GetNodeCount(false) == 0 & this.bhasNoFunction(pv_oNode);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0001C85C File Offset: 0x0001AC5C
		private bool bIsSubSystemNode(TreeNode pv_oNode)
		{
			return Operators.ConditionalCompareObjectEqual(pv_oNode.Parent.Tag, "ROOTROLE#-2", false);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0001C894 File Offset: 0x0001AC94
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

		// Token: 0x06000283 RID: 643 RVA: 0x0001C9B0 File Offset: 0x0001ADB0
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

		// Token: 0x06000284 RID: 644 RVA: 0x0001CA68 File Offset: 0x0001AE68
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

		// Token: 0x06000285 RID: 645 RVA: 0x0001CB00 File Offset: 0x0001AF00
		private void tvwDbRole_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Delete;
			if (flag)
			{
				bool flag2 = this.tvwDbRole.SelectedNode.ForeColor.Equals(Color.DarkGreen);
				if (flag2)
				{
					this.tvwDbRole.SelectedNode.Remove();
				}
			}
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0001CB5C File Offset: 0x0001AF5C
		private bool bCheckUnit()
		{
			bool bCheckUnit;
			return bCheckUnit;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0001CB6C File Offset: 0x0001AF6C
		private void tvwRoleOutput_AfterSelect(object sender, TreeViewEventArgs e)
		{
		}

		// Token: 0x040000B2 RID: 178
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x040000B3 RID: 179
		public TreeNode mv_oUserNode;

		// Token: 0x040000B4 RID: 180
		public TreeNode mv_oRoleNode;

		// Token: 0x040000B5 RID: 181
		private DataSet mv_DSRoleForUsers;

		// Token: 0x040000B6 RID: 182
		private DataSet mv_DSRoleExport;

		// Token: 0x040000B7 RID: 183
		private DataSet mv_DSFunctions;

		// Token: 0x040000B8 RID: 184
		private DataSet mv_DSParams;

		// Token: 0x040000B9 RID: 185
		private DataSet mv_DSTbrBtn;

		// Token: 0x040000BA RID: 186
		private DataSet mv_DSXML;

		// Token: 0x040000BB RID: 187
		private DataSet mv_DS;

		// Token: 0x040000BC RID: 188
		private const byte CtrlMask = 8;

		// Token: 0x040000BD RID: 189
		private DataTable DTRoleForUsers;

		// Token: 0x040000BE RID: 190
		private DataTable DTFunctions;

		// Token: 0x040000BF RID: 191
		private DataTable DTParams;

		// Token: 0x040000C0 RID: 192
		private ArrayList mv_arrNode;

		// Token: 0x040000C1 RID: 193
		private DataTable DTUsers;

		// Token: 0x040000C2 RID: 194
		private DataTable DTRoles;

		// Token: 0x040000C3 RID: 195
		public bool mv_bOutIn;

		// Token: 0x040000C4 RID: 196
		public DataSet mv_DSForImport;

		// Token: 0x040000C5 RID: 197
		public DataTable mv_DTNeededRoles;

		// Token: 0x040000C6 RID: 198
		private string mv_sInsertUser;

		// Token: 0x040000C7 RID: 199
		public int mv_intAllRoleImport;

		// Token: 0x040000C8 RID: 200
		public bool mv_bCancel;

		// Token: 0x040000C9 RID: 201
		private string mv_sFileName;

		// Token: 0x040000CB RID: 203
		[AccessedThroughProperty("TabControl1")]
		private TabControl _TabControl1;

		// Token: 0x040000CC RID: 204
		[AccessedThroughProperty("TabPage1")]
		private TabPage _TabPage1;

		// Token: 0x040000CD RID: 205
		[AccessedThroughProperty("TabPage2")]
		private TabPage _TabPage2;

		// Token: 0x040000CE RID: 206
		[AccessedThroughProperty("TabPage3")]
		private TabPage _TabPage3;

		// Token: 0x040000CF RID: 207
		[AccessedThroughProperty("TabPage4")]
		private TabPage _TabPage4;

		// Token: 0x040000D0 RID: 208
		[AccessedThroughProperty("imgAdminnistration")]
		private ImageList _imgAdminnistration;

		// Token: 0x040000D1 RID: 209
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x040000D2 RID: 210
		[AccessedThroughProperty("Splitter1")]
		private Splitter _Splitter1;

		// Token: 0x040000D3 RID: 211
		[AccessedThroughProperty("Panel1")]
		private Panel _Panel1;

		// Token: 0x040000D4 RID: 212
		[AccessedThroughProperty("GroupBox2")]
		private GroupBox _GroupBox2;

		// Token: 0x040000D5 RID: 213
		[AccessedThroughProperty("tvwRoleOutput")]
		private TreeView _tvwRoleOutput;

		// Token: 0x040000D6 RID: 214
		[AccessedThroughProperty("tvwUserOutput")]
		private TreeView _tvwUserOutput;

		// Token: 0x040000D7 RID: 215
		[AccessedThroughProperty("cmdSave")]
		private Button _cmdSave;

		// Token: 0x040000D8 RID: 216
		[AccessedThroughProperty("grdListFunction_Output")]
		private DataGrid _grdListFunction_Output;

		// Token: 0x040000D9 RID: 217
		[AccessedThroughProperty("grdListParam_output")]
		private DataGrid _grdListParam_output;

		// Token: 0x040000DA RID: 218
		[AccessedThroughProperty("DataGridTextBoxColumn1")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn1;

		// Token: 0x040000DB RID: 219
		[AccessedThroughProperty("DataGridTextBoxColumn2")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn2;

		// Token: 0x040000DC RID: 220
		[AccessedThroughProperty("DataGridTextBoxColumn3")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn3;

		// Token: 0x040000DD RID: 221
		[AccessedThroughProperty("DataGridTextBoxColumn4")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn4;

		// Token: 0x040000DE RID: 222
		[AccessedThroughProperty("DataGridBoolColumn2")]
		private DataGridBoolColumn _DataGridBoolColumn2;

		// Token: 0x040000DF RID: 223
		[AccessedThroughProperty("DataGridTextBoxColumn5")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn5;

		// Token: 0x040000E0 RID: 224
		[AccessedThroughProperty("DataGridTextBoxColumn6")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn6;

		// Token: 0x040000E1 RID: 225
		[AccessedThroughProperty("DataGridTextBoxColumn7")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn7;

		// Token: 0x040000E2 RID: 226
		[AccessedThroughProperty("DataGridTextBoxColumn8")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn8;

		// Token: 0x040000E3 RID: 227
		[AccessedThroughProperty("chkReserved1")]
		private CheckBox _chkReserved1;

		// Token: 0x040000E4 RID: 228
		[AccessedThroughProperty("chkCheckAll1")]
		private CheckBox _chkCheckAll1;

		// Token: 0x040000E5 RID: 229
		[AccessedThroughProperty("chkReserved2")]
		private CheckBox _chkReserved2;

		// Token: 0x040000E6 RID: 230
		[AccessedThroughProperty("chkCheckAll2")]
		private CheckBox _chkCheckAll2;

		// Token: 0x040000E7 RID: 231
		[AccessedThroughProperty("chkCheckAll3")]
		private CheckBox _chkCheckAll3;

		// Token: 0x040000E8 RID: 232
		[AccessedThroughProperty("chkReserved3")]
		private CheckBox _chkReserved3;

		// Token: 0x040000E9 RID: 233
		[AccessedThroughProperty("grbRoleForUserOption")]
		private GroupBox _grbRoleForUserOption;

		// Token: 0x040000EA RID: 234
		[AccessedThroughProperty("optIncludingRolesOfUser")]
		private RadioButton _optIncludingRolesOfUser;

		// Token: 0x040000EB RID: 235
		[AccessedThroughProperty("optOnlyUser")]
		private RadioButton _optOnlyUser;

		// Token: 0x040000EC RID: 236
		[AccessedThroughProperty("optOnlySelectedRoles")]
		private RadioButton _optOnlySelectedRoles;

		// Token: 0x040000ED RID: 237
		[AccessedThroughProperty("optAllRoles")]
		private RadioButton _optAllRoles;

		// Token: 0x040000EE RID: 238
		[AccessedThroughProperty("DataGridBoolColumn3")]
		private DataGridBoolColumn _DataGridBoolColumn3;

		// Token: 0x040000EF RID: 239
		[AccessedThroughProperty("SysFunctions_OUT")]
		private DataGridTableStyle _SysFunctions_OUT;

		// Token: 0x040000F0 RID: 240
		[AccessedThroughProperty("SysParams_OUT")]
		private DataGridTableStyle _SysParams_OUT;

		// Token: 0x040000F1 RID: 241
		[AccessedThroughProperty("grdRoleForUser_output")]
		private DataGrid _grdRoleForUser_output;

		// Token: 0x040000F2 RID: 242
		[AccessedThroughProperty("grdRoleForUser")]
		private DataGrid _grdRoleForUser;

		// Token: 0x040000F3 RID: 243
		[AccessedThroughProperty("DataGridBoolColumn4")]
		private DataGridBoolColumn _DataGridBoolColumn4;

		// Token: 0x040000F4 RID: 244
		[AccessedThroughProperty("DataGridTextBoxColumn9")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn9;

		// Token: 0x040000F5 RID: 245
		[AccessedThroughProperty("DataGridTextBoxColumn10")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn10;

		// Token: 0x040000F6 RID: 246
		[AccessedThroughProperty("DataGridTextBoxColumn11")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn11;

		// Token: 0x040000F7 RID: 247
		[AccessedThroughProperty("DataGridTextBoxColumn12")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn12;

		// Token: 0x040000F8 RID: 248
		[AccessedThroughProperty("DataGridTextBoxColumn13")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn13;

		// Token: 0x040000F9 RID: 249
		[AccessedThroughProperty("DataGridTextBoxColumn14")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn14;

		// Token: 0x040000FA RID: 250
		[AccessedThroughProperty("DataGridTextBoxColumn15")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn15;

		// Token: 0x040000FB RID: 251
		[AccessedThroughProperty("SysRFU")]
		private DataGridTableStyle _SysRFU;

		// Token: 0x040000FC RID: 252
		[AccessedThroughProperty("DataGridBoolColumn1")]
		private DataGridBoolColumn _DataGridBoolColumn1;

		// Token: 0x040000FD RID: 253
		[AccessedThroughProperty("DataGridTextBoxColumn16")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn16;

		// Token: 0x040000FE RID: 254
		[AccessedThroughProperty("DataGridTextBoxColumn17")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn17;

		// Token: 0x040000FF RID: 255
		[AccessedThroughProperty("DataGridTextBoxColumn18")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn18;

		// Token: 0x04000100 RID: 256
		[AccessedThroughProperty("DataGridTextBoxColumn19")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn19;

		// Token: 0x04000101 RID: 257
		[AccessedThroughProperty("DataGridTextBoxColumn20")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn20;

		// Token: 0x04000102 RID: 258
		[AccessedThroughProperty("DataGridTextBoxColumn21")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn21;

		// Token: 0x04000103 RID: 259
		[AccessedThroughProperty("DataGridTextBoxColumn22")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn22;

		// Token: 0x04000104 RID: 260
		[AccessedThroughProperty("DataGridTextBoxColumn23")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn23;

		// Token: 0x04000105 RID: 261
		[AccessedThroughProperty("cmdXMLOutput")]
		private Button _cmdXMLOutput;

		// Token: 0x04000106 RID: 262
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip _ToolTip1;

		// Token: 0x04000107 RID: 263
		[AccessedThroughProperty("lblPercent")]
		private Label _lblPercent;

		// Token: 0x04000108 RID: 264
		[AccessedThroughProperty("pgrBar")]
		private ProgressBar _pgrBar;

		// Token: 0x04000109 RID: 265
		[AccessedThroughProperty("lblStatus")]
		private Label _lblStatus;

		// Token: 0x0400010A RID: 266
		[AccessedThroughProperty("tvwDbRole")]
		private TreeView _tvwDbRole;

		// Token: 0x0400010B RID: 267
		[AccessedThroughProperty("lblDBRole")]
		private Label _lblDBRole;

		// Token: 0x0400010C RID: 268
		[AccessedThroughProperty("lblXMLRole")]
		private Label _lblXMLRole;

		// Token: 0x0400010D RID: 269
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x0400010E RID: 270
		[AccessedThroughProperty("Label1")]
		private Label _Label1;
	}
}
