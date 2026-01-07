using System;
using System.Collections;
using System.Collections.Generic;

namespace Janus.Data
{
	// Token: 0x02000048 RID: 72
	public class JanusGroupRow : JanusRow
	{
		// Token: 0x06000617 RID: 1559 RVA: 0x00012F32 File Offset: 0x00011F32
		internal JanusGroupRow(object originalValue, object groupValue)
		{
			this.b = originalValue;
			this.a = groupValue;
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00012F48 File Offset: 0x00011F48
		protected override bool CheckedDependsOnChild()
		{
			return true;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x00012F4B File Offset: 0x00011F4B
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x00012F85 File Offset: 0x00011F85
		public string GroupText
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.a is IJanusCustomGroupRow)
				{
					return ((IJanusCustomGroupRow)this.a).GroupCaption;
				}
				return string.Concat(this.a);
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x00012F8E File Offset: 0x00011F8E
		public object OriginalGroupValue
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x00012F96 File Offset: 0x00011F96
		public object GroupValue
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600061D RID: 1565 RVA: 0x00012F9E File Offset: 0x00011F9E
		protected override object GetRowKey()
		{
			if (this.a == null)
			{
				return DBNull.Value;
			}
			if (this.a && this.a is string)
			{
				return ((string)this.a).ToUpper();
			}
			return this.a;
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x00012FDA File Offset: 0x00011FDA
		public override JanusGroupBase Group
		{
			get
			{
				if (base.ParentCollection != null)
				{
					return base.ParentCollection.Group;
				}
				return null;
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x00012FF4 File Offset: 0x00011FF4
		protected override int CompareRowValue(object o)
		{
			int num = JNSA.a(this.DataSourceManager.CurrentCulture, this.a, o, null, true, false);
			if (((IJanusGroup)this.Group).SortOrder == SortOrder.Descending)
			{
				num = -num;
			}
			return num;
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001302E File Offset: 0x0001202E
		protected override void OnChildRowDisposed(JanusRow row)
		{
			if (base.Rows.Count != 0)
			{
				base.a();
				return;
			}
			if (this.a is JanusCustomGroupRowBase)
			{
				base.a();
				return;
			}
			base.DeleteRowFromCollection();
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x00013060 File Offset: 0x00012060
		protected override int CompareTo(JanusRow row)
		{
			IJanusGroup group = this.Group;
			if (group == null)
			{
				return 1;
			}
			if (group.CustomGroup != null && group.CustomGroup.CustomGroupType == CustomGroupType.ConditionalGroupRows)
			{
				IComparable comparable = this.a as IComparable;
				int num = comparable.CompareTo(((JanusGroupRow)row).a);
				if (group.SortOrder == SortOrder.Descending)
				{
					num = -num;
				}
				return num;
			}
			JanusGroupRow janusGroupRow = (JanusGroupRow)row;
			IComparer a_ = this.Group.a();
			int num2 = JNSA.a(this.DataSourceManager.CurrentCulture, this.a, janusGroupRow.a, a_, true, false);
			if (group.SortOrder == SortOrder.Descending)
			{
				num2 = -num2;
			}
			return num2;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x00013103 File Offset: 0x00012103
		public override bool CanHaveChildren()
		{
			return true;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x00013108 File Offset: 0x00012108
		protected override JanusRowCollection CreateChildRows()
		{
			int index = this.Group.Index;
			JanusRowCollection janusRowCollection;
			if (index < base.a().Groups.Count - 1)
			{
				IJanusCustomGroup customGroup = base.a().Groups[index + 1].CustomGroup;
				if (customGroup == null || customGroup.CustomGroupType == CustomGroupType.CompositeColumns)
				{
					janusRowCollection = new JanusRowCollection(this, RowCollectionType.GroupRows);
				}
				else
				{
					janusRowCollection = new JanusRowCollection(this, RowCollectionType.CustomGroupRows);
				}
				janusRowCollection.Group = (JanusGroupBase)base.a().Groups[index + 1];
			}
			else
			{
				janusRowCollection = new JanusRowCollection(this, RowCollectionType.DataRows);
			}
			return janusRowCollection;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x00013198 File Offset: 0x00012198
		protected override bool ShouldContainRow(JanusRow row)
		{
			JanusDataRow janusDataRow = row as JanusDataRow;
			if (janusDataRow != null)
			{
				IJanusGroup group = this.Group;
				if (this.a is IJanusCustomGroupRow)
				{
					return false;
				}
				JanusTableBase a_ = this.Group.a();
				IList list = janusDataRow.DataHolder.a(a_, this.Group.Index == 0, false);
				foreach (object obj in list)
				{
					DataHolderRow a_2 = (DataHolderRow)obj;
					object a_3 = this.Group.b(a_2);
					if (JNSA.a(this.DataSourceManager.CurrentCulture, a_3, this.a, ((JanusGroupBase)group).a(), true, false) == 0)
					{
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00013278 File Offset: 0x00012278
		public override void ExpandGroups(JanusGroupBase group)
		{
			base.Expanded = true;
			if (group != this.Group)
			{
				base.ExpandGroups(group);
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x00013291 File Offset: 0x00012291
		public JanusTotalRow TotalRow
		{
			get
			{
				if (this.Table != null && this.Table.a() != GroupTotals.Never)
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

		// Token: 0x06000627 RID: 1575 RVA: 0x000132C8 File Offset: 0x000122C8
		protected override void OnEvaluateVisibility()
		{
			if (!this.b)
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
			}
			base.Visible = false;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001333C File Offset: 0x0001233C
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
				}
			}
			if (!base.IsLoading() && row != this && row != this.a)
			{
				this.a();
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001339B File Offset: 0x0001239B
		private new void a()
		{
			if (this.a != null)
			{
				this.a.a(this.a, RowChangeType.Change);
			}
			base.a(this, RowChangeType.TotalChanged);
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x000133C0 File Offset: 0x000123C0
		protected override JanusRow[] GetPostListRows()
		{
			if (this.TotalRow != null)
			{
				return new JanusRow[]
				{
					this.TotalRow
				};
			}
			return null;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x000133E8 File Offset: 0x000123E8
		public override void FillList(List<JanusRow> list, bool childRowsOnly)
		{
			base.FillList(list, childRowsOnly);
			if (base.Visible && !base.Expanded)
			{
				GroupTotals groupTotals = this.Table.a();
				if (groupTotals == GroupTotals.Always)
				{
					this.TotalRow.FillList(list, false);
				}
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001342A File Offset: 0x0001242A
		protected override void CollapseGroupRowsCore(JanusGroupBase group)
		{
			if (group == null || group == this.Group)
			{
				base.CollapseGroupRowsCore(null);
				base.Expanded = false;
				return;
			}
			base.CollapseGroupRowsCore(group);
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001344E File Offset: 0x0001244E
		protected override void ExpandGroupRowsCore(JanusGroupBase group)
		{
			if (group == this.Group)
			{
				base.Expanded = true;
				return;
			}
			if (group == null)
			{
				base.Expanded = true;
			}
			base.ExpandGroupRowsCore(group);
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x00013474 File Offset: 0x00012474
		protected override void LoadTreeCacheRowsCore(DataSourceManager manager, JanusRowCache cacheRow, object[] dataRowReferences)
		{
			base.LoadTreeCacheRowsCore(manager, cacheRow, dataRowReferences);
			IJanusGroup group = this.Group;
			if (group != null && group.CustomGroup != null && group.CustomGroup.CustomGroupType == CustomGroupType.ConditionalGroupRows)
			{
				if (cacheRow.a(0) is int)
				{
					int num = (int)cacheRow.a(0);
					if (num >= 0 && num < group.CustomGroup.GroupRows.Count)
					{
						IJanusCustomGroupRow janusCustomGroupRow = group.CustomGroup.GroupRows[num];
						this.a = janusCustomGroupRow;
						this.b = janusCustomGroupRow;
						this.a = janusCustomGroupRow.GroupCaption;
						return;
					}
					if (num == -1)
					{
						IJanusCustomGroupRow janusCustomGroupRow = JanusCustomGroupRowBase.a(null);
						janusCustomGroupRow.ShowRemainingRows = true;
						janusCustomGroupRow.ShowWhenEmpty = false;
						this.a = janusCustomGroupRow;
						this.b = janusCustomGroupRow;
						this.a = global::a.a("");
						return;
					}
				}
			}
			else
			{
				this.a = cacheRow.a(0);
				this.b = cacheRow.a(1);
				this.a = (string)cacheRow.a(2);
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0001357A File Offset: 0x0001257A
		protected override bool IsTreeRow
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0001357D File Offset: 0x0001257D
		protected override bool LoadIsChecked
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0400017C RID: 380
		internal new bool a;

		// Token: 0x0400017D RID: 381
		private new object a;

		// Token: 0x0400017E RID: 382
		private new object b;

		// Token: 0x0400017F RID: 383
		private new string a;

		// Token: 0x04000180 RID: 384
		private new JanusTotalRow a;

		// Token: 0x04000181 RID: 385
		internal new bool b;
	}
}
