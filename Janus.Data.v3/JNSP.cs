using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace Janus.Data
{
	// Token: 0x02000022 RID: 34
	internal class JNSP
	{
		// Token: 0x0600036E RID: 878 RVA: 0x0000C050 File Offset: 0x0000B050
		internal JNSP(DataSourceManager dsManager, DataRelation relation)
		{
			this.a = dsManager;
			this.a = relation;
			relation.ParentTable.RowChanged += this.b;
			relation.ParentTable.RowDeleted += this.a;
			relation.ParentTable.TableCleared += this.a;
			this.a = new DataView(relation.ChildTable);
			this.a.Sort = this.a();
			this.a.ListChanged += this.a;
			this.b();
			this.a = new Hashtable();
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000C100 File Offset: 0x0000B100
		private void a(object A_1, DataTableClearEventArgs A_2)
		{
			List<JNSN> list = new List<JNSN>();
			foreach (object obj in this.a.Values)
			{
				JNSN item = (JNSN)obj;
				list.Add(item);
			}
			foreach (JNSN jnsn in list)
			{
				jnsn.a();
			}
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000C1A4 File Offset: 0x0000B1A4
		private void a(object A_1, DataRowChangeEventArgs A_2)
		{
			if (this.a.ContainsKey(A_2.Row))
			{
				((JNSN)this.a[A_2.Row]).a();
			}
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000C1D4 File Offset: 0x0000B1D4
		private void b(object A_1, DataRowChangeEventArgs A_2)
		{
			if (A_2.Action == DataRowAction.Change)
			{
				JNSN jnsn = this.a[A_2.Row] as JNSN;
				if (jnsn != null)
				{
					this.a(jnsn);
				}
			}
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000C20C File Offset: 0x0000B20C
		internal void a()
		{
			this.a = true;
			if (this.a != null)
			{
				this.a.ParentTable.RowChanged -= this.b;
				this.a.ParentTable.RowDeleted -= this.a;
				this.a.ParentTable.TableCleared -= this.a;
			}
			this.a = null;
			if (this.a != null)
			{
				this.a.ListChanged -= this.a;
				this.a.Dispose();
				this.a = null;
			}
			foreach (object obj in this.a.Values)
			{
				JNSN jnsn = (JNSN)obj;
				jnsn.a();
			}
			this.a.Clear();
			this.a = null;
			foreach (object obj2 in this.a)
			{
				JNSM jnsm = (JNSM)obj2;
				jnsm.c();
			}
			this.a.Clear();
			this.a = null;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000C378 File Offset: 0x0000B378
		internal DataView a()
		{
			return this.a;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000C380 File Offset: 0x0000B380
		internal DataRelation a()
		{
			return this.a;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000C388 File Offset: 0x0000B388
		internal DataRowView a(JNSM A_1)
		{
			return this.a[A_1.a()];
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000C39C File Offset: 0x0000B39C
		private void b()
		{
			this.a = new ArrayList();
			for (int i = 0; i < this.a.Count; i++)
			{
				this.a.Add(new JNSM(i, this));
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000C3E0 File Offset: 0x0000B3E0
		private string a()
		{
			string text = global::a.a("");
			foreach (DataColumn dataColumn in this.a.ChildColumns)
			{
				if (text.Length > 0)
				{
					text += global::a.a("ᒕᒉ");
				}
				text += dataColumn.ColumnName;
			}
			return text;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000C440 File Offset: 0x0000B440
		private void a(int A_1)
		{
			if (A_1 >= this.a.Count)
			{
				return;
			}
			for (int i = A_1 + 1; i < this.a.Count; i++)
			{
				JNSM jnsm = (JNSM)this.a[i];
				jnsm.a(jnsm.a() - 1);
			}
			JNSM jnsm2 = (JNSM)this.a[A_1];
			if (jnsm2.a() != null)
			{
				jnsm2.a().b(jnsm2);
			}
			this.a.Remove(jnsm2);
			jnsm2.c();
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0000C4CC File Offset: 0x0000B4CC
		internal void a(JNSN A_1)
		{
			DataRow row = A_1.a().Row;
			object[] array = new object[this.a.ChildColumns.Length];
			for (int i = 0; i < this.a.ParentColumns.Length; i++)
			{
				array[i] = row[this.a.ParentColumns[i].ColumnName];
			}
			if (!A_1.a(array))
			{
				DataRowView[] array2 = this.a.FindRows(array);
				A_1.a = array;
				A_1.a(true);
				foreach (DataRowView value in array2)
				{
					int index = ((IList)this.a).IndexOf(value);
					JNSM a_ = (JNSM)this.a[index];
					A_1.a(a_);
				}
				A_1.b();
			}
		}

		// Token: 0x0600037A RID: 890 RVA: 0x0000C5A0 File Offset: 0x0000B5A0
		private void c()
		{
			this.a.RowManager.SuspendIndex();
			this.b();
			foreach (object obj in this.a.Values)
			{
				JNSN jnsn = (JNSN)obj;
				DataRow row = jnsn.a().Row;
				object[] array = new object[this.a.ChildColumns.Length];
				for (int i = 0; i < this.a.ParentColumns.Length; i++)
				{
					array[i] = row[this.a.ParentColumns[i].ColumnName];
				}
				DataRowView[] array2 = this.a.FindRows(array);
				jnsn.a = array;
				jnsn.a(true);
				foreach (DataRowView value in array2)
				{
					int index = ((IList)this.a).IndexOf(value);
					JNSM a_ = (JNSM)this.a[index];
					jnsn.a(a_);
				}
				jnsn.b();
			}
			this.a.RowManager.ResumeIndex();
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000C6E8 File Offset: 0x0000B6E8
		private void a(object A_1, ListChangedEventArgs A_2)
		{
			try
			{
				switch (A_2.ListChangedType)
				{
				case ListChangedType.Reset:
					this.c();
					break;
				case ListChangedType.ItemAdded:
					this.b(A_2.NewIndex);
					break;
				case ListChangedType.ItemDeleted:
					this.a(A_2.NewIndex);
					break;
				case ListChangedType.ItemMoved:
					if (!this.b)
					{
						this.a(A_2.OldIndex, A_2.NewIndex);
					}
					break;
				case ListChangedType.ItemChanged:
					this.c(A_2.NewIndex);
					break;
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000C77C File Offset: 0x0000B77C
		private void b(int A_1)
		{
			if (this.a[A_1].IsNew)
			{
				return;
			}
			JNSM jnsm = new JNSM(A_1, this);
			this.a = jnsm.a();
			this.a.Insert(A_1, jnsm);
			for (int i = A_1 + 1; i < this.a.Count; i++)
			{
				((JNSM)this.a[i]).a(i);
			}
			JNSN jnsn = this.a(jnsm);
			if (jnsn != null)
			{
				jnsn.a(jnsm);
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x0000C7FF File Offset: 0x0000B7FF
		internal void a(DataRowView A_1)
		{
			this.b = true;
			A_1.EndEdit();
			this.b = false;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x0000C818 File Offset: 0x0000B818
		private JNSN a(JNSM A_1)
		{
			DataRow parentRow = A_1.a().Row.GetParentRow(this.a);
			if (parentRow == null)
			{
				return null;
			}
			return (JNSN)this.a[parentRow];
		}

		// Token: 0x0600037F RID: 895 RVA: 0x0000C854 File Offset: 0x0000B854
		private void a(int A_1, int A_2)
		{
			JNSM jnsm = (JNSM)this.a[A_1];
			this.a.RemoveAt(A_1);
			this.a.Insert(A_2, jnsm);
			jnsm.a(A_2);
			if (A_1 > A_2)
			{
				for (int i = A_2; i <= A_1; i++)
				{
					((JNSM)this.a[i]).a(i);
				}
			}
			else if (A_2 > A_1)
			{
				for (int j = A_1; j <= A_2; j++)
				{
					((JNSM)this.a[j]).a(j);
				}
			}
			this.c(A_2);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0000C8EC File Offset: 0x0000B8EC
		private void c(int A_1)
		{
			JNSM jnsm = (JNSM)this.a[A_1];
			if (jnsm.a() != null)
			{
				if (jnsm.a().a(jnsm) == 0)
				{
					jnsm.b();
					return;
				}
				jnsm.a().b(jnsm);
			}
			JNSN jnsn = this.a(jnsm);
			if (jnsn != null)
			{
				jnsn.a(jnsm);
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0000C946 File Offset: 0x0000B946
		internal void b(JNSN A_1)
		{
			if (!this.a && this.a.Contains(A_1.a()))
			{
				this.a.Remove(A_1.a());
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0000C974 File Offset: 0x0000B974
		internal JNSN a(DataRowView A_1)
		{
			if (this.a.ContainsKey(A_1.Row))
			{
				return (JNSN)this.a[A_1.Row];
			}
			JNSN jnsn = new JNSN(this, A_1);
			object[] array = new object[this.a.ChildColumns.Length];
			for (int i = 0; i < this.a.ParentColumns.Length; i++)
			{
				array[i] = A_1[this.a.ParentColumns[i].ColumnName];
			}
			DataRowView[] array2 = this.a.FindRows(array);
			jnsn.a = array;
			jnsn.a(false);
			foreach (DataRowView value in array2)
			{
				int index = ((IList)this.a).IndexOf(value);
				JNSM a_ = (JNSM)this.a[index];
				jnsn.a(a_);
			}
			jnsn.b();
			this.a.Add(jnsn.a(), jnsn);
			return jnsn;
		}

		// Token: 0x0400009F RID: 159
		internal DataSourceManager a;

		// Token: 0x040000A0 RID: 160
		private DataRelation a;

		// Token: 0x040000A1 RID: 161
		private DataView a;

		// Token: 0x040000A2 RID: 162
		private ArrayList a;

		// Token: 0x040000A3 RID: 163
		private bool a;

		// Token: 0x040000A4 RID: 164
		private Hashtable a;

		// Token: 0x040000A5 RID: 165
		private object a;

		// Token: 0x040000A6 RID: 166
		private bool b;
	}
}
