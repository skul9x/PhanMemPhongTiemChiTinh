using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Threading;

namespace Janus.Data
{
	// Token: 0x02000023 RID: 35
	public class TableListHolderRow : JanusRow
	{
		// Token: 0x06000383 RID: 899 RVA: 0x0000CA75 File Offset: 0x0000BA75
		internal TableListHolderRow(IJanusTable table)
		{
			base.a(true);
			this.a = table;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0000CA8C File Offset: 0x0000BA8C
		internal void a(CultureInfo A_1, JanusFieldBase A_2, object A_3, string A_4, object A_5)
		{
			PropertyDescriptor a_ = this.a(A_2, A_4, A_3);
			JNSA.a(A_1, A_3, a_, A_4, A_5);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0000CAB0 File Offset: 0x0000BAB0
		internal object a(JanusFieldBase A_1, object A_2, string A_3)
		{
			PropertyDescriptor a_ = this.a(A_1, A_3, A_2);
			return JNSA.a(A_2, a_, A_3);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000CAD0 File Offset: 0x0000BAD0
		internal object a(object A_1, string A_2)
		{
			PropertyDescriptor a_ = null;
			if (this.a == null)
			{
				this.a(A_1);
			}
			if (this.a != null)
			{
				a_ = this.a.Find(A_2, true);
			}
			return JNSA.a(A_1, a_, A_2);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000CB0C File Offset: 0x0000BB0C
		private PropertyDescriptor a(JanusFieldBase A_1, string A_2, object A_3)
		{
			if (this.a == null)
			{
				this.a(A_3);
			}
			if (this.a != null)
			{
				if (this.a == null)
				{
					this.a = new Hashtable(base.a().Fields.Count);
				}
				if (A_1 != null && this.a.ContainsKey(A_1))
				{
					return this.a[A_1] as PropertyDescriptor;
				}
				PropertyDescriptor propertyDescriptor = this.a.Find(A_2, true);
				if (propertyDescriptor != null)
				{
					if (A_1 != null)
					{
						this.a.Add(A_1, propertyDescriptor);
					}
					return propertyDescriptor;
				}
			}
			return null;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000CB9C File Offset: 0x0000BB9C
		private void a(object A_1)
		{
			JNSV jnsv = new JNSV(this.a.List, this.DataSourceManager);
			if (jnsv != null)
			{
				this.a = jnsv.a(null);
				return;
			}
			if (A_1 != null)
			{
				this.a = TypeDescriptor.GetProperties(A_1);
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000389 RID: 905 RVA: 0x0000CBE0 File Offset: 0x0000BBE0
		public override JanusTableBase Table
		{
			get
			{
				return (JanusTableBase)this.a;
			}
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000CBED File Offset: 0x0000BBED
		internal new BindableList a()
		{
			return this.a;
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0000CBF5 File Offset: 0x0000BBF5
		internal void a(BindableList A_1)
		{
			if (this.a != A_1)
			{
				this.b(A_1);
			}
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0000CC07 File Offset: 0x0000BC07
		private new bool a()
		{
			return this.a != null && this.a.SupportsChangeNotification && this.a.SupportsChangeNotification;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0000CC2C File Offset: 0x0000BC2C
		protected virtual DataHolderRow AddDataHolderRow(int index)
		{
			if (this.a == null)
			{
				return null;
			}
			if (this.a.Count > index && this.a.List[index] is DataRowView)
			{
				DataRowView dataRowView = (DataRowView)this.a.List[index];
				if (dataRowView.IsNew)
				{
					return null;
				}
			}
			DataHolderRow dataHolderRow = new DataHolderRow(index);
			base.Rows.Insert(index, dataHolderRow);
			dataHolderRow.b();
			DataSourceManager dataSourceManager = this.DataSourceManager;
			if (dataSourceManager != null)
			{
				dataSourceManager.b(dataHolderRow);
			}
			return dataHolderRow;
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0000CCB8 File Offset: 0x0000BCB8
		private void b(BindableList A_1)
		{
			if (this.a.HierarchicalMode == HierarchicalMode.SelfReferencing && (this.ParentRow == null || this.ParentRow.Table != this.Table))
			{
				if (A_1 == null)
				{
					if (this.a != null)
					{
						this.a.f();
						this.a = null;
					}
				}
				else
				{
					this.a = new JNSF(this.DataSourceManager, this.Table, A_1);
					A_1 = new BindableList(this.a.a());
				}
			}
			this.i();
			this.a = A_1;
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					this.AddDataHolderRow(i);
				}
			}
			this.h();
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0000CD70 File Offset: 0x0000BD70
		internal new void a()
		{
			if (this.ParentRow is DataHolderRow)
			{
				DataHolderRow dataHolderRow = (DataHolderRow)this.ParentRow;
				dataHolderRow.c();
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0000CD9C File Offset: 0x0000BD9C
		internal void b()
		{
			for (int i = base.Rows.Count - 1; i >= 0; i--)
			{
				DataHolderRow dataHolderRow = (DataHolderRow)base.Rows[i];
				base.Rows.RemoveAt(i);
				dataHolderRow.e();
				dataHolderRow.Dispose();
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0000CDEC File Offset: 0x0000BDEC
		private new void a(int A_1)
		{
			if (A_1 >= base.Rows.Count)
			{
				return;
			}
			DataHolderRow dataHolderRow = (DataHolderRow)base.Rows[A_1];
			dataHolderRow.d();
			base.Rows.RemoveAt(A_1);
			for (int i = A_1; i < base.Rows.Count; i++)
			{
				((DataHolderRow)base.Rows[i]).a(i);
			}
			dataHolderRow.e();
			dataHolderRow.Dispose();
			this.a();
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0000CE6C File Offset: 0x0000BE6C
		private void b(int A_1)
		{
			if (this.b)
			{
				this.a = A_1;
				return;
			}
			if (A_1 > base.Rows.Count)
			{
				this.d();
				return;
			}
			if (this.a.Count == base.Rows.Count)
			{
				this.d();
				return;
			}
			DataHolderRow dataHolderRow = this.AddDataHolderRow(A_1);
			if (dataHolderRow != null)
			{
				for (int i = A_1 + 1; i < base.Rows.Count; i++)
				{
					((DataHolderRow)base.Rows[i]).a(i);
				}
				if (this.DataSourceManager != null)
				{
					this.DataSourceManager.a(dataHolderRow);
				}
				this.a();
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0000CF11 File Offset: 0x0000BF11
		internal void c(int A_1)
		{
			this.d(A_1);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0000CF1C File Offset: 0x0000BF1C
		private void d(int A_1)
		{
			if (A_1 >= 0 && A_1 < base.Rows.Count)
			{
				DataHolderRow dataHolderRow = (DataHolderRow)base.Rows[A_1];
				dataHolderRow.c();
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0000CF54 File Offset: 0x0000BF54
		protected virtual void ResetAllRows()
		{
			base.Rows.b();
			base.Rows.Clear();
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					this.AddDataHolderRow(i);
				}
			}
			base.Rows.c();
			DataSourceManager dataSourceManager = this.DataSourceManager;
			if (dataSourceManager != null)
			{
				dataSourceManager.Refresh(true);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0000CFB9 File Offset: 0x0000BFB9
		private void c()
		{
			if (this.DataSourceManager != null)
			{
				this.DataSourceManager.a();
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0000CFD0 File Offset: 0x0000BFD0
		private void d()
		{
			this.c();
			if (this.a != null)
			{
				this.a = null;
			}
			this.a = null;
			this.e = true;
			if (this.a)
			{
				return;
			}
			if ((this.a().Count == 0 || base.Rows.Count == 0) && this.ParentRow == null)
			{
				this.ResetAllRows();
				if (this.DataSourceManager != null)
				{
					if (this.ParentRow != null)
					{
						this.DataSourceManager.SourceListReset(this.ParentRow.DataRow, this.Table);
						return;
					}
					this.DataSourceManager.SourceListReset(null, this.Table);
				}
				return;
			}
			Hashtable hashtable = new Hashtable(base.Rows.Count);
			foreach (object obj in ((IEnumerable)base.Rows))
			{
				DataHolderRow dataHolderRow = (DataHolderRow)obj;
				dataHolderRow.a = -2;
				hashtable.Add(dataHolderRow.a(), dataHolderRow);
			}
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < this.a.Count; i++)
			{
				object obj2 = this.a[i];
				JNSI jnsi = obj2 as JNSI;
				if (jnsi != null)
				{
					obj2 = jnsi.c();
				}
				DataRowView dataRowView = obj2 as DataRowView;
				DataHolderRow dataHolderRow2;
				if (dataRowView != null)
				{
					dataHolderRow2 = (DataHolderRow)hashtable[dataRowView.Row];
				}
				else
				{
					dataHolderRow2 = (DataHolderRow)hashtable[obj2];
				}
				if (dataHolderRow2 != null)
				{
					dataHolderRow2.a = i;
					dataHolderRow2.a(i);
					if (jnsi != null)
					{
						dataHolderRow2.a();
					}
				}
				else
				{
					dataHolderRow2 = new DataHolderRow(i);
					dataHolderRow2.a = -1;
					base.Rows.Add(dataHolderRow2);
				}
				arrayList.Add(dataHolderRow2);
			}
			DataSourceManager dataSourceManager = this.DataSourceManager;
			if (dataSourceManager.RowManager != null)
			{
				dataSourceManager.RowManager.SuspendIndex();
			}
			for (int j = base.Rows.Count - 1; j >= 0; j--)
			{
				DataHolderRow dataHolderRow3 = (DataHolderRow)base.Rows[j];
				if (dataHolderRow3.a == -2)
				{
					base.Rows.RemoveAt(j);
					dataHolderRow3.e();
					if (dataSourceManager != null)
					{
						dataSourceManager.c(dataHolderRow3);
					}
					dataHolderRow3.Dispose();
				}
			}
			base.Rows.a(arrayList);
			for (int k = 0; k < base.Rows.Count; k++)
			{
				DataHolderRow dataHolderRow4 = (DataHolderRow)base.Rows[k];
				if (dataHolderRow4.a == -1)
				{
					dataHolderRow4.b();
					if (dataSourceManager != null)
					{
						dataSourceManager.b(dataHolderRow4);
						dataSourceManager.a(dataHolderRow4);
					}
				}
				else
				{
					this.d(k);
				}
			}
			if (dataSourceManager.RowManager != null)
			{
				dataSourceManager.RowManager.ResumeIndex();
			}
			this.a();
			if (this.DataSourceManager != null)
			{
				if (this.ParentRow != null)
				{
					this.DataSourceManager.SourceListReset(this.ParentRow.DataRow, this.Table);
					return;
				}
				this.DataSourceManager.SourceListReset(null, this.Table);
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0000D2EC File Offset: 0x0000C2EC
		internal bool b()
		{
			return this.c;
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0000D2F4 File Offset: 0x0000C2F4
		internal void a(JanusNewDataRow A_1)
		{
			if (this.a != null)
			{
				A_1.a = this.a.a();
				A_1.b = false;
				return;
			}
			if (this.a.BindingList != null)
			{
				this.b = true;
				this.a = true;
				A_1.a = this.a.AddNew();
				this.a = false;
				A_1.b = false;
				this.b = false;
				if (this.e)
				{
					this.d = true;
					this.e = false;
				}
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0000D37C File Offset: 0x0000C37C
		internal int a(JanusNewDataRow A_1, int A_2)
		{
			this.b = true;
			this.a = -1;
			if (!(A_1.a is DataRowView) && !(A_1.a is JanusRowCache))
			{
				A_1.b();
				A_1.a();
			}
			if (this.a.List is JNSN)
			{
				object obj = A_1.a;
				((JNSN)this.a.List).a(A_1.a);
			}
			else
			{
				IEditableObject editableObject = A_1.a as IEditableObject;
				if (editableObject != null)
				{
					this.e = false;
					editableObject.EndEdit();
					if (this.e)
					{
						return this.a;
					}
				}
				this.e = false;
				this.a.EndAddNew(A_1.DataRow);
				if (this.e)
				{
					return this.a;
				}
			}
			this.b = false;
			if (A_1.b)
			{
				if (A_2 < 0)
				{
					this.a = this.a.List.Add(A_1.a);
				}
				else
				{
					if (A_2 > this.a.Count)
					{
						A_2 = this.a.Count;
					}
					this.a.List.Insert(A_2, A_1.a);
					this.a = A_2;
				}
			}
			else if (this.a < 0)
			{
				this.a = this.a.List.IndexOf(A_1.a);
				if (this.a >= this.a.Count)
				{
					this.a = -1;
				}
			}
			if (this.d)
			{
				this.d();
			}
			else if (this.a >= 0)
			{
				bool flag = false;
				this.b(this.a);
				DataHolderRow dataHolderRow = (DataHolderRow)base.Rows[this.a];
				foreach (object obj2 in A_1.a().Fields)
				{
					IJanusField janusField = (IJanusField)obj2;
					JanusFieldBase janusFieldBase = janusField as JanusFieldBase;
					if (janusField.MultipleValues && janusField.BoundMode == ColumnBoundMode.Bound)
					{
						object obj3 = A_1.a(janusFieldBase);
						if (dataHolderRow.DataRow is JanusRowCache)
						{
							JanusRowCollection rows = dataHolderRow.Rows;
							foreach (object obj4 in ((IEnumerable)rows))
							{
								TableListHolderRow tableListHolderRow = (TableListHolderRow)obj4;
								if (tableListHolderRow.a() == janusFieldBase.a())
								{
									tableListHolderRow.b(new BindableList(new List<JanusRowCache>()));
									tableListHolderRow.c = true;
									((JanusRowCache)dataHolderRow.DataRow).a[janusFieldBase.Index] = A_1.a(janusFieldBase);
									flag = true;
								}
							}
						}
						if (obj3 != null)
						{
							janusFieldBase.a(dataHolderRow, obj3);
						}
					}
				}
				if (flag && dataHolderRow != null)
				{
					dataHolderRow.f();
				}
				A_1.a();
				dataHolderRow.b(A_1.a);
				dataHolderRow.a(A_1);
			}
			return this.a;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0000D694 File Offset: 0x0000C694
		internal void e()
		{
			this.i();
			DataSourceManager dataSourceManager = this.DataSourceManager;
			if (dataSourceManager != null)
			{
				this.a = dataSourceManager.a(this.ParentRow, this.Table);
			}
			this.h();
			this.d();
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0000D6D5 File Offset: 0x0000C6D5
		internal void f()
		{
			this.d();
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0000D6DD File Offset: 0x0000C6DD
		internal void b(JanusNewDataRow A_1)
		{
			if (A_1.DataRow != null && this.a != null)
			{
				this.a.CancelAddNew(this.a.List.IndexOf(A_1.DataRow));
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x0000D710 File Offset: 0x0000C710
		private void a(int A_1, int A_2)
		{
			if (A_1 == A_2)
			{
				return;
			}
			DataHolderRow row = (DataHolderRow)base.Rows[A_2];
			base.Rows.RemoveAt(A_2);
			base.Rows.Insert(A_1, row);
			if (A_1 < A_2)
			{
				for (int i = A_1; i <= A_2; i++)
				{
					((DataHolderRow)base.Rows[i]).a(i);
				}
			}
			else if (A_1 > A_2)
			{
				for (int j = A_2; j <= A_1; j++)
				{
					((DataHolderRow)base.Rows[j]).a(j);
				}
			}
			this.d();
		}

		// Token: 0x0600039F RID: 927 RVA: 0x0000D7A4 File Offset: 0x0000C7A4
		private void a(object A_1, ListChangedEventArgs A_2)
		{
			if (this.DataSourceManager != null)
			{
				if (this.DataSourceManager.InvokeRequired)
				{
					JNSB method = new JNSB(this.a);
					this.DataSourceManager.Invoke(method, new object[]
					{
						A_2
					});
					Thread.Sleep(0);
					return;
				}
				this.a(A_2);
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x0000D7FC File Offset: 0x0000C7FC
		private void a(ListChangedEventArgs A_1)
		{
			switch (A_1.ListChangedType)
			{
			case ListChangedType.Reset:
				this.d();
				break;
			case ListChangedType.ItemAdded:
				this.b(A_1.NewIndex);
				return;
			case ListChangedType.ItemDeleted:
				this.a(A_1.NewIndex);
				return;
			case ListChangedType.ItemMoved:
				if (!this.b)
				{
					this.a(A_1.NewIndex, A_1.OldIndex);
					return;
				}
				break;
			case ListChangedType.ItemChanged:
				this.d(A_1.NewIndex);
				return;
			default:
				return;
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0000D874 File Offset: 0x0000C874
		private void g()
		{
			DataSourceManager dataSourceManager = this.DataSourceManager;
			if (this.a == null && dataSourceManager != null)
			{
				this.a(dataSourceManager.a(this.ParentRow, this.Table));
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x0000D8AB File Offset: 0x0000C8AB
		public override bool CanHaveChildren()
		{
			return true;
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0000D8AE File Offset: 0x0000C8AE
		protected override JanusRowCollection CreateChildRows()
		{
			return new JanusRowCollection(this, RowCollectionType.DataRows);
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x0000D8B7 File Offset: 0x0000C8B7
		protected override void RetrieveChildRows()
		{
			this.g();
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000D8BF File Offset: 0x0000C8BF
		internal new object a(int A_1)
		{
			if (this.a != null && A_1 >= 0 && A_1 < this.a.Count)
			{
				return this.a[A_1];
			}
			return null;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000D8E9 File Offset: 0x0000C8E9
		protected override void OnDisposing()
		{
			base.OnDisposing();
			this.a(null);
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0000D8F8 File Offset: 0x0000C8F8
		protected override int CompareTo(JanusRow row)
		{
			return 0;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x0000D8FC File Offset: 0x0000C8FC
		internal JanusDataRow[] a(object A_1)
		{
			foreach (object obj in ((IEnumerable)base.Rows))
			{
				DataHolderRow dataHolderRow = (DataHolderRow)obj;
				if (dataHolderRow.DataRow == A_1)
				{
					return dataHolderRow.a();
				}
				if (dataHolderRow.ChildrenLoaded)
				{
					foreach (object obj2 in ((IEnumerable)dataHolderRow.Rows))
					{
						TableListHolderRow tableListHolderRow = (TableListHolderRow)obj2;
						JanusDataRow[] array = tableListHolderRow.a(A_1);
						if (array != null)
						{
							return array;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x0000D9CC File Offset: 0x0000C9CC
		internal bool a(DataHolderRow A_1, int A_2)
		{
			if (this.a.a())
			{
				this.i();
				try
				{
					this.a.List.RemoveAt(A_2);
					this.a(A_2);
				}
				finally
				{
					this.h();
				}
				DataSourceManager dataSourceManager = this.DataSourceManager;
				if (dataSourceManager != null)
				{
					dataSourceManager.c(A_1);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060003AA RID: 938 RVA: 0x0000DA34 File Offset: 0x0000CA34
		private void h()
		{
			if (this.a())
			{
				this.a.ListChanged += this.a;
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0000DA55 File Offset: 0x0000CA55
		private void i()
		{
			if (this.a())
			{
				this.a.ListChanged -= this.a;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0000DA78 File Offset: 0x0000CA78
		internal void a(JanusRowCache A_1, object[] A_2)
		{
			if (A_1.b != null)
			{
				this.a = new JNSF(this.DataSourceManager, this.Table, null);
				this.a.a(A_1.b, A_2);
				this.a = new BindableList(this.a.a());
			}
			else
			{
				DataHolderRow dataHolderRow = this.ParentRow as DataHolderRow;
				if (dataHolderRow != null && dataHolderRow.a() != null)
				{
					this.a = new BindableList(dataHolderRow.a().a());
				}
				else
				{
					if (A_1.a == null)
					{
						this.a = new BindableList(new List<JanusRowCache>());
					}
					else
					{
						this.a = new BindableList(A_1.a);
					}
					this.c = true;
				}
			}
			A_2[A_1.e()] = this;
			if (A_1.a != null)
			{
				for (int i = 0; i < A_1.a.Count; i++)
				{
					JanusRowCache janusRowCache = A_1.a[i];
					DataHolderRow dataHolderRow2 = this.AddDataHolderRow(i);
					A_2[janusRowCache.e()] = dataHolderRow2;
					if (janusRowCache.a != null)
					{
						dataHolderRow2.LoadChildRows();
						for (int j = 0; j < janusRowCache.a.Count; j++)
						{
							JanusRowCache a_ = janusRowCache.a[j];
							TableListHolderRow tableListHolderRow = dataHolderRow2.Rows[j] as TableListHolderRow;
							tableListHolderRow.a(false);
							tableListHolderRow.a(a_, A_2);
						}
					}
					dataHolderRow2.IsCheckedCore = janusRowCache.b();
				}
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0000DBE8 File Offset: 0x0000CBE8
		protected override void CacheChildRowsCore(DataSourceManager manager, List<JanusRowCache> list)
		{
			if (this.a != null)
			{
				this.a.a(manager, list, base.a());
			}
			bool flag = false;
			foreach (object obj in this.a.Fields)
			{
				IJanusField janusField = (IJanusField)obj;
				if (janusField.MultipleValues)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				foreach (object obj2 in ((IEnumerable)base.Rows))
				{
					JanusRow janusRow = (JanusRow)obj2;
					foreach (object obj3 in ((IEnumerable)janusRow.Rows))
					{
						TableListHolderRow tableListHolderRow = (TableListHolderRow)obj3;
						if (tableListHolderRow.a().IsAuxiliaryTable)
						{
							tableListHolderRow.LoadChildRows();
						}
					}
				}
			}
			base.CacheChildRowsCore(manager, list);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0000DD20 File Offset: 0x0000CD20
		public override bool IsVirtualRow()
		{
			return true;
		}

		// Token: 0x040000A7 RID: 167
		private new JNSF a;

		// Token: 0x040000A8 RID: 168
		private new BindableList a;

		// Token: 0x040000A9 RID: 169
		private new IJanusTable a;

		// Token: 0x040000AA RID: 170
		private new Hashtable a;

		// Token: 0x040000AB RID: 171
		private new PropertyDescriptorCollection a;

		// Token: 0x040000AC RID: 172
		private new bool a;

		// Token: 0x040000AD RID: 173
		private new bool b;

		// Token: 0x040000AE RID: 174
		private bool c;

		// Token: 0x040000AF RID: 175
		private bool d;

		// Token: 0x040000B0 RID: 176
		private new int a;

		// Token: 0x040000B1 RID: 177
		private bool e;
	}
}
