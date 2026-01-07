using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using Janus.Data.Internal;

namespace Janus.Data
{
	// Token: 0x02000018 RID: 24
	public class DataHolderRow : JanusRow
	{
		// Token: 0x060001B9 RID: 441 RVA: 0x00007351 File Offset: 0x00006351
		internal DataHolderRow(int rowIndex)
		{
			this.b = rowIndex;
			base.a(true);
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00007368 File Offset: 0x00006368
		public int DataRowIndex
		{
			get
			{
				object obj = this.a();
				JNSI jnsi = obj as JNSI;
				if (jnsi != null)
				{
					return jnsi.a();
				}
				return this.b;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00007393 File Offset: 0x00006393
		internal new void a(int A_1)
		{
			this.b = A_1;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x0000739C File Offset: 0x0000639C
		internal new void a()
		{
			if (this.ChildrenLoaded)
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
					tableListHolderRow.e();
				}
			}
		}

		// Token: 0x060001BD RID: 445 RVA: 0x000073FC File Offset: 0x000063FC
		public override void SetValue(JanusFieldBase field, string dataMember, object newValue)
		{
			if (this.a() != null)
			{
				this.a().a(JNSA.a(this.DataSourceManager), field, this.DataRow, dataMember, newValue);
				return;
			}
			JNSA.a(JNSA.a(this.DataSourceManager), this.DataRow, null, dataMember, newValue);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000744C File Offset: 0x0000644C
		internal IList a(IJanusTable A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			if (this.a() == null)
			{
				return ((JanusTableBase)A_1).a(this.DataRow);
			}
			object obj = this.a().a(this.DataRow, A_1.DataMember);
			if (obj is DataTable)
			{
				return ((DataTable)obj).DefaultView;
			}
			return obj as IList;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000074AC File Offset: 0x000064AC
		protected override object GetValueOfFieldCore(JanusFieldBase field, string dataMember)
		{
			if (field == null)
			{
				return null;
			}
			if (this.IsCache)
			{
				if (((IJanusField)field).MultipleValues)
				{
					foreach (object obj in ((IEnumerable)base.Rows))
					{
						TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
						if (tableListHolderRow.Table.a() == field)
						{
							object obj2 = tableListHolderRow.a();
							if (obj2 is BindableList)
							{
								return ((BindableList)obj2).List;
							}
							return obj2;
						}
					}
				}
				return ((JanusRowCache)this.DataRow).a(field.Index);
			}
			if (field != null && ((IJanusField)field).BoundMode == ColumnBoundMode.UnboundKeepValues)
			{
				return this.a(field);
			}
			if (this.a() != null)
			{
				return this.a().a(field, this.DataRow, dataMember);
			}
			return field.a(this.DataRow);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x000075A8 File Offset: 0x000065A8
		private new JNSO a()
		{
			JanusUnboundDataRow janusUnboundDataRow = this.a() as JanusUnboundDataRow;
			if (janusUnboundDataRow != null)
			{
				return janusUnboundDataRow.a;
			}
			return this.a;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x000075D4 File Offset: 0x000065D4
		private void a(JNSO A_1)
		{
			JanusUnboundDataRow janusUnboundDataRow = this.a() as JanusUnboundDataRow;
			if (janusUnboundDataRow != null)
			{
				janusUnboundDataRow.a = A_1;
				return;
			}
			this.a = A_1;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x000075FF File Offset: 0x000065FF
		internal object a(JanusFieldBase A_1)
		{
			if (this.a() == null)
			{
				return null;
			}
			return this.a().a(A_1);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00007617 File Offset: 0x00006617
		internal new void a(JanusRow A_1)
		{
			base.DataRowKeys = A_1.DataRowKeys;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00007625 File Offset: 0x00006625
		internal void b(JNSO A_1)
		{
			if (A_1 == null || A_1.a())
			{
				this.a(null);
			}
			else
			{
				this.a(A_1);
			}
			this.c();
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00007648 File Offset: 0x00006648
		protected override bool LoadIsChecked
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000764B File Offset: 0x0000664B
		public override object GetValue(JanusFieldBase field)
		{
			return this.GetValueOfFieldCore(field, ((IJanusField)field).DataMember);
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000765A File Offset: 0x0000665A
		public override object GetValue(string dataMember)
		{
			if (this.a() != null)
			{
				return this.a().a(null, this.DataRow, dataMember);
			}
			return JNSA.a(this.DataRow, null, dataMember);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00007688 File Offset: 0x00006688
		public override void SetValue(JanusFieldBase field, object newValue)
		{
			if (this.IsCache)
			{
				JanusRowCache janusRowCache = (JanusRowCache)this.DataRow;
				if (janusRowCache.a != null && field.Index < janusRowCache.a.Length)
				{
					janusRowCache.a(field.Index, newValue);
				}
				return;
			}
			if (field != null)
			{
				if (((IJanusField)field).BoundMode == ColumnBoundMode.Bound)
				{
					this.SetValue(field, ((IJanusField)field).DataMember, newValue);
					return;
				}
				if (((IJanusField)field).BoundMode == ColumnBoundMode.UnboundKeepValues)
				{
					this.a(field, newValue);
				}
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x000076FC File Offset: 0x000066FC
		internal void a(JanusFieldBase A_1, object A_2)
		{
			if (this.a() == null)
			{
				this.a(new JNSO());
			}
			this.a().a(A_1, A_2);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000771E File Offset: 0x0000671E
		protected override object GetRowKey()
		{
			return this.a;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x00007726 File Offset: 0x00006726
		internal void b()
		{
			this.a = DataHolderRow.a(this.DataRow);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00007739 File Offset: 0x00006739
		private new TableListHolderRow a()
		{
			return (TableListHolderRow)this.ParentRow;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00007748 File Offset: 0x00006748
		internal new IList a()
		{
			object obj = this.a().a(this.b);
			if (base.a().HierarchicalMode == HierarchicalMode.SelfReferencing)
			{
				JNSI jnsi = obj as JNSI;
				if (jnsi != null)
				{
					return jnsi.a();
				}
			}
			else if (base.a().HierarchicalMode == HierarchicalMode.SelfReferencingChildList && obj != null)
			{
				string childListMember = base.a().SelfReferencingSettings.ChildListMember;
				if (childListMember.Length > 0)
				{
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
					PropertyDescriptor propertyDescriptor = properties.Find(childListMember, true);
					if (propertyDescriptor != null)
					{
						IList list = propertyDescriptor.GetValue(obj) as IList;
						if (list != null)
						{
							return list;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000077E0 File Offset: 0x000067E0
		internal new JNSI a()
		{
			object obj = this.a();
			return obj as JNSI;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001CF RID: 463 RVA: 0x000077FC File Offset: 0x000067FC
		public override object DataRow
		{
			get
			{
				object obj = this.a();
				JNSI jnsi = obj as JNSI;
				if (jnsi != null)
				{
					return jnsi.c();
				}
				return obj;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00007822 File Offset: 0x00006822
		public override bool CanHaveChildren()
		{
			return this.Table != null && base.a().HasChildTables;
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000783C File Offset: 0x0000683C
		protected override JanusRowCollection CreateChildRows()
		{
			return new JanusRowCollection(this, RowCollectionType.TableRows);
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007848 File Offset: 0x00006848
		protected override void RetrieveChildRows()
		{
			if (this.Table.k())
			{
				base.Rows.Add(new TableListHolderRow(this.Table));
			}
			foreach (object obj in base.a().Fields)
			{
				JanusFieldBase janusFieldBase = (JanusFieldBase)obj;
				if (janusFieldBase.a() != null)
				{
					base.Rows.Add(new TableListHolderRow(janusFieldBase.a()));
				}
			}
			if (!this.Table.k())
			{
				foreach (object obj2 in base.a().ChildTables)
				{
					IJanusTable table = (IJanusTable)obj2;
					base.Rows.Add(new TableListHolderRow(table));
				}
			}
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007950 File Offset: 0x00006950
		internal void c()
		{
			if (this.a)
			{
				return;
			}
			TableListHolderRow tableListHolderRow = this.a();
			this.DataSourceManager.a(this.DataRow);
			bool flag = false;
			if (this.a != null)
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					JanusDataRow janusDataRow = (JanusDataRow)this.a[i];
					janusDataRow.b();
					if (janusDataRow.ParentRow == null)
					{
						flag = true;
					}
				}
			}
			if (flag && this.DataSourceManager != null)
			{
				this.DataSourceManager.a(this);
				this.DataSourceManager.b(this.DataRow);
			}
			if (tableListHolderRow != null)
			{
				tableListHolderRow.a();
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000079F4 File Offset: 0x000069F4
		internal void d()
		{
			if (this.ChildrenLoaded)
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
					tableListHolderRow.b();
				}
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00007A54 File Offset: 0x00006A54
		internal void e()
		{
			if (this.a != null)
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					object obj = this.a[i];
					((JanusDataRow)this.a[i]).a();
				}
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x00007AA4 File Offset: 0x00006AA4
		internal static object a(object A_0)
		{
			DataRowView dataRowView = A_0 as DataRowView;
			if (dataRowView != null)
			{
				return dataRowView.Row;
			}
			return A_0;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00007AC3 File Offset: 0x00006AC3
		internal void a(JanusDataRow A_1)
		{
			if (this.a == null)
			{
				this.a = new ArrayList(1);
			}
			this.a.Add(A_1);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007AE6 File Offset: 0x00006AE6
		internal void b(JanusDataRow A_1)
		{
			if (this.a != null)
			{
				this.a.Remove(A_1);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007AFC File Offset: 0x00006AFC
		internal new TableListHolderRow a(JanusTableBase A_1)
		{
			if (base.Rows != null)
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
					if (tableListHolderRow.Table == A_1)
					{
						return tableListHolderRow;
					}
				}
			}
			return null;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00007B68 File Offset: 0x00006B68
		protected override int CompareTo(JanusRow row)
		{
			DataHolderRow dataHolderRow = (DataHolderRow)row;
			return this.b.CompareTo(dataHolderRow.b);
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00007B90 File Offset: 0x00006B90
		internal new DataHolderRow a(JanusTableBase A_1)
		{
			if (A_1 == this.Table)
			{
				return this;
			}
			if (A_1.a(this.Table))
			{
				JanusRow janusRow = this;
				while (janusRow != null && (janusRow.Table != A_1 || !(janusRow is DataHolderRow)))
				{
					janusRow = janusRow.ParentRow;
				}
				return (DataHolderRow)janusRow;
			}
			return null;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00007BE0 File Offset: 0x00006BE0
		internal new ArrayList a()
		{
			ArrayList arrayList = new ArrayList();
			for (JanusRow janusRow = this; janusRow != null; janusRow = janusRow.ParentRow)
			{
				if (janusRow is DataHolderRow && janusRow.Table == this.Table)
				{
					arrayList.Add(janusRow);
				}
			}
			arrayList.Reverse();
			return arrayList;
		}

		// Token: 0x060001DD RID: 477 RVA: 0x00007C28 File Offset: 0x00006C28
		internal new DataHolderRow a()
		{
			JanusRow janusRow = this;
			DataHolderRow result = this;
			while (janusRow != null)
			{
				if (janusRow.Table == this.Table)
				{
					DataHolderRow dataHolderRow = janusRow as DataHolderRow;
					if (dataHolderRow != null)
					{
						result = dataHolderRow;
					}
				}
				janusRow = janusRow.ParentRow;
			}
			return result;
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00007C60 File Offset: 0x00006C60
		private void a(ArrayList A_1)
		{
			A_1.Add(this);
			if (base.Rows != null)
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
					if (tableListHolderRow.Table == this.Table)
					{
						foreach (object obj2 in ((IEnumerable)tableListHolderRow.Rows))
						{
							DataHolderRow dataHolderRow = (DataHolderRow)obj2;
							dataHolderRow.a(A_1);
						}
					}
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x00007D24 File Offset: 0x00006D24
		internal IList a(JanusTableBase A_1, bool A_2, bool A_3)
		{
			if (A_1 == this.Table)
			{
				if (!A_1.k())
				{
					return new DataHolderRow[]
					{
						this
					};
				}
				if (!A_3 && base.a().SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.AllRows)
				{
					A_2 = false;
				}
				if (!A_2 || base.a().SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.ParentRows)
				{
					return new JanusRow[]
					{
						this
					};
				}
				ArrayList arrayList = new ArrayList();
				this.a(arrayList);
				return arrayList;
			}
			else
			{
				if (A_1.a(this.Table))
				{
					return new DataHolderRow[]
					{
						this
					};
				}
				ArrayList arrayList2 = new ArrayList();
				if (this.Table.k() && base.a().SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.AllRows && A_2)
				{
					ArrayList arrayList3 = new ArrayList();
					this.a(arrayList3);
					foreach (object obj in arrayList3)
					{
						DataHolderRow dataHolderRow = (DataHolderRow)obj;
						ArrayList arrayList4 = new ArrayList();
						dataHolderRow.a(A_1, arrayList4);
						if (arrayList4.Count == 0 && this.Table.a(A_1))
						{
							arrayList4.Add(dataHolderRow);
						}
						arrayList2.AddRange(arrayList4);
					}
					return arrayList2;
				}
				this.a(A_1, arrayList2);
				if (arrayList2.Count == 0 && this.Table.a(A_1))
				{
					arrayList2.Add(this);
				}
				return arrayList2;
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x00007EA4 File Offset: 0x00006EA4
		internal new IList a(JanusTableBase A_1)
		{
			if (A_1 == this.Table)
			{
				return new DataHolderRow[]
				{
					this
				};
			}
			if (A_1.a(this.Table))
			{
				return new DataHolderRow[]
				{
					this.a(A_1)
				};
			}
			ArrayList arrayList = new ArrayList();
			this.a(A_1, arrayList);
			return arrayList;
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x00007EF8 File Offset: 0x00006EF8
		private void a(IJanusTable A_1, IList A_2)
		{
			if (A_1 == this.Table)
			{
				A_2.Add(this);
				return;
			}
			if (base.Rows != null)
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
					foreach (object obj2 in ((IEnumerable)tableListHolderRow.Rows))
					{
						DataHolderRow dataHolderRow = (DataHolderRow)obj2;
						dataHolderRow.a(A_1, A_2);
					}
				}
			}
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00007FB4 File Offset: 0x00006FB4
		private new object a()
		{
			if (this.ParentRow != null)
			{
				return this.a().a(this.b);
			}
			return null;
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00007FD4 File Offset: 0x00006FD4
		public override void BeginEdit()
		{
			this.a = true;
			IEditableObject editableObject = this.a() as IEditableObject;
			if (editableObject != null)
			{
				editableObject.BeginEdit();
			}
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x00008000 File Offset: 0x00007000
		public override void EndEdit()
		{
			this.a = false;
			IEditableObject editableObject = this.a() as IEditableObject;
			if (editableObject != null)
			{
				editableObject.EndEdit();
			}
			if (this.a() != null)
			{
				this.f();
				this.a().c(this.b);
			}
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00008048 File Offset: 0x00007048
		internal void f()
		{
			if (this.a() != null && this.ChildrenLoaded)
			{
				foreach (object obj in ((IEnumerable)base.Rows))
				{
					TableListHolderRow tableListHolderRow = (TableListHolderRow)obj;
					if (tableListHolderRow.Table.a() != null && tableListHolderRow.a() != null && !tableListHolderRow.a().SupportsChangeNotification)
					{
						tableListHolderRow.f();
					}
				}
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x000080D4 File Offset: 0x000070D4
		public override void CancelEdit()
		{
			this.a = false;
			IEditableObject editableObject = this.a() as IEditableObject;
			if (editableObject != null)
			{
				editableObject.CancelEdit();
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000080FD File Offset: 0x000070FD
		public override int RecordPosition
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00008108 File Offset: 0x00007108
		internal new JanusDataRow[] a()
		{
			if (this.a != null && this.a.Count > 0)
			{
				JanusDataRow[] array = new JanusDataRow[this.a.Count];
				for (int i = 0; i < this.a.Count; i++)
				{
					array[i] = (JanusDataRow)this.a[i];
				}
				return array;
			}
			return null;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00008169 File Offset: 0x00007169
		public override bool CanDelete()
		{
			return this.a().a().a();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000817B File Offset: 0x0000717B
		public override void Delete()
		{
			this.a().a(this, this.b);
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00008190 File Offset: 0x00007190
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00008198 File Offset: 0x00007198
		public override bool IsCheckedCore
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001ED RID: 493 RVA: 0x000081A1 File Offset: 0x000071A1
		public bool IsCache
		{
			get
			{
				return this.DataRow is JanusRowCache;
			}
		}

		// Token: 0x0400005D RID: 93
		private new JNSO a;

		// Token: 0x0400005E RID: 94
		internal new int a;

		// Token: 0x0400005F RID: 95
		private new ArrayList a;

		// Token: 0x04000060 RID: 96
		private new int b;

		// Token: 0x04000061 RID: 97
		private new object a;

		// Token: 0x04000062 RID: 98
		private new bool a;

		// Token: 0x04000063 RID: 99
		private new bool b;
	}
}
