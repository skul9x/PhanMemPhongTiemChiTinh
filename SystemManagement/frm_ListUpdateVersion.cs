using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using VNS.Libs;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001D RID: 29
	public partial class frm_ListUpdateVersion : Form
	{
		// Token: 0x060002F2 RID: 754 RVA: 0x0001FB70 File Offset: 0x0001DF70
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_ListUpdateVersion.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_ListUpdateVersion.__ENCList.Count == frm_ListUpdateVersion.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_ListUpdateVersion.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_ListUpdateVersion.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_ListUpdateVersion.__ENCList[num] = frm_ListUpdateVersion.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_ListUpdateVersion.__ENCList.RemoveRange(num, frm_ListUpdateVersion.__ENCList.Count - num);
						frm_ListUpdateVersion.__ENCList.Capacity = frm_ListUpdateVersion.__ENCList.Count;
					}
					frm_ListUpdateVersion.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x060002F3 RID: 755 RVA: 0x0001FC80 File Offset: 0x0001E080
		public frm_ListUpdateVersion()
		{
			base.Load += this.frm_ListUpdateVersion_Load;
			base.KeyDown += this.frm_ListUpdateVersion_KeyDown;
			frm_ListUpdateVersion.__ENCAddToList(this);
			this.InitializeComponent();
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0001FD08 File Offset: 0x0001E108
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0001FD20 File Offset: 0x0001E120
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0001FD2C File Offset: 0x0001E12C
		// (set) Token: 0x060002F8 RID: 760 RVA: 0x0001FD44 File Offset: 0x0001E144
		internal virtual ToolBar ToolBar1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ToolBar1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ToolBarButtonClickEventHandler value2 = new ToolBarButtonClickEventHandler(this.ToolBar1_ButtonClick);
				bool flag = this._ToolBar1 != null;
				if (flag)
				{
					this._ToolBar1.ButtonClick -= value2;
				}
				this._ToolBar1 = value;
				flag = (this._ToolBar1 != null);
				if (flag)
				{
					this._ToolBar1.ButtonClick += value2;
				}
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0001FDA4 File Offset: 0x0001E1A4
		// (set) Token: 0x060002FA RID: 762 RVA: 0x0001FDBC File Offset: 0x0001E1BC
		internal virtual DataGrid grdList
		{
			[DebuggerNonUserCode]
			get
			{
				return this._grdList;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				EventHandler value2 = new EventHandler(this.grdList_CurrentCellChanged);
				bool flag = this._grdList != null;
				if (flag)
				{
					this._grdList.CurrentCellChanged -= value2;
				}
				this._grdList = value;
				flag = (this._grdList != null);
				if (flag)
				{
					this._grdList.CurrentCellChanged += value2;
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0001FE1C File Offset: 0x0001E21C
		// (set) Token: 0x060002FC RID: 764 RVA: 0x0001FE34 File Offset: 0x0001E234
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

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0001FE40 File Offset: 0x0001E240
		// (set) Token: 0x060002FE RID: 766 RVA: 0x0001FE58 File Offset: 0x0001E258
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0001FE64 File Offset: 0x0001E264
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0001FE7C File Offset: 0x0001E27C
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

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0001FE88 File Offset: 0x0001E288
		// (set) Token: 0x06000302 RID: 770 RVA: 0x0001FEA0 File Offset: 0x0001E2A0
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

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0001FEAC File Offset: 0x0001E2AC
		// (set) Token: 0x06000304 RID: 772 RVA: 0x0001FEC4 File Offset: 0x0001E2C4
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

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x06000305 RID: 773 RVA: 0x0001FED0 File Offset: 0x0001E2D0
		// (set) Token: 0x06000306 RID: 774 RVA: 0x0001FEE8 File Offset: 0x0001E2E8
		internal virtual ImageList ImageList1
		{
			[DebuggerNonUserCode]
			get
			{
				return this._ImageList1;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._ImageList1 = value;
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000307 RID: 775 RVA: 0x0001FEF4 File Offset: 0x0001E2F4
		// (set) Token: 0x06000308 RID: 776 RVA: 0x0001FF0C File Offset: 0x0001E30C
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

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0001FF18 File Offset: 0x0001E318
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0001FF30 File Offset: 0x0001E330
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

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0001FF3C File Offset: 0x0001E33C
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0001FF54 File Offset: 0x0001E354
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

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0001FF60 File Offset: 0x0001E360
		// (set) Token: 0x0600030E RID: 782 RVA: 0x0001FF78 File Offset: 0x0001E378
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

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0001FF84 File Offset: 0x0001E384
		// (set) Token: 0x06000310 RID: 784 RVA: 0x0001FF9C File Offset: 0x0001E39C
		internal virtual StatusBarPanel StatusBarPanel4
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel4;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel4 = value;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000311 RID: 785 RVA: 0x0001FFA8 File Offset: 0x0001E3A8
		// (set) Token: 0x06000312 RID: 786 RVA: 0x0001FFC0 File Offset: 0x0001E3C0
		internal virtual StatusBarPanel StatusBarPanel5
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel5;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel5 = value;
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000313 RID: 787 RVA: 0x0001FFCC File Offset: 0x0001E3CC
		// (set) Token: 0x06000314 RID: 788 RVA: 0x0001FFE4 File Offset: 0x0001E3E4
		internal virtual StatusBarPanel StatusBarPanel6
		{
			[DebuggerNonUserCode]
			get
			{
				return this._StatusBarPanel6;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._StatusBarPanel6 = value;
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000315 RID: 789 RVA: 0x0001FFF0 File Offset: 0x0001E3F0
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00020008 File Offset: 0x0001E408
		internal virtual DataGridTableStyle Sys_VERSION
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Sys_VERSION;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Sys_VERSION = value;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00020014 File Offset: 0x0001E414
		// (set) Token: 0x06000318 RID: 792 RVA: 0x0002002C File Offset: 0x0001E42C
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

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00020038 File Offset: 0x0001E438
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00020050 File Offset: 0x0001E450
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

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600031B RID: 795 RVA: 0x0002005C File Offset: 0x0001E45C
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00020074 File Offset: 0x0001E474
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00020080 File Offset: 0x0001E480
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00020098 File Offset: 0x0001E498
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

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600031F RID: 799 RVA: 0x000200A4 File Offset: 0x0001E4A4
		// (set) Token: 0x06000320 RID: 800 RVA: 0x000200BC File Offset: 0x0001E4BC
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

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000321 RID: 801 RVA: 0x000200C8 File Offset: 0x0001E4C8
		// (set) Token: 0x06000322 RID: 802 RVA: 0x000200E0 File Offset: 0x0001E4E0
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

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000323 RID: 803 RVA: 0x000200EC File Offset: 0x0001E4EC
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00020104 File Offset: 0x0001E504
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

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00020110 File Offset: 0x0001E510
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00020128 File Offset: 0x0001E528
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00020134 File Offset: 0x0001E534
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0002014C File Offset: 0x0001E54C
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

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00020158 File Offset: 0x0001E558
		// (set) Token: 0x0600032A RID: 810 RVA: 0x00020170 File Offset: 0x0001E570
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

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0002017C File Offset: 0x0001E57C
		// (set) Token: 0x0600032C RID: 812 RVA: 0x00020194 File Offset: 0x0001E594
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600032D RID: 813 RVA: 0x000201A0 File Offset: 0x0001E5A0
		// (set) Token: 0x0600032E RID: 814 RVA: 0x000201B8 File Offset: 0x0001E5B8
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

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600032F RID: 815 RVA: 0x000201C4 File Offset: 0x0001E5C4
		// (set) Token: 0x06000330 RID: 816 RVA: 0x000201DC File Offset: 0x0001E5DC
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

		// Token: 0x06000332 RID: 818 RVA: 0x0002103C File Offset: 0x0001F43C
		private void frm_ListUpdateVersion_Load(object sender, EventArgs e)
		{
			frm_ListUpdateVersion.mv_DSVersion = this.LoadData();
			DataGrid grdList = this.grdList;
			grdList.TableStyles[0].MappingName = "Sys_VERSION";
			grdList.DataSource = frm_ListUpdateVersion.mv_DSVersion.Tables[0].DefaultView;
			frm_ListUpdateVersion.mv_DSVersion.Tables[0].DefaultView.AllowNew = false;
			frm_ListUpdateVersion.mv_DSVersion.Tables[0].DefaultView.AllowDelete = false;
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000210CC File Offset: 0x0001F4CC
		private DataSet LoadData()
		{
			DataSet fv_DS = new DataSet();
			SqlDataAdapter fv_DA = new SqlDataAdapter("SELECT * from Sys_VERSION ORDER BY PK_intID DESC", globalVariables.SqlConn);
			DataSet LoadData;
			try
			{
				fv_DA.Fill(fv_DS, "Sys_VERSION");
				bool flag = fv_DS == null;
				if (flag)
				{
					LoadData = new DataSet();
				}
				else
				{
					LoadData = fv_DS;
				}
			}
			catch (Exception ex)
			{
				LoadData = new DataSet();
			}
			return LoadData;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00021148 File Offset: 0x0001F548
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				this.grdList.Select(this.grdList.CurrentRowIndex);
				DataGrid grdList = this.grdList;
				DataGridCell currentCell = new DataGridCell(this.grdList.CurrentRowIndex, 0);
				grdList.CurrentCell = currentCell;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x000211B4 File Offset: 0x0001F5B4
		private void ToolBar1_ButtonClick(object sender, ToolBarButtonClickEventArgs e)
		{
			object tag = e.Button.Tag;
			bool flag = Operators.ConditionalCompareObjectEqual(tag, 0, false);
			if (flag)
			{
				this.InsertVerion();
			}
			else
			{
				flag = Operators.ConditionalCompareObjectEqual(tag, 1, false);
				if (flag)
				{
					this.UpdateVerion();
				}
				else
				{
					flag = Operators.ConditionalCompareObjectEqual(tag, 2, false);
					if (flag)
					{
						this.DeleteVersion();
					}
					else
					{
						flag = Operators.ConditionalCompareObjectEqual(tag, 3, false);
						if (!flag)
						{
							flag = Operators.ConditionalCompareObjectEqual(tag, 4, false);
							if (!flag)
							{
								flag = Operators.ConditionalCompareObjectEqual(tag, 5, false);
								if (flag)
								{
									this.Close();
								}
								else
								{
									flag = Operators.ConditionalCompareObjectEqual(tag, 6, false);
									if (flag)
									{
										this.ConfirmVersion();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0002128C File Offset: 0x0001F68C
		private void DeleteVersion()
		{
			try
			{
				bool flag = this.grdList.VisibleRowCount > 0;
				if (flag)
				{
					int VerID = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 1]);
					string sFileName = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(this.grdList[this.grdList.CurrentRowIndex, 2]));
					flag = (Operators.CompareString(sFileName.Trim(), string.Empty, false) != 0);
					if (flag)
					{
						bool flag2 = MessageBox.Show("Bạn có thực sự muốn xóa phiên bản này không?", globalModule.gv_sAnnouncement, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
						if (flag2)
						{
							bool flag3 = this.bDeleteVersion(VerID);
							if (flag3)
							{
								try
								{
									foreach (object obj in frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows)
									{
										DataRow dr = (DataRow)obj;
										bool flag4 = Operators.ConditionalCompareObjectEqual(dr["PK_intID"], VerID, false);
										if (flag4)
										{
											frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows.Remove(dr);
											break;
										}
									}
								}
								finally
								{
									IEnumerator enumerator;
									bool flag4 = enumerator is IDisposable;
									if (flag4)
									{
										(enumerator as IDisposable).Dispose();
									}
								}
								frm_ListUpdateVersion.mv_DSVersion.Tables[0].AcceptChanges();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x00021440 File Offset: 0x0001F840
		private void ConfirmVersion()
		{
			try
			{
				bool flag = this.grdList.VisibleRowCount > 0;
				if (flag)
				{
					int VerID = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 1]);
					string sFileName = globalModule.s_IsNothingOrDBNull(RuntimeHelpers.GetObjectValue(this.grdList[this.grdList.CurrentRowIndex, 2]));
					string newval = globalModule.sDBnull(RuntimeHelpers.GetObjectValue(this.grdList[this.grdList.CurrentRowIndex, 10]), "0");
					flag = (Operators.CompareString(newval, "0", false) == 0);
					byte newbyte;
					if (flag)
					{
						newbyte = 1;
					}
					else
					{
						newbyte = 0;
					}
					flag = (Operators.CompareString(sFileName.Trim(), string.Empty, false) != 0);
					if (flag)
					{
						bool flag2 = this.bupdateVersion(VerID, newbyte);
						if (flag2)
						{
							try
							{
								foreach (object obj in frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows)
								{
									DataRow dr = (DataRow)obj;
									bool flag3 = Operators.ConditionalCompareObjectEqual(dr["PK_intID"], VerID, false);
									if (flag3)
									{
										dr["bytConfirmed"] = newbyte;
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
							frm_ListUpdateVersion.mv_DSVersion.Tables[0].AcceptChanges();
						}
					}
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x00021618 File Offset: 0x0001FA18
		private void InsertVerion()
		{
			new frm_UpdateVersion
			{
				mv_intStatus = 1
			}.ShowDialog();
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0002163C File Offset: 0x0001FA3C
		private void UpdateVerion()
		{
			frm_UpdateVersion sv_oForm = new frm_UpdateVersion();
			try
			{
				bool flag = this.grdList.VisibleRowCount > 0;
				if (flag)
				{
					sv_oForm.mv_intStatus = 0;
					sv_oForm.mv_intID = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 1]);
					sv_oForm.mv_intPatch = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 7]);
					sv_oForm.mv_intRar = Conversions.ToInteger(this.grdList[this.grdList.CurrentRowIndex, 6]);
					sv_oForm.mv_sDesc = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 9]);
					sv_oForm.mv_dblCapacity = Conversions.ToDouble(this.grdList[this.grdList.CurrentRowIndex, 5]);
					sv_oForm.mv_sFileName = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 2]);
					sv_oForm.mv_sRarFileName = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 3]);
					sv_oForm.mv_sFileVersion = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 4]);
					sv_oForm.mv_sFolderName = Conversions.ToString(this.grdList[this.grdList.CurrentRowIndex, 11]);
					sv_oForm.ShowDialog();
				}
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x000217D8 File Offset: 0x0001FBD8
		public static void InsertVersion(string pv_sFileName, string pv_sRarFileName, string pv_sVersion, int pv_intRar, int pv_intPatch, int pv_dblCapacity, string pv_sDesc)
		{
			DataRow dr = frm_ListUpdateVersion.mv_DSVersion.Tables[0].NewRow();
			DataRow dataRow = dr;
			dataRow["sFileName"] = pv_sFileName;
			dataRow["sRarFileName"] = pv_sRarFileName;
			dataRow["sVersion"] = pv_sVersion;
			dataRow["intRar"] = pv_intRar;
			dataRow["intPatch"] = pv_intPatch;
			dataRow["dblCapacity"] = pv_dblCapacity;
			dataRow["sDesc"] = pv_sDesc;
			frm_ListUpdateVersion.mv_DSVersion.Tables[0].Rows.Add(dr);
			frm_ListUpdateVersion.mv_DSVersion.Tables[0].AcceptChanges();
		}

		// Token: 0x0600033B RID: 827 RVA: 0x000218A0 File Offset: 0x0001FCA0
		public bool bDeleteVersion(int _ID)
		{
			SqlCommand sv_oCmd = new SqlCommand();
			string sv_sSql = "DELETE from Sys_VERSION WHERE  PK_intID=" + Conversions.ToString(_ID);
			bool bDeleteVersion;
			try
			{
				SqlCommand sqlCommand = sv_oCmd;
				sqlCommand.Connection = globalVariables.SqlConn;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sv_sSql;
				sqlCommand.ExecuteNonQuery();
				bDeleteVersion = true;
			}
			catch (Exception ex)
			{
				bDeleteVersion = false;
			}
			return bDeleteVersion;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x00021924 File Offset: 0x0001FD24
		public bool bupdateVersion(int _ID, byte bytConfirmed)
		{
			SqlCommand sv_oCmd = new SqlCommand();
			string sv_sSql = "update  Sys_VERSION set bytConfirmed=" + Conversions.ToString(bytConfirmed) + " WHERE  PK_intID=" + Conversions.ToString(_ID);
			bool bupdateVersion;
			try
			{
				SqlCommand sqlCommand = sv_oCmd;
				sqlCommand.Connection = globalVariables.SqlConn;
				sqlCommand.CommandType = CommandType.Text;
				sqlCommand.CommandText = sv_sSql;
				sqlCommand.ExecuteNonQuery();
				bupdateVersion = true;
			}
			catch (Exception ex)
			{
				bupdateVersion = false;
			}
			return bupdateVersion;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x000219B4 File Offset: 0x0001FDB4
		private void frm_ListUpdateVersion_KeyDown(object sender, KeyEventArgs e)
		{
			Keys keyCode = e.KeyCode;
			bool flag = keyCode == Keys.F8;
			if (flag)
			{
				this.DeleteVersion();
			}
			else
			{
				flag = (keyCode == Keys.F4);
				if (flag)
				{
					this.InsertVerion();
				}
				else
				{
					flag = (keyCode == Keys.F6);
					if (flag)
					{
						this.UpdateVerion();
					}
					else
					{
						flag = (keyCode == Keys.I);
						if (flag)
						{
							bool flag2 = e.Modifiers == Keys.Control;
							if (flag2)
							{
								this.InsertVerion();
							}
						}
						else
						{
							bool flag2 = keyCode == Keys.U;
							if (flag2)
							{
								flag = (e.Modifiers == Keys.Control);
								if (flag)
								{
									this.UpdateVerion();
								}
							}
							else
							{
								flag2 = (keyCode == Keys.D);
								if (flag2)
								{
									flag = (e.Modifiers == Keys.Control);
									if (flag)
									{
										this.DeleteVersion();
									}
								}
								else
								{
									flag2 = (keyCode == Keys.Escape);
									if (flag2)
									{
										this.Close();
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x0400013A RID: 314
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x0400013B RID: 315
		public static DataSet mv_DSVersion = new DataSet();

		// Token: 0x0400013D RID: 317
		[AccessedThroughProperty("StatusBar1")]
		private StatusBar _StatusBar1;

		// Token: 0x0400013E RID: 318
		[AccessedThroughProperty("ToolBar1")]
		private ToolBar _ToolBar1;

		// Token: 0x0400013F RID: 319
		[AccessedThroughProperty("grdList")]
		private DataGrid _grdList;

		// Token: 0x04000140 RID: 320
		[AccessedThroughProperty("ToolBarButton1")]
		private ToolBarButton _ToolBarButton1;

		// Token: 0x04000141 RID: 321
		[AccessedThroughProperty("ToolBarButton2")]
		private ToolBarButton _ToolBarButton2;

		// Token: 0x04000142 RID: 322
		[AccessedThroughProperty("ToolBarButton3")]
		private ToolBarButton _ToolBarButton3;

		// Token: 0x04000143 RID: 323
		[AccessedThroughProperty("ToolBarButton4")]
		private ToolBarButton _ToolBarButton4;

		// Token: 0x04000144 RID: 324
		[AccessedThroughProperty("ToolBarButton5")]
		private ToolBarButton _ToolBarButton5;

		// Token: 0x04000145 RID: 325
		[AccessedThroughProperty("ImageList1")]
		private ImageList _ImageList1;

		// Token: 0x04000146 RID: 326
		[AccessedThroughProperty("ToolBarButton6")]
		private ToolBarButton _ToolBarButton6;

		// Token: 0x04000147 RID: 327
		[AccessedThroughProperty("StatusBarPanel1")]
		private StatusBarPanel _StatusBarPanel1;

		// Token: 0x04000148 RID: 328
		[AccessedThroughProperty("StatusBarPanel2")]
		private StatusBarPanel _StatusBarPanel2;

		// Token: 0x04000149 RID: 329
		[AccessedThroughProperty("StatusBarPanel3")]
		private StatusBarPanel _StatusBarPanel3;

		// Token: 0x0400014A RID: 330
		[AccessedThroughProperty("StatusBarPanel4")]
		private StatusBarPanel _StatusBarPanel4;

		// Token: 0x0400014B RID: 331
		[AccessedThroughProperty("StatusBarPanel5")]
		private StatusBarPanel _StatusBarPanel5;

		// Token: 0x0400014C RID: 332
		[AccessedThroughProperty("StatusBarPanel6")]
		private StatusBarPanel _StatusBarPanel6;

		// Token: 0x0400014D RID: 333
		[AccessedThroughProperty("Sys_VERSION")]
		private DataGridTableStyle _Sys_VERSION;

		// Token: 0x0400014E RID: 334
		[AccessedThroughProperty("DataGridTextBoxColumn1")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn1;

		// Token: 0x0400014F RID: 335
		[AccessedThroughProperty("DataGridTextBoxColumn2")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn2;

		// Token: 0x04000150 RID: 336
		[AccessedThroughProperty("DataGridTextBoxColumn3")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn3;

		// Token: 0x04000151 RID: 337
		[AccessedThroughProperty("DataGridTextBoxColumn4")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn4;

		// Token: 0x04000152 RID: 338
		[AccessedThroughProperty("DataGridTextBoxColumn5")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn5;

		// Token: 0x04000153 RID: 339
		[AccessedThroughProperty("DataGridTextBoxColumn6")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn6;

		// Token: 0x04000154 RID: 340
		[AccessedThroughProperty("DataGridTextBoxColumn7")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn7;

		// Token: 0x04000155 RID: 341
		[AccessedThroughProperty("DataGridTextBoxColumn8")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn8;

		// Token: 0x04000156 RID: 342
		[AccessedThroughProperty("DataGridTextBoxColumn9")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn9;

		// Token: 0x04000157 RID: 343
		[AccessedThroughProperty("ToolBarButton7")]
		private ToolBarButton _ToolBarButton7;

		// Token: 0x04000158 RID: 344
		[AccessedThroughProperty("DataGridTextBoxColumn11")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn11;

		// Token: 0x04000159 RID: 345
		[AccessedThroughProperty("DataGridTextBoxColumn12")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn12;

		// Token: 0x0400015A RID: 346
		[AccessedThroughProperty("DataGridTextBoxColumn10")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn10;
	}
}
