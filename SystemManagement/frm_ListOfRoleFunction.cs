using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Resources;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace VietBaIT.HISLink.SystemManagement
{
	// Token: 0x0200001C RID: 28
	public partial class frm_ListOfRoleFunction : Form
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0001F1B0 File Offset: 0x0001D5B0
		[DebuggerNonUserCode]
		private static void __ENCAddToList(object value)
		{
			List<WeakReference> _ENCList = frm_ListOfRoleFunction.__ENCList;
			bool flag = false;
			checked
			{
				try
				{
					Monitor.Enter(_ENCList, ref flag);
					bool flag2 = frm_ListOfRoleFunction.__ENCList.Count == frm_ListOfRoleFunction.__ENCList.Capacity;
					if (flag2)
					{
						int num = 0;
						int num2 = 0;
						int num3 = frm_ListOfRoleFunction.__ENCList.Count - 1;
						int num4 = num2;
						for (;;)
						{
							int num5 = num4;
							int num6 = num3;
							if (num5 > num6)
							{
								break;
							}
							WeakReference weakReference = frm_ListOfRoleFunction.__ENCList[num4];
							flag2 = weakReference.IsAlive;
							if (flag2)
							{
								bool flag3 = num4 != num;
								if (flag3)
								{
									frm_ListOfRoleFunction.__ENCList[num] = frm_ListOfRoleFunction.__ENCList[num4];
								}
								num++;
							}
							num4++;
						}
						frm_ListOfRoleFunction.__ENCList.RemoveRange(num, frm_ListOfRoleFunction.__ENCList.Count - num);
						frm_ListOfRoleFunction.__ENCList.Capacity = frm_ListOfRoleFunction.__ENCList.Count;
					}
					frm_ListOfRoleFunction.__ENCList.Add(new WeakReference(RuntimeHelpers.GetObjectValue(value)));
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

		// Token: 0x060002DA RID: 730 RVA: 0x0001F2C0 File Offset: 0x0001D6C0
		public frm_ListOfRoleFunction()
		{
			base.Load += this.frm_ListOfRoleFunction_Load;
			base.KeyDown += this.frm_ListOfRoleFunction_KeyDown;
			frm_ListOfRoleFunction.__ENCAddToList(this);
			this.DV = new DataView();
			this.InitializeComponent();
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0001F354 File Offset: 0x0001D754
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0001F36C File Offset: 0x0001D76C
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

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0001F3CC File Offset: 0x0001D7CC
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0001F3E4 File Offset: 0x0001D7E4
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

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0001F3F0 File Offset: 0x0001D7F0
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x0001F408 File Offset: 0x0001D808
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

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0001F468 File Offset: 0x0001D868
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0001F480 File Offset: 0x0001D880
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

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x0001F48C File Offset: 0x0001D88C
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x0001F4A4 File Offset: 0x0001D8A4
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

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0001F4B0 File Offset: 0x0001D8B0
		// (set) Token: 0x060002E7 RID: 743 RVA: 0x0001F4C8 File Offset: 0x0001D8C8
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

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0001F4D4 File Offset: 0x0001D8D4
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0001F4EC File Offset: 0x0001D8EC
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

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0001F4F8 File Offset: 0x0001D8F8
		// (set) Token: 0x060002EB RID: 747 RVA: 0x0001F510 File Offset: 0x0001D910
		internal virtual DataGridTableStyle Sys_ROLES
		{
			[DebuggerNonUserCode]
			get
			{
				return this._Sys_ROLES;
			}
			[DebuggerNonUserCode]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				this._Sys_ROLES = value;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0001FA38 File Offset: 0x0001DE38
		private void cmdClose_Click(object sender, EventArgs e)
		{
			this.Close();
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0001FA44 File Offset: 0x0001DE44
		private void frm_ListOfRoleFunction_Load(object sender, EventArgs e)
		{
			try
			{
				DataGrid grdList = this.grdList;
				grdList.TableStyles[0].MappingName = this.DV.Table.TableName;
				grdList.DataSource = this.DV;
				this.DV.AllowDelete = false;
				this.DV.AllowNew = false;
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002EF RID: 751 RVA: 0x0001FAC8 File Offset: 0x0001DEC8
		private void grdList_CurrentCellChanged(object sender, EventArgs e)
		{
			try
			{
				DataGrid grdList = this.grdList;
				DataGridCell currentCell = new DataGridCell(this.grdList.CurrentRowIndex, 0);
				grdList.CurrentCell = currentCell;
				this.grdList.Select(this.grdList.CurrentRowIndex);
			}
			catch (Exception ex)
			{
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0001FB34 File Offset: 0x0001DF34
		private void frm_ListOfRoleFunction_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag = e.KeyCode == Keys.Escape;
			if (flag)
			{
				this.Close();
			}
		}

		// Token: 0x0400012F RID: 303
		private static List<WeakReference> __ENCList = new List<WeakReference>();

		// Token: 0x04000130 RID: 304
		public DataView DV;

		// Token: 0x04000132 RID: 306
		[AccessedThroughProperty("grdList")]
		private DataGrid _grdList;

		// Token: 0x04000133 RID: 307
		[AccessedThroughProperty("GroupBox1")]
		private GroupBox _GroupBox1;

		// Token: 0x04000134 RID: 308
		[AccessedThroughProperty("cmdClose")]
		private Button _cmdClose;

		// Token: 0x04000135 RID: 309
		[AccessedThroughProperty("DataGridTextBoxColumn1")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn1;

		// Token: 0x04000136 RID: 310
		[AccessedThroughProperty("DataGridTextBoxColumn2")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn2;

		// Token: 0x04000137 RID: 311
		[AccessedThroughProperty("DataGridTextBoxColumn3")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn3;

		// Token: 0x04000138 RID: 312
		[AccessedThroughProperty("DataGridTextBoxColumn4")]
		private DataGridTextBoxColumn _DataGridTextBoxColumn4;

		// Token: 0x04000139 RID: 313
		[AccessedThroughProperty("Sys_ROLES")]
		private DataGridTableStyle _Sys_ROLES;
	}
}
