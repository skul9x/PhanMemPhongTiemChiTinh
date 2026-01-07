using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x0200001C RID: 28
	public class JanusDataRow : JanusRow
	{
		// Token: 0x06000265 RID: 613 RVA: 0x00009433 File Offset: 0x00008433
		internal JanusDataRow(DataHolderRow dataHolder)
		{
			base.a(true);
			this.a = dataHolder;
			this.a.a(this);
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000266 RID: 614 RVA: 0x0000945C File Offset: 0x0000845C
		public override bool ChildrenLoaded
		{
			get
			{
				return this.a != null && this.a.ChildrenLoaded;
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00009473 File Offset: 0x00008473
		protected override object GetValueOfFieldCore(JanusFieldBase field, string dataMember)
		{
			if (this.a != null)
			{
				return this.a.a(field, dataMember);
			}
			if (field != null)
			{
				return field.a(this.DataRow);
			}
			return null;
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000949C File Offset: 0x0000849C
		protected override void GetDistinctValuesCore(IJanusField field, IJanusValueItemCollection valueList)
		{
			if (field.Table == base.a())
			{
				JanusFieldBase janusFieldBase = (JanusFieldBase)field;
				object obj = janusFieldBase.a(this);
				if (!JNSA.c(obj) && !valueList.Contains(obj))
				{
					valueList.Add(obj, janusFieldBase.a(this));
				}
			}
			base.GetDistinctValuesCore(field, valueList);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000269 RID: 617 RVA: 0x000094EE File Offset: 0x000084EE
		public override object DataRow
		{
			get
			{
				if (this.a != null)
				{
					return this.a.DataRow;
				}
				return null;
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009505 File Offset: 0x00008505
		protected override void OnDisposed()
		{
			base.OnDisposed();
			if (this.a != null)
			{
				this.a.b(this);
				this.a = null;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00009528 File Offset: 0x00008528
		public DataHolderRow DataHolder
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00009530 File Offset: 0x00008530
		public override bool CanHaveChildren()
		{
			return base.a() != null && base.a().HasChildTables;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00009547 File Offset: 0x00008547
		protected override JanusRowCollection CreateChildRows()
		{
			return new JanusRowCollection(this, RowCollectionType.TableRows);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00009550 File Offset: 0x00008550
		protected override void RetrieveChildRows()
		{
			if (this.a != null)
			{
				base.Rows.b();
				foreach (object obj in ((IEnumerable)this.a.Rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					if (janusRow.Table != this.Table || this.Table.l())
					{
						JanusTableRow janusTableRow = new JanusTableRow(janusRow.Table, false);
						janusTableRow.IsCheckedCore = this.IsCheckedCore;
						base.Rows.Add(janusTableRow);
						base.Rows.a(janusTableRow);
					}
				}
				base.Rows.c();
			}
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00009618 File Offset: 0x00008618
		internal new void a()
		{
			base.DeleteRowFromCollection();
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00009620 File Offset: 0x00008620
		internal void b()
		{
			for (JanusRow parentRow = this.ParentRow; parentRow != null; parentRow = parentRow.ParentRow)
			{
				if (!parentRow.a(this))
				{
					this.a();
					return;
				}
			}
			base.a(this, RowChangeType.Change);
			if (base.ParentCollection != null)
			{
				base.ParentCollection.c(this);
			}
			if (this.Table != null && this.Table.d())
			{
				base.a();
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00009687 File Offset: 0x00008687
		internal void c()
		{
			this.a = null;
			this.a = false;
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00009697 File Offset: 0x00008697
		public override JanusTableBase Table
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Table;
				}
				return base.Table;
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x000096B4 File Offset: 0x000086B4
		internal new void a(bool A_1)
		{
			if (this.a != null && this.a)
			{
				return;
			}
			IJanusTable janusTable = base.a();
			if (janusTable != null && janusTable.SortFields.Count > 0)
			{
				bool flag = false;
				foreach (object obj in janusTable.SortFields)
				{
					IJanusSortField janusSortField = (IJanusSortField)obj;
					if (janusSortField.Field.CompareTarget == CompareTarget.Text || janusSortField.Field.BoundMode == ColumnBoundMode.UnboundFetch)
					{
						flag = true;
						break;
					}
				}
				if (flag && this.DataSourceManager != null)
				{
					this.DataSourceManager.c(this);
				}
				this.a = new object[janusTable.SortFields.Count];
				for (int i = 0; i < janusTable.SortFields.Count; i++)
				{
					IJanusSortField janusSortField2 = janusTable.SortFields[i];
					JanusFieldBase janusFieldBase = (JanusFieldBase)janusSortField2.Field;
					this.a[i] = janusFieldBase.b(this);
				}
				if (flag && this.DataSourceManager != null)
				{
					this.DataSourceManager.d(this);
				}
			}
			this.a = A_1;
		}

		// Token: 0x06000274 RID: 628 RVA: 0x000097EC File Offset: 0x000087EC
		protected override int CompareTo(JanusRow row)
		{
			JanusDataRow janusDataRow = (JanusDataRow)row;
			this.a(false);
			janusDataRow.a(false);
			IJanusTable janusTable = base.a();
			int num = 0;
			if (janusTable != null)
			{
				for (int i = 0; i < janusTable.SortFields.Count; i++)
				{
					JanusSortFieldBase janusSortFieldBase = (JanusSortFieldBase)janusTable.SortFields[i];
					num = janusSortFieldBase.a(this.a[i], janusDataRow.a[i]);
					if (num != 0)
					{
						return num;
					}
				}
				int j = 0;
				while (j < janusTable.Groups.Count)
				{
					IJanusGroup janusGroup = janusTable.Groups[j];
					if (janusGroup.Field != null && janusGroup.Field.DataTypeCode == TypeCode.DateTime)
					{
						JanusFieldBase janusFieldBase = (JanusFieldBase)janusGroup.Field;
						object a_ = janusFieldBase.a(this);
						object a_2 = janusFieldBase.a(row);
						num = JNSA.a(null, a_, a_2, null, true, false);
						if (janusGroup.SortOrder == SortOrder.Descending)
						{
							num = -num;
						}
						if (num != 0)
						{
							return num;
						}
						break;
					}
					else
					{
						j++;
					}
				}
			}
			if (this.a.Table != null && this.a.Table.k())
			{
				ArrayList arrayList = this.a.a();
				ArrayList arrayList2 = janusDataRow.DataHolder.a();
				int count = arrayList.Count;
				if (count > arrayList2.Count)
				{
					count = arrayList2.Count;
				}
				for (int k = 0; k < count; k++)
				{
					num = ((IComparable)arrayList[k]).CompareTo(arrayList2[k]);
					if (num != 0)
					{
						break;
					}
				}
				if (num == 0)
				{
					num = arrayList.Count.CompareTo(arrayList2.Count);
				}
			}
			else
			{
				num = this.Table.a(this, row as JanusDataRow);
			}
			return num;
		}

		// Token: 0x06000275 RID: 629 RVA: 0x000099A8 File Offset: 0x000089A8
		protected override int CompareRowValue(object o)
		{
			int value = (int)o;
			return this.a.DataRowIndex.CompareTo(value);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x000099D0 File Offset: 0x000089D0
		protected override object GetRowKey()
		{
			return this.a.a();
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000277 RID: 631 RVA: 0x000099EA File Offset: 0x000089EA
		public int DataRowIndex
		{
			get
			{
				return this.a.DataRowIndex;
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x000099F7 File Offset: 0x000089F7
		public override object GetValue(string dataMember)
		{
			return this.DataHolder.GetValue(dataMember);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00009A05 File Offset: 0x00008A05
		public override object GetValue(JanusFieldBase field)
		{
			return this.DataHolder.GetValue(field);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00009A13 File Offset: 0x00008A13
		public override void SetValue(JanusFieldBase field, string dataMember, object newValue)
		{
			this.DataHolder.SetValue(field, dataMember, newValue);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00009A23 File Offset: 0x00008A23
		public override void SetValue(JanusFieldBase field, object newValue)
		{
			this.DataHolder.SetValue(field, newValue);
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600027C RID: 636 RVA: 0x00009A32 File Offset: 0x00008A32
		protected override bool IsTreeRow
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00009A35 File Offset: 0x00008A35
		public override void BeginEdit()
		{
			if (this.a != null)
			{
				this.a.BeginEdit();
			}
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00009A4A File Offset: 0x00008A4A
		public override void EndEdit()
		{
			if (this.a != null)
			{
				this.a.EndEdit();
			}
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00009A5F File Offset: 0x00008A5F
		public override void CancelEdit()
		{
			if (this.a != null)
			{
				this.a.CancelEdit();
			}
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00009A74 File Offset: 0x00008A74
		protected override void OnEvaluateVisibility()
		{
			bool flag = true;
			if (base.a().FilterCondition != null)
			{
				JanusConditionBase janusConditionBase = (JanusConditionBase)base.a().FilterCondition.FilterCondition;
				flag = janusConditionBase.a(this);
			}
			if (flag)
			{
				if (this.CanHaveChildren())
				{
					bool flag2 = false;
					foreach (object obj in base.a().ChildTables)
					{
						IJanusTable janusTable = (IJanusTable)obj;
						if (((JanusTableBase)janusTable).f())
						{
							JanusRow janusRow = base.Rows.a(janusTable);
							janusRow.LoadChildRows();
							if (!janusRow.Visible)
							{
								flag2 = true;
							}
						}
					}
					if (flag2)
					{
						base.Visible = false;
						return;
					}
				}
			}
			else if (base.a().FilterCondition != null && this.Table.k() && base.Rows.VisibleCount > 0)
			{
				base.Visible = true;
				return;
			}
			base.Visible = flag;
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00009B84 File Offset: 0x00008B84
		protected override void OnRowChange(JanusRow row, RowChangeType change)
		{
			base.OnRowChange(row, change);
			if (change == RowChangeType.VisibleChanged && row.ParentRow == this)
			{
				base.a();
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00009BA1 File Offset: 0x00008BA1
		public override void CollapseDataRows(JanusTableBase table)
		{
			if (table == null || table == this.Table)
			{
				base.Expanded = false;
				base.CollapseDataRows(null);
				return;
			}
			base.CollapseDataRows(table);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00009BC5 File Offset: 0x00008BC5
		public override void ExpandDataRows(JanusTableBase table)
		{
			if (table == this.Table)
			{
				base.Expanded = true;
				return;
			}
			base.ExpandDataRows(table);
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000284 RID: 644 RVA: 0x00009BE0 File Offset: 0x00008BE0
		public override int RecordPosition
		{
			get
			{
				JanusRow parentRow = this.ParentRow;
				JanusTableRow janusTableRow = parentRow as JanusTableRow;
				while (parentRow != null && janusTableRow == null)
				{
					parentRow = parentRow.ParentRow;
					janusTableRow = (parentRow as JanusTableRow);
				}
				if (janusTableRow != null)
				{
					janusTableRow.a(this.a == -1);
					return this.a;
				}
				return -1;
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00009C2B File Offset: 0x00008C2B
		internal new void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00009C34 File Offset: 0x00008C34
		public override bool CanDelete()
		{
			return this.a != null && this.a.CanDelete();
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00009C4B File Offset: 0x00008C4B
		public override void Delete()
		{
			if (this.a != null)
			{
				this.a.Delete();
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000288 RID: 648 RVA: 0x00009C60 File Offset: 0x00008C60
		// (set) Token: 0x06000289 RID: 649 RVA: 0x00009C77 File Offset: 0x00008C77
		public override bool IsCheckedCore
		{
			get
			{
				return this.a != null && this.a.IsCheckedCore;
			}
			set
			{
				if (value != this.IsCheckedCore && this.a != null)
				{
					this.a.IsCheckedCore = value;
				}
			}
		}

		// Token: 0x0400006C RID: 108
		internal new object[] a;

		// Token: 0x0400006D RID: 109
		private new DataHolderRow a;

		// Token: 0x0400006E RID: 110
		private new bool a;

		// Token: 0x0400006F RID: 111
		private new int a = -1;
	}
}
