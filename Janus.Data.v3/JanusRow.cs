using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;

namespace Janus.Data
{
	// Token: 0x02000017 RID: 23
	public abstract class JanusRow : IComparable
	{
		// Token: 0x06000130 RID: 304 RVA: 0x000056D0 File Offset: 0x000046D0
		protected JanusRow()
		{
			this.InitializeVariables();
		}

		// Token: 0x06000131 RID: 305 RVA: 0x000056EC File Offset: 0x000046EC
		internal void a(IJanusField A_1, IJanusValueItemCollection A_2)
		{
			this.GetDistinctValuesCore(A_1, A_2);
		}

		// Token: 0x06000132 RID: 306 RVA: 0x000056F8 File Offset: 0x000046F8
		protected virtual void GetDistinctValuesCore(IJanusField field, IJanusValueItemCollection valueList)
		{
			if (this.ChildrenLoaded)
			{
				foreach (object obj in ((IEnumerable)this.Rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.GetDistinctValuesCore(field, valueList);
				}
			}
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000575C File Offset: 0x0000475C
		internal object a(JanusFieldBase A_1, string A_2)
		{
			return this.GetValueOfFieldCore(A_1, A_2);
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00005766 File Offset: 0x00004766
		protected virtual object GetValueOfFieldCore(JanusFieldBase field, string dataMember)
		{
			return null;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005769 File Offset: 0x00004769
		protected virtual void InitializeVariables()
		{
			this.c = true;
			this.b = this.DefaultExpandedValue;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000136 RID: 310 RVA: 0x0000577E File Offset: 0x0000477E
		protected virtual bool DefaultExpandedValue
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000137 RID: 311 RVA: 0x00005781 File Offset: 0x00004781
		public virtual JanusRow ParentRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00005789 File Offset: 0x00004789
		public JanusRowCollection ParentCollection
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005794 File Offset: 0x00004794
		protected void DeleteRowFromCollection()
		{
			if (this.ParentCollection != null)
			{
				JanusRow parentRow = this.ParentRow;
				this.ParentCollection.b(this);
				this.ParentCollection.Remove(this);
				if (parentRow != null)
				{
					parentRow.a(this);
				}
			}
			this.Dispose();
		}

		// Token: 0x0600013A RID: 314 RVA: 0x000057D8 File Offset: 0x000047D8
		internal void a(JanusRow A_1)
		{
			this.OnChildRowDisposed(A_1);
		}

		// Token: 0x0600013B RID: 315 RVA: 0x000057E1 File Offset: 0x000047E1
		protected virtual void OnChildRowDisposed(JanusRow row)
		{
		}

		// Token: 0x0600013C RID: 316 RVA: 0x000057E3 File Offset: 0x000047E3
		internal object a()
		{
			if (this.c == null)
			{
				this.c = this.GetRowKey();
			}
			return this.c;
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000057FF File Offset: 0x000047FF
		protected virtual object GetRowKey()
		{
			return null;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00005802 File Offset: 0x00004802
		public virtual DataSourceManager DataSourceManager
		{
			get
			{
				if (this.ParentRow != null)
				{
					return this.ParentRow.DataSourceManager;
				}
				return null;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005819 File Offset: 0x00004819
		internal void a(bool A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000140 RID: 320 RVA: 0x00005822 File Offset: 0x00004822
		public virtual JanusTableBase Table
		{
			get
			{
				if (this.ParentRow != null)
				{
					return this.ParentRow.Table;
				}
				return null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00005839 File Offset: 0x00004839
		public virtual object DataRow
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000583C File Offset: 0x0000483C
		internal IJanusTable a()
		{
			return this.Table;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00005844 File Offset: 0x00004844
		public JanusRowCollection Rows
		{
			get
			{
				this.LoadChildRows();
				return this.b;
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00005852 File Offset: 0x00004852
		public int PositionOfChild(JanusRow row)
		{
			return row.RowManagerPosition;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000585A File Offset: 0x0000485A
		public void LoadChildRows()
		{
			if (this.b == null)
			{
				this.b = this.a();
				if (this.b != null && this.a)
				{
					this.RetrieveChildRows();
				}
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00005886 File Offset: 0x00004886
		internal bool a()
		{
			return this.b != null;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00005894 File Offset: 0x00004894
		public virtual bool ChildrenLoaded
		{
			get
			{
				return this.a();
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000148 RID: 328 RVA: 0x0000589C File Offset: 0x0000489C
		public virtual JanusGroupBase Group
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x000058A0 File Offset: 0x000048A0
		public bool IsDescendentOf(JanusRow row)
		{
			for (JanusRow janusRow = this; janusRow != null; janusRow = janusRow.ParentRow)
			{
				if (janusRow == row)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x000058C4 File Offset: 0x000048C4
		public void EnsureVisible()
		{
			for (JanusRow parentRow = this.ParentRow; parentRow != null; parentRow = parentRow.ParentRow)
			{
				parentRow.Expanded = true;
			}
		}

		// Token: 0x0600014B RID: 331 RVA: 0x000058EB File Offset: 0x000048EB
		private JanusRowCollection a()
		{
			if (this.CanHaveChildren())
			{
				return this.CreateChildRows();
			}
			return null;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005900 File Offset: 0x00004900
		internal JanusRow a(object A_1, IJanusTable A_2)
		{
			if (this.ChildrenLoaded && this.Rows != null)
			{
				if (this.b.a() == RowCollectionType.DataRows && this.a() == A_2)
				{
					object a_ = A_1;
					if (A_1 is DataRowView)
					{
						a_ = ((DataRowView)A_1).Row;
					}
					JanusRow janusRow = this.b.a(a_);
					if (janusRow != null)
					{
						return janusRow;
					}
					if (!this.Table.k())
					{
						return null;
					}
				}
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow2 = (JanusRow)obj;
					JanusRow janusRow3 = janusRow2.a(A_1, A_2);
					if (janusRow3 != null)
					{
						return janusRow3;
					}
				}
			}
			return null;
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000059D4 File Offset: 0x000049D4
		internal void a(JanusRowCollection A_1)
		{
			this.a = A_1;
			if (A_1 != null)
			{
				this.a = A_1.ParentRow;
				return;
			}
			this.a = null;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000059F4 File Offset: 0x000049F4
		public virtual void Dispose()
		{
			this.OnDisposing();
			this.OnDisposed();
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00005A04 File Offset: 0x00004A04
		protected void DisposeChildRows()
		{
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.Dispose();
					janusRow.a = null;
					janusRow.a = null;
				}
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00005A74 File Offset: 0x00004A74
		protected virtual void OnDisposing()
		{
			this.DisposeChildRows();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00005A7C File Offset: 0x00004A7C
		protected virtual void OnDisposed()
		{
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005A7E File Offset: 0x00004A7E
		public virtual bool CanHaveChildren()
		{
			return false;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005A81 File Offset: 0x00004A81
		protected virtual JanusRowCollection CreateChildRows()
		{
			return null;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00005A84 File Offset: 0x00004A84
		protected virtual void RetrieveChildRows()
		{
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00005A86 File Offset: 0x00004A86
		protected virtual int CompareTo(JanusRow row)
		{
			return 1;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005A89 File Offset: 0x00004A89
		protected virtual int CompareRowValue(object o)
		{
			return 1;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00005A8C File Offset: 0x00004A8C
		int IComparable.CompareTo(object o)
		{
			JanusRow janusRow = o as JanusRow;
			if (janusRow != null)
			{
				return this.CompareTo(janusRow);
			}
			return this.CompareRowValue(o);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00005AB4 File Offset: 0x00004AB4
		internal virtual void RefreshSort(JanusTableBase table)
		{
			if (this.b != null)
			{
				if (table == null || table == this.Table)
				{
					if (this.b.a())
					{
						this.b.a();
					}
					else
					{
						this.b.a(true);
					}
				}
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.RefreshSort(table);
				}
			}
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005B48 File Offset: 0x00004B48
		internal void a(JanusTableBase A_1)
		{
			this.RefreshGroupsCore(A_1);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005B54 File Offset: 0x00004B54
		protected virtual void RefreshGroupsCore(JanusTableBase table)
		{
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.RefreshGroupsCore(table);
				}
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005BB8 File Offset: 0x00004BB8
		protected void RefreshChildRows()
		{
			this.DisposeChildRows();
			this.b = null;
			this.LoadChildRows();
			this.a(this, RowChangeType.ChildRowReset);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005BD5 File Offset: 0x00004BD5
		internal bool a(JanusRow A_1)
		{
			return this.ShouldContainRow(A_1);
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005BDE File Offset: 0x00004BDE
		protected virtual bool ShouldContainRow(JanusRow row)
		{
			return true;
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00005BE1 File Offset: 0x00004BE1
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00005BE9 File Offset: 0x00004BE9
		public bool Expanded
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (!this.b())
					{
						return;
					}
					this.b = value;
					this.OnExpandedChanged();
				}
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005C0C File Offset: 0x00004C0C
		private bool b()
		{
			if (!this.CanHaveChildren())
			{
				return false;
			}
			DataSourceManager dataSourceManager = this.DataSourceManager;
			return dataSourceManager == null || dataSourceManager.a(this);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005C38 File Offset: 0x00004C38
		protected virtual void OnExpandedChanged()
		{
			if (!this.d)
			{
				this.a(this, RowChangeType.ExpandedChanged);
			}
			DataSourceManager dataSourceManager = this.DataSourceManager;
			if (dataSourceManager != null)
			{
				dataSourceManager.b(this);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00005C66 File Offset: 0x00004C66
		// (set) Token: 0x06000163 RID: 355 RVA: 0x00005C6E File Offset: 0x00004C6E
		public object Tag
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00005C77 File Offset: 0x00004C77
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00005C7F File Offset: 0x00004C7F
		public bool Visible
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.a(this, RowChangeType.VisibleChanged);
				}
			}
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00005C99 File Offset: 0x00004C99
		public virtual bool IsVirtualRow()
		{
			return false;
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00005C9C File Offset: 0x00004C9C
		public virtual bool IsRowVisible()
		{
			if (this.c)
			{
				JanusRow parentRow = this.ParentRow;
				while (parentRow != null && !(parentRow is JanusRootRow))
				{
					if (!parentRow.Visible || !parentRow.Expanded)
					{
						return false;
					}
					parentRow = parentRow.ParentRow;
				}
				return true;
			}
			return false;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00005CE1 File Offset: 0x00004CE1
		public JanusRow NextSibling
		{
			get
			{
				if (this.ParentRow != null)
				{
					return this.ParentRow.a(this);
				}
				return null;
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00005CF9 File Offset: 0x00004CF9
		protected virtual JanusRow[] GetPreListRows()
		{
			return null;
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00005CFC File Offset: 0x00004CFC
		protected virtual JanusRow[] GetPostListRows()
		{
			return null;
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00005D00 File Offset: 0x00004D00
		public JanusRow LastChild
		{
			get
			{
				if (this.CanHaveChildren())
				{
					JanusRow[] array = this.GetPostListRows();
					if (array != null && array.Length > 0)
					{
						return array[array.Length - 1];
					}
					if (this.Rows != null && this.Rows.Count > 0)
					{
						return this.Rows[this.Rows.Count - 1];
					}
					array = this.GetPreListRows();
					if (array != null && array.Length > 0)
					{
						return array[array.Length - 1];
					}
				}
				return null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00005D78 File Offset: 0x00004D78
		public JanusRow LastVisibleChild
		{
			get
			{
				if (this.CanHaveChildren())
				{
					JanusRow[] array = this.GetPostListRows();
					if (array != null && array.Length > 0)
					{
						for (int i = array.Length - 1; i >= 0; i--)
						{
							if (array[i].Visible)
							{
								return array[i];
							}
						}
					}
					if (this.Rows != null)
					{
						for (int j = this.Rows.Count - 1; j >= 0; j--)
						{
							if (this.Rows[j].Visible)
							{
								return this.Rows[j];
							}
						}
					}
					array = this.GetPreListRows();
					if (array != null && array.Length > 0)
					{
						for (int k = array.Length - 1; k >= 0; k--)
						{
							if (array[k].Visible)
							{
								return array[k];
							}
						}
					}
				}
				return null;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00005E2D File Offset: 0x00004E2D
		public JanusRow LastChildLoaded
		{
			get
			{
				if (this.ChildrenLoaded)
				{
					return this.LastChild;
				}
				return null;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00005E40 File Offset: 0x00004E40
		public JanusRow FirstChild
		{
			get
			{
				if (this.CanHaveChildren())
				{
					JanusRow[] array = this.GetPreListRows();
					if (array != null && array.Length > 0)
					{
						return array[0];
					}
					if (this.Rows != null && this.Rows.Count > 0)
					{
						return this.Rows[0];
					}
					array = this.GetPostListRows();
					if (array != null && array.Length > 0)
					{
						return array[0];
					}
				}
				return null;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600016F RID: 367 RVA: 0x00005EA1 File Offset: 0x00004EA1
		public JanusRow FirstChildLoaded
		{
			get
			{
				if (this.ChildrenLoaded)
				{
					return this.FirstChild;
				}
				return null;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00005EB4 File Offset: 0x00004EB4
		public JanusRow PreviousRowLoaded
		{
			get
			{
				JanusRow janusRow = this.PreviousSibling;
				if (janusRow != null)
				{
					for (JanusRow lastChildLoaded = janusRow.LastChildLoaded; lastChildLoaded != null; lastChildLoaded = janusRow.LastChildLoaded)
					{
						janusRow = lastChildLoaded;
					}
					return janusRow;
				}
				if (!(this.ParentRow is JanusRootRow))
				{
					return this.ParentRow;
				}
				return null;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00005EF8 File Offset: 0x00004EF8
		public JanusRow PreviousRow
		{
			get
			{
				JanusRow janusRow = this.PreviousSibling;
				if (janusRow != null)
				{
					for (JanusRow lastChild = janusRow.LastChild; lastChild != null; lastChild = janusRow.LastChild)
					{
						janusRow = lastChild;
					}
					return janusRow;
				}
				if (!(this.ParentRow is JanusRootRow))
				{
					return this.ParentRow;
				}
				return null;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00005F3C File Offset: 0x00004F3C
		public JanusRow NextRowLoaded
		{
			get
			{
				JanusRow janusRow = this.FirstChildLoaded;
				if (janusRow == null)
				{
					JanusRow janusRow2 = this;
					while (janusRow2 != null && janusRow == null)
					{
						janusRow = janusRow2.NextSibling;
						janusRow2 = janusRow2.ParentRow;
					}
				}
				return janusRow;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000173 RID: 371 RVA: 0x00005F6C File Offset: 0x00004F6C
		public JanusRow NextRow
		{
			get
			{
				JanusRow janusRow = this.FirstChild;
				if (janusRow == null)
				{
					JanusRow janusRow2 = this;
					while (janusRow2 != null && janusRow == null)
					{
						janusRow = janusRow2.NextSibling;
						janusRow2 = janusRow2.ParentRow;
					}
				}
				return janusRow;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00005F9C File Offset: 0x00004F9C
		internal JanusRow a(JanusRow A_1)
		{
			if (A_1.ParentRow != this)
			{
				throw new InvalidOperationException();
			}
			int num = this.Rows.IndexOf(A_1);
			if (num < 0 || num >= this.Rows.Count)
			{
				JanusRow[] array = this.GetPreListRows();
				num = -1;
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] == A_1)
						{
							num = i;
							break;
						}
					}
					if (num != -1)
					{
						if (num != array.Length - 1)
						{
							return array[num + 1];
						}
						if (this.Rows.Count != 0)
						{
							return this.Rows[0];
						}
						array = this.GetPostListRows();
						if (array == null || array.Length == 0)
						{
							return null;
						}
						return array[0];
					}
				}
				array = this.GetPostListRows();
				if (array != null)
				{
					num = -1;
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j] == A_1)
						{
							num = j;
							break;
						}
					}
					if (num != -1 && num + 1 < array.Length)
					{
						return array[num + 1];
					}
				}
				return null;
			}
			num++;
			if (num < this.Rows.Count)
			{
				return this.Rows[num];
			}
			JanusRow[] postListRows = this.GetPostListRows();
			if (postListRows != null && postListRows.Length > 0)
			{
				return postListRows[0];
			}
			return null;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000060B0 File Offset: 0x000050B0
		internal JanusRow b(JanusRow A_1)
		{
			if (A_1.ParentRow != this)
			{
				throw new InvalidOperationException();
			}
			int num = this.Rows.IndexOf(A_1);
			if (num < 0 || num >= this.Rows.Count)
			{
				JanusRow[] array = this.GetPostListRows();
				num = -1;
				if (array != null)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i] == A_1)
						{
							num = i;
							break;
						}
					}
					if (num != -1)
					{
						if (num != 0)
						{
							return array[num - 1];
						}
						if (this.Rows.Count != 0)
						{
							return this.Rows[this.Rows.Count - 1];
						}
						array = this.GetPreListRows();
						if (array == null || array.Length == 0)
						{
							return null;
						}
						return array[array.Length - 1];
					}
				}
				array = this.GetPreListRows();
				if (array != null)
				{
					num = -1;
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j] == A_1)
						{
							num = j;
							break;
						}
					}
					if (num != -1 && num > 0)
					{
						return array[num - 1];
					}
				}
				return null;
			}
			num--;
			if (num >= 0)
			{
				return this.Rows[num];
			}
			JanusRow[] preListRows = this.GetPreListRows();
			if (preListRows != null && preListRows.Length > 0)
			{
				return preListRows[preListRows.Length - 1];
			}
			return null;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000061C3 File Offset: 0x000051C3
		public JanusRow PreviousSibling
		{
			get
			{
				if (this.ParentRow != null)
				{
					return this.ParentRow.b(this);
				}
				return null;
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000061DB File Offset: 0x000051DB
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000178 RID: 376 RVA: 0x000061E4 File Offset: 0x000051E4
		public virtual int RowManagerPosition
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000179 RID: 377 RVA: 0x000061EC File Offset: 0x000051EC
		public virtual JanusNewRowPosition NewRowPosition
		{
			get
			{
				return JanusNewRowPosition.None;
			}
		}

		// Token: 0x0600017A RID: 378 RVA: 0x000061F0 File Offset: 0x000051F0
		public JanusRow[] GetLoadedDataRows(JanusTableBase table)
		{
			ArrayList arrayList = new ArrayList();
			this.a(table, arrayList, false, false, true);
			JanusRow[] array = new JanusRow[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006222 File Offset: 0x00005222
		public JanusRow[] GetDataRows(JanusTableBase table)
		{
			return this.GetDataRows(table, false);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000622C File Offset: 0x0000522C
		internal JanusRow[] a(JanusTableBase A_1, bool A_2, bool A_3, bool A_4)
		{
			ArrayList arrayList = new ArrayList();
			this.a(A_1, arrayList, A_2, A_3, A_4);
			JanusRow[] array = new JanusRow[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006260 File Offset: 0x00005260
		public JanusRow[] GetDataRows(JanusTableBase table, bool includeFilteredRows)
		{
			ArrayList arrayList = new ArrayList();
			this.a(table, arrayList, true, includeFilteredRows, true);
			JanusRow[] array = new JanusRow[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006294 File Offset: 0x00005294
		private JanusRow[] a(JanusTableBase A_1, JanusConditionBase A_2, bool A_3)
		{
			JanusRow[] array = this.a(A_1, true, false, A_3);
			if (A_2 == null)
			{
				return array;
			}
			ArrayList arrayList = new ArrayList();
			foreach (JanusRow janusRow in array)
			{
				if (A_2.a(janusRow))
				{
					arrayList.Add(janusRow);
				}
			}
			array = new JanusRow[arrayList.Count];
			for (int j = 0; j < arrayList.Count; j++)
			{
				array[j] = (JanusRow)arrayList[j];
			}
			return array;
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00006311 File Offset: 0x00005311
		public JanusRow[] GetDataRows(JanusTableBase table, JanusConditionBase condition)
		{
			return this.a(table, condition, true);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x0000631C File Offset: 0x0000531C
		internal void a()
		{
			this.OnEvaluateVisibility();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00006324 File Offset: 0x00005324
		protected virtual void OnEvaluateVisibility()
		{
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006328 File Offset: 0x00005328
		private void a(JanusTableBase A_1, ArrayList A_2, bool A_3, bool A_4, bool A_5)
		{
			JanusRowCollection rows;
			if (A_3)
			{
				rows = this.Rows;
			}
			else
			{
				rows = this.b;
			}
			if (rows != null)
			{
				foreach (object obj in ((IEnumerable)rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					if (A_4 || janusRow.Visible)
					{
						if (janusRow is JanusDataRow && janusRow.Table == A_1)
						{
							A_2.Add(janusRow);
							if (janusRow.Table.a(A_1))
							{
								janusRow.a(A_1, A_2, A_3, A_4, A_5);
							}
							else if (janusRow.a().HierarchicalMode != HierarchicalMode.UseChildTables && A_5)
							{
								janusRow.a(A_1, A_2, A_3, A_4, A_5);
							}
						}
						else
						{
							janusRow.a(A_1, A_2, A_3, A_4, A_5);
						}
					}
				}
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00006404 File Offset: 0x00005404
		public virtual void ExpandGroups(JanusGroupBase group)
		{
			if (this.Rows != null)
			{
				foreach (object obj in ((IEnumerable)this.Rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.ExpandGroups(group);
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006468 File Offset: 0x00005468
		public virtual object GetValue(JanusFieldBase field)
		{
			if (field != null)
			{
				return this.GetValue(((IJanusField)field).DataMember);
			}
			return null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000647B File Offset: 0x0000547B
		public virtual object GetValue(string dataMember)
		{
			if (this.DataRow != null)
			{
				return JNSA.a(this.DataRow, null, dataMember);
			}
			return null;
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006494 File Offset: 0x00005494
		public virtual void SetValue(JanusFieldBase field, object newValue)
		{
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006496 File Offset: 0x00005496
		public virtual void SetValue(JanusFieldBase field, string dataMember, object newValue)
		{
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00006498 File Offset: 0x00005498
		public virtual void SetValue(string dataMember, object newValue)
		{
			this.SetValue(null, dataMember, newValue);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x000064A4 File Offset: 0x000054A4
		public virtual void BeginEdit()
		{
			IEditableObject editableObject = this.DataRow as IEditableObject;
			if (editableObject != null)
			{
				editableObject.BeginEdit();
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x000064C8 File Offset: 0x000054C8
		public virtual void EndEdit()
		{
			IEditableObject editableObject = this.DataRow as IEditableObject;
			if (editableObject != null)
			{
				editableObject.EndEdit();
			}
		}

		// Token: 0x0600018B RID: 395 RVA: 0x000064EC File Offset: 0x000054EC
		public virtual void CancelEdit()
		{
			IEditableObject editableObject = this.DataRow as IEditableObject;
			if (editableObject != null)
			{
				editableObject.CancelEdit();
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000650E File Offset: 0x0000550E
		public virtual bool CanDelete()
		{
			return false;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00006511 File Offset: 0x00005511
		public virtual void Delete()
		{
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006513 File Offset: 0x00005513
		internal void a(JanusRow A_1, RowChangeType A_2)
		{
			this.OnRowChange(A_1, A_2);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000651D File Offset: 0x0000551D
		protected virtual void OnRowChange(JanusRow row, RowChangeType change)
		{
			if (this.ParentRow != null && !this.ParentRow.IsLoading())
			{
				this.ParentRow.OnRowChange(row, change);
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00006541 File Offset: 0x00005541
		public bool IsLoading()
		{
			return this.a() && this.Rows.IsLoading();
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006558 File Offset: 0x00005558
		public JanusRow[] GetChildRows()
		{
			ArrayList arrayList = new ArrayList();
			JanusRow[] array = this.GetPreListRows();
			if (array != null)
			{
				foreach (JanusRow value in array)
				{
					arrayList.Add(value);
				}
			}
			if (this.Rows != null)
			{
				foreach (object obj in ((IEnumerable)this.Rows))
				{
					JanusRow value2 = (JanusRow)obj;
					arrayList.Add(value2);
				}
			}
			array = this.GetPostListRows();
			if (array != null)
			{
				foreach (JanusRow value3 in array)
				{
					arrayList.Add(value3);
				}
			}
			JanusRow[] array4 = new JanusRow[arrayList.Count];
			arrayList.CopyTo(array4);
			return array4;
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000663C File Offset: 0x0000563C
		public virtual void FillList(List<JanusRow> list, bool childRowsOnly)
		{
			if (this.Visible)
			{
				if (!this.IsVirtualRow() && !childRowsOnly)
				{
					list.Add(this);
				}
				if (this.Expanded)
				{
					JanusRow[] array = this.GetPreListRows();
					if (array != null)
					{
						foreach (JanusRow janusRow in array)
						{
							janusRow.FillList(list, false);
						}
					}
					JanusRowCollection rows = this.Rows;
					foreach (object obj in ((IEnumerable)rows))
					{
						JanusRow janusRow2 = (JanusRow)obj;
						janusRow2.FillList(list, false);
					}
					array = this.GetPostListRows();
					if (array != null)
					{
						foreach (JanusRow janusRow3 in array)
						{
							janusRow3.FillList(list, false);
						}
					}
				}
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00006728 File Offset: 0x00005728
		public object GetTotal(JanusGroupTotalBase groupTotal)
		{
			return this.GetTotal((JanusFieldBase)((IJanusGroupTotal)groupTotal).Field, ((IJanusGroupTotal)groupTotal).AggregateFunction, (JanusConditionBase)((IJanusGroupTotal)groupTotal).Condition);
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006759 File Offset: 0x00005759
		public object GetTotal(JanusFieldBase field, AggregateFunction aggregateFunction)
		{
			return this.GetTotal(field, aggregateFunction, null);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00006764 File Offset: 0x00005764
		public virtual object GetTotal(JanusFieldBase field, AggregateFunction aggregateFunction, JanusConditionBase condition)
		{
			if (field == null)
			{
				return null;
			}
			bool a_ = ((IJanusField)field).Table.SelfReferencingSettings.AggregationMode == SelfReferencingAggregationMode.AllRows;
			JanusRow[] a_2 = this.a((JanusTableBase)((IJanusField)field).Table, condition, a_);
			return JanusRow.a(field, aggregateFunction, a_2);
		}

		// Token: 0x06000196 RID: 406 RVA: 0x000067A8 File Offset: 0x000057A8
		internal static object a(JanusFieldBase A_0, AggregateFunction A_1, JanusRow[] A_2)
		{
			if (A_1 == AggregateFunction.None)
			{
				return null;
			}
			if (A_0 == null && A_1 != AggregateFunction.Count)
			{
				return null;
			}
			decimal num = 0m;
			int num2 = 0;
			switch (A_1)
			{
			case AggregateFunction.Count:
				return A_2.Length;
			case AggregateFunction.Sum:
				foreach (JanusRow a_ in A_2)
				{
					object obj = A_0.a(a_);
					if (JNSA.b(obj))
					{
						num += Convert.ToDecimal(obj);
					}
				}
				return num;
			case AggregateFunction.Average:
				foreach (JanusDataRow a_2 in A_2)
				{
					object obj = A_0.a(a_2);
					if (JNSA.b(obj))
					{
						num += Convert.ToDecimal(obj);
						num2++;
					}
				}
				if (num2 > 0)
				{
					return (double)num / (double)num2;
				}
				return null;
			case AggregateFunction.Min:
			{
				object obj2 = null;
				foreach (JanusDataRow a_3 in A_2)
				{
					object obj = A_0.a(a_3);
					if (!JNSA.c(obj))
					{
						if (obj2 == null)
						{
							obj2 = obj;
						}
						else if (A_0.b(obj2, obj) > 0)
						{
							obj2 = obj;
						}
					}
				}
				return obj2;
			}
			case AggregateFunction.Max:
			{
				object obj3 = null;
				foreach (JanusDataRow a_4 in A_2)
				{
					object obj = A_0.a(a_4);
					if (!JNSA.c(obj))
					{
						if (obj3 == null)
						{
							obj3 = obj;
						}
						else if (A_0.b(obj3, obj) < 0)
						{
							obj3 = obj;
						}
					}
				}
				return obj3;
			}
			case AggregateFunction.StdDeviation:
			{
				double num3 = 0.0;
				double num4 = 0.0;
				foreach (JanusRow a_5 in A_2)
				{
					object obj = A_0.a(a_5);
					if (JNSA.b(obj))
					{
						double num5 = Convert.ToDouble(obj);
						num4 += num5;
						num3 += num5 * num5;
						num2++;
					}
				}
				if (num2 > 1)
				{
					return Math.Sqrt(((double)num2 * num3 - num4 * num4) / (double)(num2 * (num2 - 1)));
				}
				return null;
			}
			case AggregateFunction.ValueCount:
				foreach (JanusDataRow a_6 in A_2)
				{
					object obj = A_0.a(a_6);
					if (!JNSA.c(obj))
					{
						num2++;
					}
				}
				return num2;
			default:
				return null;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006A00 File Offset: 0x00005A00
		public virtual void RefreshFilter(JanusTableBase table)
		{
			if (this.Table == table && this.Table.k())
			{
				this.LoadChildRows();
				if (this.b == null)
				{
					goto IL_13B;
				}
				using (IEnumerator enumerator = ((IEnumerable)this.Rows).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						JanusRow janusRow = (JanusRow)obj;
						janusRow.RefreshFilter(table);
					}
					goto IL_13B;
				}
			}
			if (this.Table == table)
			{
				if (this.b == null)
				{
					goto IL_13B;
				}
				using (IEnumerator enumerator2 = ((IEnumerable)this.Rows).GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JanusRow janusRow2 = (JanusRow)obj2;
						janusRow2.RefreshFilter(table);
					}
					goto IL_13B;
				}
			}
			if (this.Table != table && this.Table.a(table) && (((IJanusTable)table).FilterParentRows || this.b != null))
			{
				this.LoadChildRows();
				if (this.b != null)
				{
					foreach (object obj3 in ((IEnumerable)this.Rows))
					{
						JanusRow janusRow3 = (JanusRow)obj3;
						janusRow3.RefreshFilter(table);
					}
				}
			}
			IL_13B:
			this.a();
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00006B78 File Offset: 0x00005B78
		public JanusRow RootRow
		{
			get
			{
				if (this.ParentRow != null)
				{
					return this.ParentRow.RootRow;
				}
				return this;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00006B8F File Offset: 0x00005B8F
		// (set) Token: 0x0600019A RID: 410 RVA: 0x00006B97 File Offset: 0x00005B97
		public object ExternalData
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

		// Token: 0x0600019B RID: 411 RVA: 0x00006BA0 File Offset: 0x00005BA0
		public virtual void CollapseDataRows(JanusTableBase table)
		{
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.CollapseDataRows(table);
				}
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00006C04 File Offset: 0x00005C04
		public virtual void ExpandDataRows(JanusTableBase table)
		{
			if (this.Table.a())
			{
				return;
			}
			this.d = true;
			this.Expanded = true;
			this.d = false;
			if (table == this.Table && !this.Table.k() && !(this is JanusTableRow))
			{
				return;
			}
			if (this.Rows != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.ExpandDataRows(table);
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00006CA8 File Offset: 0x00005CA8
		public virtual int RecordPosition
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00006CAB File Offset: 0x00005CAB
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00006CB3 File Offset: 0x00005CB3
		public virtual bool IsCheckedCore
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00006CBC File Offset: 0x00005CBC
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x00006CD8 File Offset: 0x00005CD8
		public bool IsChecked
		{
			get
			{
				if (this.CheckedDependsOnChild())
				{
					return this.CheckedState == CheckedState.Checked;
				}
				return this.IsCheckedCore;
			}
			set
			{
				this.IsCheckedCore = value;
				if (this.CheckedDependsOnChild() && this.Rows != null)
				{
					foreach (object obj in ((IEnumerable)this.Rows))
					{
						JanusRow janusRow = (JanusRow)obj;
						if (janusRow.Visible)
						{
							janusRow.IsChecked = value;
						}
					}
				}
			}
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006D50 File Offset: 0x00005D50
		internal JanusTableRow a()
		{
			JanusRow janusRow = this;
			while (janusRow != null && !(janusRow is JanusTableRow))
			{
				janusRow = janusRow.ParentRow;
			}
			return (JanusTableRow)janusRow;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00006D79 File Offset: 0x00005D79
		internal void a(JanusGroupBase A_1)
		{
			this.CollapseGroupRowsCore(A_1);
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00006D84 File Offset: 0x00005D84
		protected virtual void CollapseGroupRowsCore(JanusGroupBase group)
		{
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.CollapseGroupRowsCore(group);
				}
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006DE8 File Offset: 0x00005DE8
		internal void b(JanusGroupBase A_1)
		{
			this.ExpandGroupRowsCore(A_1);
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00006DF4 File Offset: 0x00005DF4
		protected virtual void ExpandGroupRowsCore(JanusGroupBase group)
		{
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.ExpandGroupRowsCore(group);
				}
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00006E58 File Offset: 0x00005E58
		public bool HasChildren()
		{
			if (!this.CanHaveChildren())
			{
				return false;
			}
			if (this.ChildrenLoaded)
			{
				if (this.Rows.a() == RowCollectionType.TableRows)
				{
					foreach (object obj in ((IEnumerable)this.Rows))
					{
						JanusRow janusRow = (JanusRow)obj;
						if (!janusRow.Table.a())
						{
							if (janusRow.HasChildren())
							{
								return true;
							}
							JanusRow[] array = janusRow.GetPreListRows();
							if (array != null && array.Length > 0)
							{
								return true;
							}
							array = janusRow.GetPostListRows();
							if (array != null && array.Length > 0)
							{
								return true;
							}
						}
					}
					return false;
				}
				foreach (object obj2 in ((IEnumerable)this.Rows))
				{
					JanusRow janusRow2 = (JanusRow)obj2;
					if (janusRow2.Visible)
					{
						return true;
					}
				}
				return false;
			}
			return true;
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00006F7C File Offset: 0x00005F7C
		private CheckedState a()
		{
			if (this.Rows != null)
			{
				if (this.Rows.VisibleCount != 0)
				{
					CheckedState checkedState = CheckedState.Mixed;
					bool flag = false;
					for (int i = 0; i < this.Rows.Count; i++)
					{
						if (this.b[i].Visible)
						{
							CheckedState checkedState2 = this.b[i].CheckedState;
							if (flag)
							{
								if (checkedState2 != checkedState)
								{
									return CheckedState.Mixed;
								}
							}
							else
							{
								flag = true;
								checkedState = checkedState2;
							}
						}
					}
					return checkedState;
				}
				if (this.IsCheckedCore)
				{
					return CheckedState.Checked;
				}
				return CheckedState.Unchecked;
			}
			else
			{
				if (this.IsCheckedCore)
				{
					return CheckedState.Checked;
				}
				return CheckedState.Unchecked;
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00007004 File Offset: 0x00006004
		protected virtual bool CheckedDependsOnChild()
		{
			DataSourceManager dataSourceManager = this.DataSourceManager;
			return dataSourceManager != null && dataSourceManager.CheckedBehavior == CheckedBehavior.CheckChildRows;
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00007027 File Offset: 0x00006027
		internal void a(DataSourceManager A_1, JanusRowCache A_2)
		{
			this.LoadTreeCacheLightCore(A_1, A_2);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00007034 File Offset: 0x00006034
		protected virtual void LoadTreeCacheLightCore(DataSourceManager manager, JanusRowCache cacheRow)
		{
			this.b = cacheRow.c();
			this.c = cacheRow.a();
			if (cacheRow.a != null)
			{
				JanusRowCollection rows = this.Rows;
				if (rows != null)
				{
					rows.a(manager, cacheRow.a);
				}
			}
			this.IsChecked = cacheRow.b();
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00007084 File Offset: 0x00006084
		internal void a(DataSourceManager A_1, JanusRowCache A_2, object[] A_3)
		{
			this.LoadTreeCacheRowsCore(A_1, A_2, A_3);
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001AD RID: 429 RVA: 0x0000708F File Offset: 0x0000608F
		protected virtual bool IsTreeRow
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00007092 File Offset: 0x00006092
		protected virtual bool LoadIsChecked
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00007098 File Offset: 0x00006098
		protected virtual void LoadTreeCacheRowsCore(DataSourceManager manager, JanusRowCache cacheRow, object[] dataRowReferences)
		{
			if (this.IsTreeRow)
			{
				this.b = cacheRow.c();
				this.c = cacheRow.a();
			}
			if (this.LoadIsChecked)
			{
				this.e = cacheRow.b();
			}
			this.a(false);
			if (cacheRow.a != null)
			{
				JanusRowCollection rows = this.Rows;
				if (rows.a() == RowCollectionType.CustomGroupRows)
				{
					rows.Clear();
				}
				if (rows != null)
				{
					rows.a(manager, cacheRow.a, dataRowReferences);
				}
			}
			this.a(true);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007116 File Offset: 0x00006116
		internal int a()
		{
			return this.b;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000711E File Offset: 0x0000611E
		internal void a(DataSourceManager A_1, List<JanusRowCache> A_2)
		{
			this.CacheRowCore(A_1, A_2);
			this.CacheChildRowsCore(A_1, A_2);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007130 File Offset: 0x00006130
		protected virtual void CacheRowCore(DataSourceManager manager, List<JanusRowCache> list)
		{
			JanusRowCache janusRowCache = manager.a(this);
			janusRowCache.f(list.Count);
			this.b = janusRowCache.e();
			list.Add(janusRowCache);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00007164 File Offset: 0x00006164
		protected virtual void CacheChildRowsCore(DataSourceManager manager, List<JanusRowCache> list)
		{
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.Rows))
				{
					JanusRow janusRow = (JanusRow)obj;
					janusRow.a(manager, list);
				}
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x000071C8 File Offset: 0x000061C8
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x000071E4 File Offset: 0x000061E4
		public CheckedState CheckedState
		{
			get
			{
				if (this.CheckedDependsOnChild())
				{
					return this.a();
				}
				if (this.IsCheckedCore)
				{
					return CheckedState.Checked;
				}
				return CheckedState.Unchecked;
			}
			set
			{
				if (this.CheckedState != value)
				{
					if (value == CheckedState.Mixed)
					{
						return;
					}
					if (value == CheckedState.Checked)
					{
						this.IsCheckedCore = true;
					}
					else
					{
						this.IsCheckedCore = false;
					}
					if (this.Rows != null)
					{
						foreach (object obj in ((IEnumerable)this.Rows))
						{
							JanusRow janusRow = (JanusRow)obj;
							janusRow.CheckedState = value;
						}
					}
				}
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00007268 File Offset: 0x00006268
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x0000727E File Offset: 0x0000627E
		public object[] DataRowKeys
		{
			get
			{
				if (this.a == null)
				{
					this.b();
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007288 File Offset: 0x00006288
		private void b()
		{
			if (this.Table == null || this.a().DataKeyMembers == null || this.DataRow == null)
			{
				this.a = null;
				return;
			}
			string[] dataKeyMembers = this.a().DataKeyMembers;
			if (dataKeyMembers.Length <= 0)
			{
				this.a = null;
				return;
			}
			if (this.DataRow is JanusRowCache)
			{
				this.a = ((JanusRowCache)this.DataRow).DataRowKeys;
				return;
			}
			this.a = new object[dataKeyMembers.Length];
			for (int i = 0; i < dataKeyMembers.Length; i++)
			{
				JanusFieldBase janusFieldBase = this.Table.b(dataKeyMembers[i]);
				if (janusFieldBase == null)
				{
					this.a[i] = this.GetValue(dataKeyMembers[i]);
				}
				else
				{
					this.a[i] = this.GetValue(janusFieldBase);
				}
			}
		}

		// Token: 0x0400004F RID: 79
		private JanusRowCollection a;

		// Token: 0x04000050 RID: 80
		private JanusRowCollection b;

		// Token: 0x04000051 RID: 81
		private bool a;

		// Token: 0x04000052 RID: 82
		private object a;

		// Token: 0x04000053 RID: 83
		private bool b;

		// Token: 0x04000054 RID: 84
		private bool c;

		// Token: 0x04000055 RID: 85
		private object b;

		// Token: 0x04000056 RID: 86
		private object c;

		// Token: 0x04000057 RID: 87
		private JanusRow a;

		// Token: 0x04000058 RID: 88
		private int a = -1;

		// Token: 0x04000059 RID: 89
		private bool d;

		// Token: 0x0400005A RID: 90
		private bool e;

		// Token: 0x0400005B RID: 91
		private int b = -1;

		// Token: 0x0400005C RID: 92
		private object[] a;
	}
}
