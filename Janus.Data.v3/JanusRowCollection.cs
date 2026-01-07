using System;
using System.Collections;
using System.Collections.Generic;
using Janus.Data.Internal;

namespace Janus.Data
{
	// Token: 0x02000019 RID: 25
	public class JanusRowCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060001EE RID: 494 RVA: 0x000081B1 File Offset: 0x000071B1
		internal JanusRowCollection(JanusRow parentRow, RowCollectionType collectionType) : this()
		{
			this.a = parentRow;
			this.a = collectionType;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x000081C7 File Offset: 0x000071C7
		internal RowCollectionType a()
		{
			return this.a;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x000081D0 File Offset: 0x000071D0
		public int VisibleCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.Count; i++)
				{
					JanusRow janusRow = this[i];
					if (janusRow.Visible)
					{
						if (janusRow.IsVirtualRow())
						{
							if (janusRow.Table != null && !janusRow.Table.a())
							{
								num += janusRow.Rows.VisibleCount;
							}
						}
						else
						{
							num++;
						}
					}
				}
				return num;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x00008232 File Offset: 0x00007232
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x00008240 File Offset: 0x00007240
		public JanusGroupBase Group
		{
			get
			{
				return (JanusGroupBase)this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a = false;
					if (this.a != null && this.a.Field != null && this.a.CustomGroup == null)
					{
						this.a = this.a.Field.CompareIgnoreCase;
					}
					if (this.a != null && this.a.CustomGroup != null && this.a.CustomGroup.CustomGroupType == CustomGroupType.ConditionalGroupRows)
					{
						bool flag = false;
						bool expanded = true;
						if (this.ParentRow != null && this.ParentRow.a() != null && this.ParentRow.Table.a() == GroupMode.Collapsed)
						{
							expanded = false;
						}
						this.a = RowCollectionType.CustomGroupRows;
						this.Clear();
						this.b();
						foreach (object obj in this.a.CustomGroup.GroupRows)
						{
							IJanusCustomGroupRow janusCustomGroupRow = (IJanusCustomGroupRow)obj;
							JanusRow janusRow = new JanusGroupRow(janusCustomGroupRow, janusCustomGroupRow);
							janusRow.Expanded = expanded;
							janusRow.Visible = janusCustomGroupRow.ShowWhenEmpty;
							if (janusCustomGroupRow.ShowRemainingRows)
							{
								flag = true;
							}
							this.Add(janusRow);
						}
						if (!flag)
						{
							IJanusCustomGroupRow janusCustomGroupRow2 = JanusCustomGroupRowBase.a(null);
							janusCustomGroupRow2.ShowRemainingRows = true;
							janusCustomGroupRow2.ShowWhenEmpty = false;
							this.Add(new JanusGroupRow(janusCustomGroupRow2, janusCustomGroupRow2)
							{
								b = true,
								Visible = false
							});
						}
						this.c();
					}
				}
			}
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x000083D8 File Offset: 0x000073D8
		internal void a(JanusRow A_1)
		{
			if (this.a == null)
			{
				if (this.a() == RowCollectionType.GroupRows && this.Group != null && this.Group.a() is IEqualityComparer)
				{
					this.a = new Hashtable(this.Group.a() as IEqualityComparer);
				}
				else
				{
					this.a = new Hashtable();
				}
			}
			this.a.Add(A_1.a(), A_1);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000844A File Offset: 0x0000744A
		internal void b(JanusRow A_1)
		{
			if (this.a != null)
			{
				this.a.Remove(A_1.a());
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x00008465 File Offset: 0x00007465
		protected JanusRowCollection()
		{
			this.a = new ArrayList();
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x00008478 File Offset: 0x00007478
		public JanusRow ParentRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001F7 RID: 503 RVA: 0x00008480 File Offset: 0x00007480
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00008490 File Offset: 0x00007490
		public int Add(JanusRow row)
		{
			int num = this.Count;
			if (this.b)
			{
				JanusDataRow janusDataRow = row as JanusDataRow;
				if (janusDataRow != null)
				{
					janusDataRow.c();
					janusDataRow.a(true);
				}
				num = this.a.BinarySearch(row);
				if (num < 0)
				{
					num = -num;
					num--;
				}
			}
			this.Insert(num, row);
			return num;
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x000084E4 File Offset: 0x000074E4
		public void Clear()
		{
			this.OnClear();
			this.a.Clear();
			this.OnClearComplete();
		}

		// Token: 0x060001FA RID: 506 RVA: 0x000084FD File Offset: 0x000074FD
		public bool Contains(JanusRow row)
		{
			return this.a.Contains(row);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000850B File Offset: 0x0000750B
		public int IndexOf(JanusRow row)
		{
			return this.a.IndexOf(row);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00008519 File Offset: 0x00007519
		public void Insert(int index, JanusRow row)
		{
			this.OnInsert(index, row);
			this.a.Insert(index, row);
			this.OnInsertComplete(index, row);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00008538 File Offset: 0x00007538
		internal void a(ArrayList A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00008541 File Offset: 0x00007541
		public void Remove(JanusRow row)
		{
			this.RemoveAt(this.IndexOf(row));
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00008550 File Offset: 0x00007550
		public void RemoveAt(int index)
		{
			JanusRow row = this[index];
			this.OnRemove(index, row);
			this.a.RemoveAt(index);
			this.OnRemoveComplete(index, row);
		}

		// Token: 0x17000075 RID: 117
		public JanusRow this[int index]
		{
			get
			{
				return (JanusRow)this.a[index];
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00008594 File Offset: 0x00007594
		protected virtual void OnRemove(int index, JanusRow row)
		{
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00008598 File Offset: 0x00007598
		protected virtual void OnRemoveComplete(int index, JanusRow row)
		{
			JanusRow parentRow = this.ParentRow;
			if (parentRow != null)
			{
				parentRow.a(row, RowChangeType.BeforeDelete);
			}
			row.a(null);
			if (parentRow != null)
			{
				parentRow.a(row, RowChangeType.Delete);
			}
		}

		// Token: 0x06000203 RID: 515 RVA: 0x000085C9 File Offset: 0x000075C9
		protected virtual void OnInsert(int index, JanusRow row)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x000085CB File Offset: 0x000075CB
		protected virtual void OnInsertComplete(int index, JanusRow row)
		{
			row.a(this);
			if (!this.c)
			{
				row.a(row, RowChangeType.Add);
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x000085E4 File Offset: 0x000075E4
		protected virtual void OnClear()
		{
			foreach (object obj in this.a)
			{
				JanusRow janusRow = (JanusRow)obj;
				janusRow.a(null);
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00008640 File Offset: 0x00007640
		protected virtual void OnClearComplete()
		{
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00008642 File Offset: 0x00007642
		internal bool a()
		{
			return this.b;
		}

		// Token: 0x06000208 RID: 520 RVA: 0x0000864A File Offset: 0x0000764A
		internal void a(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.a();
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00008664 File Offset: 0x00007664
		internal void a()
		{
			if (this.b)
			{
				if (this.a == RowCollectionType.DataRows)
				{
					bool flag = false;
					foreach (object obj in this.a)
					{
						JanusRow janusRow = (JanusRow)obj;
						JanusDataRow janusDataRow = janusRow as JanusDataRow;
						if (janusDataRow != null)
						{
							janusDataRow.c();
							janusDataRow.a(true);
							flag = true;
						}
					}
					if (flag)
					{
						JanusDataRowComparer janusDataRowComparer = new JanusDataRowComparer(this.a.a());
						if (janusDataRowComparer.a(this.a))
						{
							return;
						}
						ArrayList arrayList = this.a;
						this.a = new ArrayList();
						using (IEnumerator enumerator2 = arrayList.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								object obj2 = enumerator2.Current;
								JanusDataRow value = (JanusDataRow)obj2;
								int num = this.a.BinarySearch(value, janusDataRowComparer);
								if (num < 0)
								{
									num = -num;
									num--;
								}
								this.a.Insert(num, value);
							}
							return;
						}
					}
					this.a.Sort();
					return;
				}
				this.a.Sort();
			}
		}

		// Token: 0x0600020A RID: 522 RVA: 0x000087B4 File Offset: 0x000077B4
		internal JanusRow a(object A_1)
		{
			if (this.a != null)
			{
				if (A_1 == null)
				{
					A_1 = DBNull.Value;
				}
				if (this.a && A_1 is string)
				{
					A_1 = ((string)A_1).ToUpper();
				}
				return (JanusRow)this.a[A_1];
			}
			return null;
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00008804 File Offset: 0x00007804
		internal void a(DataHolderRow A_1)
		{
			switch (this.a)
			{
			case RowCollectionType.DataRows:
				this.b(A_1);
				return;
			case RowCollectionType.TableRows:
				using (IEnumerator enumerator = ((IEnumerable)this).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JanusRow janusRow = (JanusRow)obj;
						if (janusRow.Table == A_1.Table)
						{
							janusRow.a(false);
							janusRow.Rows.a(A_1);
							janusRow.a();
						}
						else if (janusRow.Table.a(A_1.Table))
						{
							if (janusRow.Table.k())
							{
								JanusDataRow janusDataRow = (JanusDataRow)this.ParentRow;
								if (janusDataRow.DataHolder != A_1.ParentRow.ParentRow)
								{
									janusRow.a(false);
									janusRow.Rows.a(A_1);
								}
							}
							else
							{
								janusRow.a(false);
								janusRow.Rows.a(A_1);
							}
						}
					}
					return;
				}
				break;
			case RowCollectionType.GroupRows:
				break;
			case RowCollectionType.CustomGroupRows:
				this.e(A_1);
				return;
			default:
				return;
			}
			this.f(A_1);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00008920 File Offset: 0x00007920
		internal void a(DataSourceManager A_1, List<JanusRowCache> A_2)
		{
			if (A_2 != null)
			{
				switch (this.a)
				{
				case RowCollectionType.DataRows:
					break;
				case RowCollectionType.TableRows:
					goto IL_158;
				case RowCollectionType.GroupRows:
					using (List<JanusRowCache>.Enumerator enumerator = A_2.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							JanusRowCache janusRowCache = enumerator.Current;
							JanusRow janusRow = this.a(janusRowCache.a(0));
							if (janusRow != null)
							{
								janusRow.a(A_1, janusRowCache);
							}
						}
						return;
					}
					break;
				default:
					return;
				}
				if (this.ParentRow.a().DataKeyMembers == null || this.ParentRow.a().DataKeyMembers.Length <= 0)
				{
					return;
				}
				ArrayList arrayList = new ArrayList();
				foreach (object obj in ((IEnumerable)this))
				{
					JanusDataRow value = (JanusDataRow)obj;
					arrayList.Add(value);
				}
				JNSH comparer = new JNSH(this.ParentRow.DataSourceManager.CurrentCulture);
				arrayList.Sort(comparer);
				using (List<JanusRowCache>.Enumerator enumerator3 = A_2.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						JanusRowCache janusRowCache2 = enumerator3.Current;
						int num = arrayList.BinarySearch(janusRowCache2.DataRowKeys, comparer);
						if (num >= 0)
						{
							JanusRow janusRow2 = (JanusRow)arrayList[num];
							janusRow2.a(A_1, janusRowCache2);
						}
					}
					return;
				}
				IL_158:
				foreach (JanusRowCache janusRowCache3 in A_2)
				{
					JanusRow janusRow = null;
					int num2 = janusRowCache3.c();
					if (num2 < 0)
					{
						if (num2 == -2147483648)
						{
							using (IEnumerator enumerator5 = ((IEnumerable)this).GetEnumerator())
							{
								while (enumerator5.MoveNext())
								{
									object obj2 = enumerator5.Current;
									JanusTableRow janusTableRow = (JanusTableRow)obj2;
									if (janusTableRow.Table == this.ParentRow.Table)
									{
										janusRow = janusTableRow;
										break;
									}
								}
								goto IL_231;
							}
							goto IL_1DB;
						}
						goto IL_1DB;
						IL_231:
						if (janusRow != null)
						{
							janusRow.a(A_1, janusRowCache3);
							continue;
						}
						continue;
						IL_1DB:
						int index = -num2 - 1;
						JanusTableBase janusTableBase = (JanusTableBase)this.ParentRow.a().ChildTables[index];
						for (int i = 0; i < this.Count; i++)
						{
							if (this[i].Table == janusTableBase)
							{
								janusRow = this[i];
								break;
							}
						}
						goto IL_231;
					}
				}
			}
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00008BC8 File Offset: 0x00007BC8
		internal void a(DataSourceManager A_1, List<JanusRowCache> A_2, object[] A_3)
		{
			if (A_2 != null)
			{
				foreach (JanusRowCache janusRowCache in A_2)
				{
					JanusRow janusRow = null;
					switch (this.a)
					{
					case RowCollectionType.DataRows:
						janusRow = new JanusDataRow((DataHolderRow)A_3[janusRowCache.c()]);
						break;
					case RowCollectionType.TableRows:
					{
						int num = janusRowCache.c();
						if (num >= 0)
						{
							TableListHolderRow tableListHolderRow = (TableListHolderRow)A_3[num];
							janusRow = new JanusTableRow(tableListHolderRow.Table, false);
						}
						else if (num <= -32768)
						{
							int index = -(num - -32768);
							JanusFieldBase janusFieldBase = (JanusFieldBase)this.ParentRow.a().Fields[index];
							JanusTableBase table = (JanusTableBase)janusFieldBase.a();
							janusRow = new JanusTableRow(table, false);
						}
						else
						{
							int index2 = -num - 1;
							JanusTableBase table2 = (JanusTableBase)this.ParentRow.a().ChildTables[index2];
							janusRow = new JanusTableRow(table2, false);
						}
						break;
					}
					case RowCollectionType.GroupRows:
					case RowCollectionType.CustomGroupRows:
						janusRow = new JanusGroupRow(null, null);
						break;
					}
					if (janusRow != null)
					{
						this.a.Add(janusRow);
						janusRow.a(this);
						janusRow.a(A_1, janusRowCache, A_3);
						this.a(janusRow);
					}
				}
				this.b = true;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00008D3C File Offset: 0x00007D3C
		internal void c(JanusRow A_1)
		{
			if (this.b)
			{
				int num = this.a.IndexOf(A_1);
				if (num >= 0 && num < this.a.Count)
				{
					this.a.RemoveAt(num);
				}
				JanusDataRow janusDataRow = A_1 as JanusDataRow;
				if (janusDataRow != null)
				{
					janusDataRow.c();
					janusDataRow.a(true);
				}
				int num2 = this.a.BinarySearch(A_1);
				if (num2 < 0)
				{
					num2 = -num2;
					num2--;
					this.a.Insert(num2, A_1);
				}
				janusDataRow.c();
				if (num2 != num)
				{
					A_1.a(A_1, RowChangeType.Move);
				}
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00008DCC File Offset: 0x00007DCC
		private void b(DataHolderRow A_1)
		{
			if (this.ParentRow.Table.k() && A_1.Table == this.ParentRow.Table)
			{
				this.c(A_1);
				return;
			}
			DataHolderRow dataHolderRow = A_1.a(this.ParentRow.Table);
			JanusDataRow janusDataRow = (JanusDataRow)this.a(dataHolderRow.a());
			if (janusDataRow == null)
			{
				janusDataRow = new JanusDataRow(dataHolderRow);
				this.a(janusDataRow);
				this.Add(janusDataRow);
				if (janusDataRow.Table != null && janusDataRow.DataHolder == A_1 && (janusDataRow.Table.d() || this.IsLoading()))
				{
					janusDataRow.a();
				}
			}
			if (janusDataRow.DataHolder != A_1 && janusDataRow.DataHolder.Table.a(A_1.Table))
			{
				janusDataRow.Rows.a(A_1);
				janusDataRow.a();
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00008EA4 File Offset: 0x00007EA4
		private void c(DataHolderRow A_1)
		{
			DataHolderRow dataHolderRow = null;
			if (this.ParentRow is JanusTableRow)
			{
				ArrayList arrayList = A_1.a();
				int num = ((JanusTableRow)this.ParentRow).a();
				if (num < arrayList.Count)
				{
					dataHolderRow = (DataHolderRow)arrayList[num];
				}
			}
			else if (this.ParentRow is JanusGroupRow)
			{
				if (this.ParentRow.a().SelfReferencingSettings.HierarchicalGroupMode == HierarchicalGroupMode.ParentRows)
				{
					ArrayList arrayList2 = A_1.a();
					int num = 0;
					if (num < arrayList2.Count)
					{
						dataHolderRow = (DataHolderRow)arrayList2[num];
					}
				}
				else
				{
					dataHolderRow = A_1;
				}
			}
			if (dataHolderRow != null)
			{
				JanusDataRow janusDataRow = (JanusDataRow)this.a(dataHolderRow.a());
				if (janusDataRow == null)
				{
					janusDataRow = new JanusDataRow(dataHolderRow);
					this.Add(janusDataRow);
					this.a(janusDataRow);
					janusDataRow.a();
				}
				if (janusDataRow.DataHolder != A_1)
				{
					janusDataRow.Rows.a(A_1);
				}
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00008F8C File Offset: 0x00007F8C
		private void d(DataHolderRow A_1)
		{
			bool flag = false;
			JanusGroupRow janusGroupRow = null;
			foreach (object obj in ((IEnumerable)this))
			{
				JanusGroupRow janusGroupRow2 = (JanusGroupRow)obj;
				IJanusCustomGroupRow janusCustomGroupRow = (IJanusCustomGroupRow)janusGroupRow2.GroupValue;
				if (janusCustomGroupRow.ShowRemainingRows)
				{
					janusGroupRow = janusGroupRow2;
				}
				else if (janusCustomGroupRow.Condition != null && ((JanusConditionBase)janusCustomGroupRow.Condition).a(A_1))
				{
					flag = true;
					janusGroupRow2.Rows.a(A_1);
					janusGroupRow2.a();
				}
			}
			if (!flag && janusGroupRow != null)
			{
				janusGroupRow.Rows.a(A_1);
				janusGroupRow.a();
			}
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00009044 File Offset: 0x00008044
		private void e(DataHolderRow A_1)
		{
			IList list = A_1.a(this.ParentRow.Table, ((JanusGroupBase)this.a).Index == 0, true);
			foreach (object obj in list)
			{
				DataHolderRow a_ = (DataHolderRow)obj;
				this.d(a_);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x000090C0 File Offset: 0x000080C0
		private void f(DataHolderRow A_1)
		{
			JanusTableBase a_ = ((JanusGroupBase)this.a).a();
			IList list = A_1.a(a_, ((JanusGroupBase)this.a).Index == 0, true);
			foreach (object obj in list)
			{
				DataHolderRow a_2 = (DataHolderRow)obj;
				object obj2 = ((JanusGroupBase)this.a).a(a_2);
				object obj3 = ((JanusGroupBase)this.a).b(a_2);
				if (obj3 == null)
				{
					obj3 = DBNull.Value;
				}
				JanusGroupRow janusGroupRow = this.a(obj3);
				if (janusGroupRow == null)
				{
					janusGroupRow = new JanusGroupRow(obj2, obj3);
					janusGroupRow.a = this.a;
					if (this.ParentRow.Table.a() == GroupMode.Expanded)
					{
						janusGroupRow.Expanded = true;
					}
					if (this.a.GroupInterval == GroupInterval.Text)
					{
						janusGroupRow.GroupText = string.Concat(janusGroupRow.GroupValue);
					}
					else if (this.a.GroupInterval == GroupInterval.OutlookDates)
					{
						janusGroupRow.GroupText = ((JanusGroupBase)this.a).a(obj3);
					}
					else
					{
						janusGroupRow.GroupText = ((JanusGroupBase)this.a).a(obj2);
					}
					this.Add(janusGroupRow);
					this.a(janusGroupRow);
					janusGroupRow.Rows.a(true);
				}
				janusGroupRow.Rows.a(a_2);
				janusGroupRow.a();
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00009260 File Offset: 0x00008260
		private JanusGroupRow a(object A_1)
		{
			if (this.a.Field == null && this.a.Fields == null)
			{
				return null;
			}
			IComparer comparer = ((JanusGroupBase)this.a).a();
			if (comparer == null || comparer is IEqualityComparer)
			{
				return (JanusGroupRow)this.a(A_1);
			}
			foreach (object obj in ((IEnumerable)this))
			{
				JanusGroupRow janusGroupRow = (JanusGroupRow)obj;
				if (comparer.Compare(janusGroupRow.GroupValue, A_1) == 0)
				{
					return janusGroupRow;
				}
			}
			return null;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000930C File Offset: 0x0000830C
		public bool IsLoading()
		{
			if (this.c)
			{
				return this.c;
			}
			return this.ParentRow.ParentCollection != null && this.ParentRow.ParentCollection.IsLoading();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000933C File Offset: 0x0000833C
		internal void b()
		{
			this.c = true;
		}

		// Token: 0x06000217 RID: 535 RVA: 0x00009348 File Offset: 0x00008348
		internal void c()
		{
			this.c = false;
			this.a(true);
			foreach (object obj in ((IEnumerable)this))
			{
				JanusRow janusRow = (JanusRow)obj;
				if (janusRow.a())
				{
					janusRow.Rows.c();
				}
			}
		}

		// Token: 0x06000218 RID: 536 RVA: 0x000093B8 File Offset: 0x000083B8
		void ICollection.CopyTo(Array array, int index)
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000219 RID: 537 RVA: 0x000093BA File Offset: 0x000083BA
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600021A RID: 538 RVA: 0x000093BD File Offset: 0x000083BD
		object ICollection.SyncRoot
		{
			get
			{
				return new object();
			}
		}

		// Token: 0x0600021B RID: 539 RVA: 0x000093C4 File Offset: 0x000083C4
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000093D1 File Offset: 0x000083D1
		int IList.Add(object value)
		{
			return this.Add((JanusRow)value);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000093DF File Offset: 0x000083DF
		bool IList.Contains(object value)
		{
			return this.Contains((JanusRow)value);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000093ED File Offset: 0x000083ED
		int IList.IndexOf(object value)
		{
			return this.IndexOf((JanusRow)value);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000093FB File Offset: 0x000083FB
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (JanusRow)value);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000940A File Offset: 0x0000840A
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000221 RID: 545 RVA: 0x0000940D File Offset: 0x0000840D
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00009410 File Offset: 0x00008410
		void IList.Remove(object value)
		{
			this.Remove((JanusRow)value);
		}

		// Token: 0x1700007A RID: 122
		object IList.this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04000064 RID: 100
		private bool a;

		// Token: 0x04000065 RID: 101
		private JanusRow a;

		// Token: 0x04000066 RID: 102
		private IJanusGroup a;

		// Token: 0x04000067 RID: 103
		private ArrayList a;

		// Token: 0x04000068 RID: 104
		private Hashtable a;

		// Token: 0x04000069 RID: 105
		private RowCollectionType a;

		// Token: 0x0400006A RID: 106
		private bool b;

		// Token: 0x0400006B RID: 107
		private bool c;
	}
}
