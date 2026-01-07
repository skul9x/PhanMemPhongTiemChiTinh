using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200001E RID: 30
	public class JanusTableRow : JanusRow
	{
		// Token: 0x0600029F RID: 671 RVA: 0x0000A0E3 File Offset: 0x000090E3
		internal JanusTableRow(JanusTableBase table, bool preventGroups)
		{
			this.b = preventGroups;
			this.a = new JanusNewDataRow(this);
			this.a = table;
			if (this.a.a())
			{
				base.Expanded = false;
			}
			base.a(true);
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000A120 File Offset: 0x00009120
		protected override bool DefaultExpandedValue
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000A123 File Offset: 0x00009123
		public override JanusTableBase Table
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000A12B File Offset: 0x0000912B
		public override bool CanHaveChildren()
		{
			return true;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000A130 File Offset: 0x00009130
		protected override JanusRowCollection CreateChildRows()
		{
			JanusRowCollection janusRowCollection;
			if (this.Table.k() && this.ParentRow != null && this.ParentRow.Table == this.Table)
			{
				janusRowCollection = new JanusRowCollection(this, RowCollectionType.DataRows);
			}
			else if (!this.b && base.a().Groups.Count > 0)
			{
				if (base.a().Groups[0].CustomGroup == null || base.a().Groups[0].CustomGroup.CustomGroupType == CustomGroupType.CompositeColumns)
				{
					janusRowCollection = new JanusRowCollection(this, RowCollectionType.GroupRows);
				}
				else
				{
					janusRowCollection = new JanusRowCollection(this, RowCollectionType.CustomGroupRows);
				}
				janusRowCollection.Group = (JanusGroupBase)base.a().Groups[0];
			}
			else
			{
				janusRowCollection = new JanusRowCollection(this, RowCollectionType.DataRows);
			}
			return janusRowCollection;
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002A4 RID: 676 RVA: 0x0000A1FC File Offset: 0x000091FC
		protected virtual TableListHolderRow BaseList
		{
			get
			{
				if (this.ParentRow is JanusDataRow)
				{
					JanusDataRow janusDataRow = (JanusDataRow)this.ParentRow;
					return janusDataRow.DataHolder.a(this.a);
				}
				return null;
			}
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000A235 File Offset: 0x00009235
		internal new TableListHolderRow a()
		{
			return this.a;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000A240 File Offset: 0x00009240
		protected override void RetrieveChildRows()
		{
			this.a = this.BaseList;
			JanusRowCollection rows = base.Rows;
			if (this.a != null && rows != null)
			{
				rows.b();
				foreach (object obj in ((IEnumerable)this.a.Rows))
				{
					DataHolderRow a_ = (DataHolderRow)obj;
					rows.a(a_);
				}
				rows.c();
				this.a = false;
				base.a();
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000A2D8 File Offset: 0x000092D8
		protected override int CompareTo(JanusRow row)
		{
			JanusTableRow janusTableRow = row as JanusTableRow;
			if (janusTableRow != null)
			{
				return this.a.Index.CompareTo(janusTableRow.a.Index);
			}
			return -1;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000A30F File Offset: 0x0000930F
		public override bool IsVirtualRow()
		{
			return true;
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000A312 File Offset: 0x00009312
		public JanusNewDataRow NewRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002AA RID: 682 RVA: 0x0000A31A File Offset: 0x0000931A
		public JanusTotalRow TotalRow
		{
			get
			{
				if (this.Table.b())
				{
					if (this.a == null)
					{
						this.a = new JanusTotalRow(this);
					}
					return this.a;
				}
				return null;
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000A345 File Offset: 0x00009345
		protected override void RefreshGroupsCore(JanusTableBase table)
		{
			if (table == this.a)
			{
				base.RefreshChildRows();
				return;
			}
			base.RefreshGroupsCore(table);
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000A360 File Offset: 0x00009360
		public override JanusNewRowPosition NewRowPosition
		{
			get
			{
				if (!this.Table.c())
				{
					return JanusNewRowPosition.None;
				}
				NewRowPosition newRowPosition = this.Table.a();
				if (newRowPosition == Janus.Data.NewRowPosition.BottomRow)
				{
					return JanusNewRowPosition.Bottom;
				}
				return JanusNewRowPosition.Top;
			}
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000A38F File Offset: 0x0000938F
		internal void a(JanusNewDataRow A_1)
		{
			if (this.DataSourceManager != null)
			{
				this.DataSourceManager.a(A_1, this.a);
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000A3AB File Offset: 0x000093AB
		internal void b(JanusNewDataRow A_1)
		{
			this.a(A_1, -1);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000A3B8 File Offset: 0x000093B8
		internal int a(JanusNewDataRow A_1, int A_2)
		{
			int result = -1;
			if (this.a == null)
			{
				JanusDataRow janusDataRow = this.ParentRow as JanusDataRow;
				if (janusDataRow != null)
				{
					DataHolderRow dataHolder = janusDataRow.DataHolder;
					if (dataHolder != null)
					{
						TableListHolderRow tableListHolderRow = dataHolder.a(this.Table);
						result = tableListHolderRow.a(A_1, A_2);
					}
				}
			}
			else
			{
				result = this.a.a(A_1, A_2);
			}
			this.a = new JanusNewDataRow(this);
			this.b = null;
			base.a(this, RowChangeType.ChildRowReset);
			return result;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000A42C File Offset: 0x0000942C
		internal new JanusRow a(int A_1)
		{
			JanusNewDataRow newRow = this.NewRow;
			newRow.BeginEdit();
			object obj = newRow.a;
			newRow.a(A_1);
			JanusRow[] array = this.DataSourceManager.RootRow.a(this.Table, false, true, true);
			if (array != null)
			{
				foreach (JanusRow janusRow in array)
				{
					if (janusRow.DataRow == obj)
					{
						return janusRow;
					}
				}
			}
			return null;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000A4A0 File Offset: 0x000094A0
		internal void c(JanusNewDataRow A_1)
		{
			this.a.b(A_1);
			this.a = new JanusNewDataRow(this);
			this.b = null;
			base.a(this, RowChangeType.ChildRowReset);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000A4C9 File Offset: 0x000094C9
		internal new void a()
		{
			if (this.NewRowPosition == JanusNewRowPosition.Bottom)
			{
				this.b = new JanusNewDataRow(this);
				base.a(this.b, RowChangeType.Add);
			}
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000A4ED File Offset: 0x000094ED
		protected override object GetRowKey()
		{
			return this.a;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000A4F5 File Offset: 0x000094F5
		public override void ExpandDataRows(JanusTableBase table)
		{
			base.ExpandDataRows(table);
			if (this.Table != null && this.Table.k())
			{
				this.a = false;
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000A51C File Offset: 0x0000951C
		protected override void OnRowChange(JanusRow row, RowChangeType change)
		{
			base.OnRowChange(row, change);
			if (row.ParentRow == this)
			{
				switch (change)
				{
				case RowChangeType.Delete:
				case RowChangeType.Add:
				case RowChangeType.ChildRowReset:
				case RowChangeType.VisibleChanged:
					base.a();
					break;
				case RowChangeType.ExpandedChanged:
					if (this.Table != null && this.Table.k())
					{
						this.a = false;
					}
					break;
				}
			}
			if (row is JanusDataRow)
			{
				switch (change)
				{
				case RowChangeType.Delete:
				case RowChangeType.Add:
				case RowChangeType.Move:
				case RowChangeType.ChildRowReset:
				case RowChangeType.VisibleChanged:
					this.a = false;
					break;
				}
			}
			if (change != RowChangeType.ExpandedChanged && !base.IsLoading() && row != this && row != this.a)
			{
				this.b();
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000A5D0 File Offset: 0x000095D0
		protected override void OnEvaluateVisibility()
		{
			if (base.a().ParentTable != null && (this.Table.f() || this.ChildrenLoaded))
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					if (janusRow.Visible)
					{
						base.Visible = true;
						return;
					}
				}
				if (this.NewRowPosition == JanusNewRowPosition.None)
				{
					base.Visible = false;
					return;
				}
				base.Visible = true;
			}
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000A66C File Offset: 0x0000966C
		private void b()
		{
			if (this.a != null)
			{
				this.a.a(this.a, RowChangeType.Change);
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000A688 File Offset: 0x00009688
		internal override void RefreshSort(JanusTableBase table)
		{
			if (table == this.a)
			{
				this.a = false;
			}
			base.RefreshSort(table);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000A6A4 File Offset: 0x000096A4
		internal new void a(bool A_1)
		{
			if (this.Table != null && this.Table.k() && this.ParentRow != null && this.ParentRow.Table == this.Table)
			{
				JanusRow parentRow = this.ParentRow;
				while (parentRow != null && !(parentRow is JanusTableRow))
				{
					parentRow = parentRow.ParentRow;
				}
				if (parentRow != null)
				{
					((JanusTableRow)parentRow).a(A_1);
					return;
				}
			}
			if (!this.a || A_1)
			{
				JanusRow[] loadedDataRows = base.GetLoadedDataRows(this.Table);
				for (int i = 0; i < loadedDataRows.Length; i++)
				{
					((JanusDataRow)loadedDataRows[i]).a(i);
				}
				this.a = loadedDataRows.Length;
				this.a = true;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000A750 File Offset: 0x00009750
		public int RecordCount
		{
			get
			{
				this.a(false);
				return this.a;
			}
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000A760 File Offset: 0x00009760
		protected override JanusRow[] GetPreListRows()
		{
			if (this.Table.k() && this.ParentRow != null)
			{
				return null;
			}
			if (this.NewRowPosition == JanusNewRowPosition.Top && this.NewRow != null)
			{
				return new JanusRow[]
				{
					this.NewRow
				};
			}
			return null;
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000A7A8 File Offset: 0x000097A8
		protected override JanusRow[] GetPostListRows()
		{
			if (this.Table.k() && this.ParentRow != null)
			{
				return null;
			}
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			int num = 0;
			if (this.NewRowPosition == JanusNewRowPosition.Bottom && this.NewRow != null && base.a().Groups.Count == 0)
			{
				flag = true;
				num++;
				if (this.b != null)
				{
					num++;
					flag2 = true;
				}
			}
			if (this.TotalRow != null && (this.Table != this.DataSourceManager.RootTable || this.DataSourceManager.a()) && (this.Table == this.DataSourceManager.RootTable || base.Rows.Count != 0))
			{
				num++;
				flag3 = true;
			}
			if (num == 0)
			{
				return null;
			}
			JanusRow[] array = new JanusRow[num];
			int num2 = 0;
			if (flag)
			{
				array[num2] = this.NewRow;
				num2++;
			}
			if (flag2)
			{
				array[num2] = this.b;
				num2++;
			}
			if (flag3)
			{
				array[num2] = this.TotalRow;
				num2++;
			}
			return array;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000A8A7 File Offset: 0x000098A7
		protected override bool CheckedDependsOnChild()
		{
			return true;
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000A8AC File Offset: 0x000098AC
		internal new int a()
		{
			JanusRow janusRow = this;
			int num = -1;
			while (janusRow != null)
			{
				if (janusRow is JanusTableRow && janusRow.Table == this.Table)
				{
					num++;
				}
				janusRow = janusRow.ParentRow;
			}
			return num;
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000A8E4 File Offset: 0x000098E4
		protected override void LoadTreeCacheRowsCore(DataSourceManager manager, JanusRowCache cacheRow, object[] dataRowReferences)
		{
			int num = cacheRow.c();
			if (num >= 0)
			{
				this.a = (TableListHolderRow)dataRowReferences[num];
			}
			base.LoadTreeCacheRowsCore(manager, cacheRow, dataRowReferences);
			this.a = false;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000A91A File Offset: 0x0000991A
		protected override bool IsTreeRow
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000A91D File Offset: 0x0000991D
		protected override bool LoadIsChecked
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000076 RID: 118
		private new bool a;

		// Token: 0x04000077 RID: 119
		private new JanusNewDataRow a;

		// Token: 0x04000078 RID: 120
		private new JanusTotalRow a;

		// Token: 0x04000079 RID: 121
		private new JanusTableBase a;

		// Token: 0x0400007A RID: 122
		internal new bool b;

		// Token: 0x0400007B RID: 123
		private new TableListHolderRow a;

		// Token: 0x0400007C RID: 124
		private new JanusNewDataRow b;

		// Token: 0x0400007D RID: 125
		private new int a;
	}
}
