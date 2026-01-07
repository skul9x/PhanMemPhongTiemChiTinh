using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using Janus.Data.Internal;

namespace Janus.Data
{
	// Token: 0x0200000A RID: 10
	public class DataSourceManager
	{
		// Token: 0x0600003F RID: 63 RVA: 0x00003110 File Offset: 0x00002110
		public DataSourceManager()
		{
			this.Initialize();
			this.a = BoundMode.Bound;
			this.a = NewRowPosition.TopRow;
			this.a = GroupTotals.Never;
			this.a = GroupMode.Expanded;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x0000313A File Offset: 0x0000213A
		internal void a()
		{
			this.OnBeforeReset();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00003142 File Offset: 0x00002142
		protected virtual void OnBeforeReset()
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003144 File Offset: 0x00002144
		// (set) Token: 0x06000043 RID: 67 RVA: 0x0000314C File Offset: 0x0000214C
		public bool UseSampleRows
		{
			get
			{
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					this.Refresh(true);
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00003165 File Offset: 0x00002165
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003170 File Offset: 0x00002170
		public BoundMode BoundMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BoundMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (this.a == BoundMode.Bound)
					{
						this.RootList = null;
						return;
					}
					this.a = new List<JanusUnboundDataRow>();
					this.RootList = this.a;
				}
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000031D1 File Offset: 0x000021D1
		// (set) Token: 0x06000047 RID: 71 RVA: 0x000031D9 File Offset: 0x000021D9
		public CheckedBehavior CheckedBehavior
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

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000048 RID: 72 RVA: 0x000031E2 File Offset: 0x000021E2
		// (set) Token: 0x06000049 RID: 73 RVA: 0x000031EC File Offset: 0x000021EC
		public bool HasNonGroupedView
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					if (this.b != null)
					{
						this.b.Dispose();
						this.b = null;
					}
					this.g = value;
					if (this.g)
					{
						if (this.a != null)
						{
							this.b = new JanusRootRow(this, true);
						}
						this.b = new JanusRowManager(this.b, 0);
					}
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00003252 File Offset: 0x00002252
		public virtual bool InvokeRequired
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00003255 File Offset: 0x00002255
		public virtual void Invoke(Delegate method, params object[] args)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x0000325C File Offset: 0x0000225C
		internal void a(DataHolderRow A_1)
		{
			if (this.a != null && this.a.ChildrenLoaded)
			{
				this.a.Rows.a(A_1);
			}
			if (this.b != null)
			{
				this.b.Rows.a(A_1);
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x000032A8 File Offset: 0x000022A8
		internal void a(object A_1)
		{
			this.BeforeUpdateDataRowOverride(A_1);
		}

		// Token: 0x0600004E RID: 78 RVA: 0x000032B1 File Offset: 0x000022B1
		protected virtual void BeforeUpdateDataRowOverride(object dataRow)
		{
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000032B3 File Offset: 0x000022B3
		internal void b(object A_1)
		{
			this.OnReinsertDataRowOverride(A_1);
		}

		// Token: 0x06000050 RID: 80 RVA: 0x000032BC File Offset: 0x000022BC
		protected virtual void OnReinsertDataRowOverride(object dataRow)
		{
		}

		// Token: 0x06000051 RID: 81 RVA: 0x000032BE File Offset: 0x000022BE
		protected virtual void Initialize()
		{
			this.HasRowManager = true;
			this.a = true;
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000052 RID: 82 RVA: 0x000032CE File Offset: 0x000022CE
		// (set) Token: 0x06000053 RID: 83 RVA: 0x000032D6 File Offset: 0x000022D6
		public bool SaveFieldValuesInCacheRow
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

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000032DF File Offset: 0x000022DF
		// (set) Token: 0x06000055 RID: 85 RVA: 0x000032E7 File Offset: 0x000022E7
		public bool HasRowManager
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					if (this.f)
					{
						this.a = new JanusRowManager(this.a, 0);
						return;
					}
					this.a = null;
				}
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000056 RID: 86 RVA: 0x0000331B File Offset: 0x0000231B
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003323 File Offset: 0x00002323
		public bool AllowChildTableGroups
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000332C File Offset: 0x0000232C
		public JanusRowManager RowManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00003334 File Offset: 0x00002334
		public JanusRowManager NonGroupedRowManager
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000333C File Offset: 0x0000233C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x00003344 File Offset: 0x00002344
		public bool DynamicFiltering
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600005C RID: 92 RVA: 0x0000334D File Offset: 0x0000234D
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00003355 File Offset: 0x00002355
		public GroupMode GroupMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == GroupMode.Default)
				{
					value = GroupMode.Expanded;
				}
				this.a = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00003381 File Offset: 0x00002381
		// (set) Token: 0x0600005F RID: 95 RVA: 0x00003389 File Offset: 0x00002389
		public IJanusTable RootTable
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.DataSourceManager = null;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.DataSourceManager = this;
					}
					this.b();
				}
			}
		}

		// Token: 0x06000060 RID: 96 RVA: 0x000033C9 File Offset: 0x000023C9
		internal void a(IJanusField A_1, IJanusValueItemCollection A_2)
		{
			if (this.a != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x06000061 RID: 97 RVA: 0x000033E0 File Offset: 0x000023E0
		private void b()
		{
			this.Refresh(true);
		}

		// Token: 0x06000062 RID: 98 RVA: 0x000033E9 File Offset: 0x000023E9
		public void SuspendDataBinding()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00003405 File Offset: 0x00002405
		public void ResumeDataBinding()
		{
			this.c();
		}

		// Token: 0x06000064 RID: 100 RVA: 0x0000340D File Offset: 0x0000240D
		public JanusDataRow AddItem()
		{
			return this.AddItem(-1);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003418 File Offset: 0x00002418
		public JanusDataRow AddItem(int index)
		{
			if (this.a != BoundMode.Unbound)
			{
				throw new InvalidOperationException();
			}
			if (this.a != null)
			{
				JanusNewDataRow newRow = this.a.NewRow;
				newRow.BeginEdit();
				object dataRow = newRow.a;
				this.SetDefaultValues(newRow);
				newRow.a(index);
				return (JanusDataRow)this.FindDataRow(dataRow);
			}
			return null;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003474 File Offset: 0x00002474
		protected virtual void SetDefaultValues(JanusNewDataRow dataRow)
		{
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003476 File Offset: 0x00002476
		public JanusDataRow AddItem(JanusDataRow parentRow, JanusTableBase table)
		{
			return this.AddItem(-1, parentRow, table);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003484 File Offset: 0x00002484
		public JanusDataRow AddItem(int index, JanusDataRow parentRow, JanusTableBase table)
		{
			if (parentRow == null)
			{
				if (table == null || table == this.a)
				{
					return this.AddItem(index);
				}
				throw new InvalidOperationException();
			}
			else
			{
				if (table == null)
				{
					if (parentRow.a().HierarchicalMode == HierarchicalMode.SelfReferencingChildList)
					{
						table = parentRow.Table;
					}
					else
					{
						if (parentRow.a().ChildTables.Count == 0)
						{
							throw new InvalidOperationException();
						}
						table = (parentRow.a().ChildTables[0] as JanusTableBase);
					}
				}
				JanusTableRow janusTableRow = null;
				foreach (object obj in ((IEnumerable)parentRow.Rows))
				{
					JanusTableRow janusTableRow2 = (JanusTableRow)obj;
					if (janusTableRow2.Table == table)
					{
						janusTableRow = janusTableRow2;
						break;
					}
				}
				if (janusTableRow.Rows != null)
				{
					return (JanusDataRow)janusTableRow.a(index);
				}
				return null;
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003564 File Offset: 0x00002564
		public void ClearItems()
		{
			if (this.a == BoundMode.Unbound)
			{
				this.RootList.Clear();
				this.Refresh(true);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003587 File Offset: 0x00002587
		// (set) Token: 0x0600006B RID: 107 RVA: 0x0000358F File Offset: 0x0000258F
		public BindableList BindableRootList
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.RootList != null)
					{
						this.a = new JNSV(this.RootList, this);
					}
					else
					{
						this.a = null;
					}
					this.Refresh(true);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600006C RID: 108 RVA: 0x000035CB File Offset: 0x000025CB
		// (set) Token: 0x0600006D RID: 109 RVA: 0x000035E4 File Offset: 0x000025E4
		public IList RootList
		{
			get
			{
				if (this.a != null)
				{
					return this.a.List;
				}
				return null;
			}
			set
			{
				if (this.RootList != value)
				{
					this.a = new BindableList(value);
					if (this.RootList != null)
					{
						this.a = new JNSV(this.RootList, this);
					}
					else
					{
						this.a = null;
					}
					this.Refresh(true);
				}
			}
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003630 File Offset: 0x00002630
		internal PropertyDescriptor a(string A_1, PropertyDescriptor[] A_2)
		{
			if (this.a != null)
			{
				PropertyDescriptorCollection propertyDescriptorCollection = this.a.a(A_2);
				return propertyDescriptorCollection.Find(A_1, true);
			}
			return null;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000365C File Offset: 0x0000265C
		internal PropertyDescriptorCollection a(PropertyDescriptor[] A_1)
		{
			if (this.a != null)
			{
				return this.a.a(A_1);
			}
			return null;
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00003684 File Offset: 0x00002684
		public void Refresh(bool refreshAll)
		{
			if (refreshAll)
			{
				if (this.a != null)
				{
					((JanusTableBase)this.a).a();
				}
				if (this.a != null)
				{
					this.a.Dispose();
					this.a = null;
				}
				if (this.a != null)
				{
					if (this.h)
					{
						ArrayList arrayList = new ArrayList();
						arrayList.Add(new JNSG());
						arrayList.Add(new JNSG());
						arrayList.Add(new JNSG());
						this.a = new JNSQ(this, this.a);
						this.a.a(new BindableList(arrayList));
					}
					else if (this.a != null)
					{
						this.a = new JNSQ(this, this.a);
						this.a.a(this.a);
					}
				}
				if (this.a != null)
				{
					foreach (object obj in this.a.Values)
					{
						JNSP jnsp = (JNSP)obj;
						jnsp.a();
					}
					this.a.Clear();
					this.a = null;
				}
			}
			this.c();
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000037C8 File Offset: 0x000027C8
		private void c()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.a != null && this.a != null)
			{
				this.a = new JanusRootRow(this, false);
				if (this.g)
				{
					this.b = new JanusRootRow(this, true);
					this.b = new JanusRowManager(this.b, 0);
					this.OnNonGroupRowManagerChange();
				}
			}
			if (this.f)
			{
				int indexSuspendCount = 0;
				if (this.a != null)
				{
					indexSuspendCount = this.a.a;
				}
				this.a = new JanusRowManager(this.a, indexSuspendCount);
			}
			if (this.a != null)
			{
				this.OnRowChange(this.a, RowChangeType.ChildRowReset);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003898 File Offset: 0x00002898
		internal JNSQ a()
		{
			return this.a;
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000073 RID: 115 RVA: 0x000038A0 File Offset: 0x000028A0
		public JanusRootRow RootRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000074 RID: 116 RVA: 0x000038A8 File Offset: 0x000028A8
		public JanusRow NonGroupedRootRow
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000038B0 File Offset: 0x000028B0
		internal void a(JanusNewDataRow A_1, TableListHolderRow A_2)
		{
			object obj;
			if (this.a == BoundMode.Unbound && !A_2.b())
			{
				obj = new JanusUnboundDataRow(null);
			}
			else
			{
				obj = this.CreateNewRow(A_1);
			}
			if (obj == null)
			{
				A_2.a(A_1);
				return;
			}
			A_1.a = obj;
			A_1.b = true;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000038FA File Offset: 0x000028FA
		protected virtual object CreateNewRow(JanusNewDataRow row)
		{
			return null;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000038FD File Offset: 0x000028FD
		internal string a(OutlookDateRange A_1)
		{
			return this.GetNameOfOutlookRange(A_1);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003906 File Offset: 0x00002906
		protected virtual string GetNameOfOutlookRange(OutlookDateRange range)
		{
			return global::a.a("");
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003912 File Offset: 0x00002912
		public void CollapseDataRows(JanusTableBase table)
		{
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.SuspendIndex();
				}
				this.a.CollapseDataRows(table);
				if (this.a != null)
				{
					this.a.ResumeIndex();
				}
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x0000394E File Offset: 0x0000294E
		public void ExpandDataRows(JanusTableBase table)
		{
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.SuspendIndex();
				}
				this.a.ExpandDataRows(table);
				if (this.a != null)
				{
					this.a.ResumeIndex();
				}
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000398A File Offset: 0x0000298A
		public void LoadAllDataRows()
		{
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.SuspendIndex();
				}
				this.a(this.a);
				if (this.a != null)
				{
					this.a.ResumeIndex();
				}
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000039C8 File Offset: 0x000029C8
		private void a(JanusRow A_1)
		{
			if (A_1.Rows != null)
			{
				foreach (object obj in ((IEnumerable)A_1.Rows))
				{
					JanusRow a_ = (JanusRow)obj;
					this.a(a_);
				}
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003A2C File Offset: 0x00002A2C
		protected virtual void GroupComputeStart()
		{
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003A2E File Offset: 0x00002A2E
		protected virtual void GroupComputeEnd()
		{
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003A30 File Offset: 0x00002A30
		internal void a(JanusTableBase A_1)
		{
			if (this.a == null)
			{
				return;
			}
			long ticks = DateTime.Now.Ticks;
			this.GroupComputeStart();
			if (this.a != null)
			{
				this.a.SuspendIndex();
			}
			this.a.a(A_1);
			if (this.a != null)
			{
				this.a.ResumeIndex();
			}
			this.GroupComputeEnd();
		}

		// Token: 0x06000080 RID: 128 RVA: 0x00003A94 File Offset: 0x00002A94
		internal void b(JanusTableBase A_1)
		{
			long num = DateTime.Now.Ticks;
			if (this.a != null)
			{
				this.a.SuspendIndex();
			}
			if (this.a != null)
			{
				this.a.RefreshSort(A_1);
			}
			if (this.a != null)
			{
				this.a.ResumeIndex();
			}
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00003AF9 File Offset: 0x00002AF9
		internal void d()
		{
			if (this.a != null)
			{
				this.a.Refresh();
				this.OnRowManagerChange();
			}
			if (this.b != null)
			{
				this.b.Refresh();
				this.OnNonGroupRowManagerChange();
			}
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00003B2D File Offset: 0x00002B2D
		public void ExpandGroups()
		{
			if (this.a != null)
			{
				if (this.RowManager != null)
				{
					this.RowManager.SuspendIndex();
				}
				this.a.b(null);
				if (this.RowManager != null)
				{
					this.RowManager.ResumeIndex();
				}
			}
		}

		// Token: 0x06000083 RID: 131 RVA: 0x00003B69 File Offset: 0x00002B69
		public void CollapseGroups()
		{
			if (this.a != null)
			{
				if (this.RowManager != null)
				{
					this.RowManager.SuspendIndex();
				}
				this.a.a(null);
				if (this.RowManager != null)
				{
					this.RowManager.ResumeIndex();
				}
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003BA5 File Offset: 0x00002BA5
		public void ExpandGroup(JanusGroupBase group)
		{
			this.a.b(group);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00003BB3 File Offset: 0x00002BB3
		public void CollapseGroup(JanusGroupBase group)
		{
			this.RowManager.SuspendIndex();
			this.a.a(group);
			this.RowManager.ResumeIndex();
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00003BD7 File Offset: 0x00002BD7
		public void Dispose()
		{
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00003BD9 File Offset: 0x00002BD9
		public void CreateTableStructure()
		{
			this.CreateTableStructure(false);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00003BE4 File Offset: 0x00002BE4
		public void CreateTableStructure(bool hierarchical)
		{
			if (this.a != null)
			{
				JanusTableBase janusTableBase = this.a(this.a, hierarchical, global::a.a(""), null);
				if (janusTableBase != null)
				{
					((IJanusTable)janusTableBase).Key = this.a.a(null);
					this.RootTable = janusTableBase;
				}
			}
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00003C30 File Offset: 0x00002C30
		internal PropertyDescriptor[] a(IJanusTable A_1, bool A_2, bool A_3)
		{
			if (A_1.DataSourceManager != this)
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓛᓎᓝᓛᓒᓎᓟᓎᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓏᓛᓘᓖᒉᓝᓊᓋᓕᓎᓜᒉᓝᓑᓊᓝᒉᓍᓘᓎᓜᒉᓗᓘᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓑᓎᒉᓖᓊᓗᓊᓐᓎᓛᒗ"));
			}
			if (this.RootList != null)
			{
				JNSV jnsv = new JNSV(this.RootList, this);
				ArrayList arrayList = new ArrayList();
				for (IJanusTable janusTable = A_1; janusTable != null; janusTable = janusTable.ParentTable)
				{
					arrayList.Insert(0, janusTable);
				}
				PropertyDescriptorCollection propertyDescriptorCollection;
				if (arrayList.Count <= 1)
				{
					propertyDescriptorCollection = jnsv.a(null);
				}
				else
				{
					PropertyDescriptor[] array = new PropertyDescriptor[arrayList.Count - 1];
					PropertyDescriptor[] array2 = null;
					for (int i = 1; i < arrayList.Count; i++)
					{
						PropertyDescriptorCollection propertyDescriptorCollection2 = jnsv.a(array2);
						foreach (object obj in propertyDescriptorCollection2)
						{
							PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
							if (DataSourceManager.a(propertyDescriptor) && string.Compare(propertyDescriptor.Name, ((IJanusTable)arrayList[i]).DataMember, true) == 0)
							{
								array[i - 1] = propertyDescriptor;
								array2 = new PropertyDescriptor[i];
								for (int j = 0; j < i; j++)
								{
									array2[j] = array[j];
								}
							}
						}
					}
					propertyDescriptorCollection = jnsv.a(array);
				}
				if (propertyDescriptorCollection != null)
				{
					ArrayList arrayList2 = new ArrayList();
					foreach (object obj2 in propertyDescriptorCollection)
					{
						PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)obj2;
						if (DataSourceManager.a(propertyDescriptor2))
						{
							if (A_3)
							{
								arrayList2.Add(propertyDescriptor2);
							}
						}
						else if (A_2)
						{
							arrayList2.Add(propertyDescriptor2);
						}
					}
					PropertyDescriptor[] array3 = new PropertyDescriptor[arrayList2.Count];
					for (int k = 0; k < arrayList2.Count; k++)
					{
						array3[k] = (PropertyDescriptor)arrayList2[k];
					}
					return array3;
				}
			}
			return null;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00003E38 File Offset: 0x00002E38
		internal void a(JNSV A_1, IJanusTable A_2, IList A_3)
		{
			List<JanusFieldBase> list = new List<JanusFieldBase>();
			foreach (object obj in A_3)
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if (!DataSourceManager.a(propertyDescriptor))
				{
					JanusFieldBase janusFieldBase = this.CreateJanusField();
					janusFieldBase.a(propertyDescriptor);
					if (A_1 != null)
					{
						janusFieldBase.a(A_1.a(A_2));
					}
					list.Add(janusFieldBase);
					A_2.Fields.Add(janusFieldBase);
				}
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00003EC8 File Offset: 0x00002EC8
		internal DataTable a(IList A_1)
		{
			return this.GetDataTableCore(A_1);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003ED1 File Offset: 0x00002ED1
		protected virtual DataTable GetDataTableCore(IList list)
		{
			return null;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003ED4 File Offset: 0x00002ED4
		internal void a(IJanusTable A_1)
		{
			if (A_1.DataSourceManager != this)
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓛᓎᓝᓛᓒᓎᓟᓎᒉᓌᓑᓒᓕᓍᒉᓝᓊᓋᓕᓎᓜᒉᓏᓛᓘᓖᒉᓝᓊᓋᓕᓎᓜᒉᓝᓑᓊᓝᒉᓍᓘᓎᓜᒉᓗᓘᓝᒉᓋᓎᓕᓘᓗᓐᒉᓝᓑᓎᒉᓖᓊᓗᓊᓐᓎᓛᒗ"));
			}
			if (this.RootList != null)
			{
				JNSV jnsv = new JNSV(this.RootList, this);
				ArrayList arrayList = new ArrayList();
				for (IJanusTable janusTable = A_1; janusTable != null; janusTable = janusTable.ParentTable)
				{
					arrayList.Insert(0, janusTable);
				}
				PropertyDescriptor[] array = new PropertyDescriptor[arrayList.Count];
				PropertyDescriptorCollection propertyDescriptorCollection;
				if (arrayList.Count <= 1)
				{
					propertyDescriptorCollection = jnsv.a(null);
				}
				else
				{
					PropertyDescriptor[] array2 = null;
					for (int i = 1; i < arrayList.Count; i++)
					{
						PropertyDescriptorCollection propertyDescriptorCollection2 = jnsv.a(array2);
						foreach (object obj in propertyDescriptorCollection2)
						{
							PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
							if (DataSourceManager.a(propertyDescriptor) && string.Compare(propertyDescriptor.Name, ((IJanusTable)arrayList[i]).DataMember, true) == 0)
							{
								array[i - 1] = propertyDescriptor;
								array2 = new PropertyDescriptor[i];
								for (int j = 0; j < i; j++)
								{
									array2[j] = array[j];
								}
							}
						}
					}
					array2 = new PropertyDescriptor[array.Length - 1];
					for (int k = 0; k < array2.Length; k++)
					{
						array2[k] = array[k];
					}
					propertyDescriptorCollection = jnsv.a(array2);
				}
				if (propertyDescriptorCollection != null)
				{
					foreach (object obj2 in propertyDescriptorCollection)
					{
						PropertyDescriptor propertyDescriptor2 = (PropertyDescriptor)obj2;
						if (DataSourceManager.a(propertyDescriptor2))
						{
							array[array.Length - 1] = propertyDescriptor2;
							A_1.ChildTables.Add(this.a(jnsv, true, propertyDescriptor2.Name, array));
						}
					}
				}
			}
		}

		// Token: 0x0600008E RID: 142 RVA: 0x000040C8 File Offset: 0x000030C8
		private JanusTableBase a(JNSV A_1, bool A_2, string A_3, PropertyDescriptor[] A_4)
		{
			JanusTableBase result;
			try
			{
				IJanusTable janusTable = this.CreateJanusTable();
				janusTable.Initialize(A_3);
				janusTable.TableCaption = A_1.a(A_4);
				PropertyDescriptorCollection propertyDescriptorCollection = A_1.a(A_4);
				if (propertyDescriptorCollection != null)
				{
					this.a(A_1, janusTable, propertyDescriptorCollection);
					foreach (object obj in propertyDescriptorCollection)
					{
						PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
						if (DataSourceManager.a(propertyDescriptor) && A_2 && !(propertyDescriptor.Name == janusTable.Key))
						{
							PropertyDescriptor[] array;
							if (A_4 == null)
							{
								array = new PropertyDescriptor[]
								{
									propertyDescriptor
								};
							}
							else
							{
								foreach (PropertyDescriptor propertyDescriptor2 in A_4)
								{
									if (propertyDescriptor2.Equals(propertyDescriptor))
									{
										return null;
									}
									if (propertyDescriptor2.Name == propertyDescriptor.Name)
									{
										return null;
									}
								}
								array = new PropertyDescriptor[A_4.Length + 1];
								A_4.CopyTo(array, 0);
								array[A_4.Length] = propertyDescriptor;
							}
							JanusTableBase janusTableBase = this.a(A_1, A_2, propertyDescriptor.Name, array);
							if (janusTableBase != null)
							{
								janusTable.ChildTables.Add(janusTableBase);
							}
						}
					}
					result = (JanusTableBase)janusTable;
				}
				else
				{
					result = null;
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600008F RID: 143 RVA: 0x0000425C File Offset: 0x0000325C
		public virtual CultureInfo CurrentCulture
		{
			get
			{
				return CultureInfo.CurrentCulture;
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004264 File Offset: 0x00003264
		private static bool a(PropertyDescriptor A_0)
		{
			return (typeof(IList).IsAssignableFrom(A_0.PropertyType) || typeof(IListSource).IsAssignableFrom(A_0.PropertyType)) && A_0.PropertyType != typeof(byte[]);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000042B8 File Offset: 0x000032B8
		private JNSP a(DataRowView A_1, string A_2)
		{
			if (this.a == null)
			{
				this.a = new Hashtable();
			}
			JNSP jnsp = (JNSP)this.a[A_2];
			if (jnsp == null)
			{
				DataTable table = A_1.Row.Table;
				foreach (object obj in table.ChildRelations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (string.Compare(dataRelation.RelationName, A_2, true) == 0)
					{
						jnsp = new JNSP(this, dataRelation);
						jnsp.a = this;
						this.a.Add(A_2, jnsp);
					}
				}
			}
			return jnsp;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004370 File Offset: 0x00003370
		internal BindableList a(JanusRow A_1, JanusTableBase A_2)
		{
			if (this.h)
			{
				ArrayList arrayList = new ArrayList();
				if (A_1 == null)
				{
					arrayList.Add(new JNSG());
					arrayList.Add(new JNSG());
					arrayList.Add(new JNSG());
				}
				else if (!A_2.k())
				{
					arrayList.Add(new JNSG());
				}
				return new BindableList(arrayList);
			}
			if (A_1 == null)
			{
				return this.a;
			}
			if (this.a == BoundMode.Unbound)
			{
				if (!A_2.a())
				{
					return new BindableList(new List<JanusUnboundDataRow>());
				}
				return new BindableList(A_2.a().a(A_1) as IList);
			}
			else
			{
				IList list = null;
				if (!A_2.a() && ((IJanusTable)A_2).HierarchicalMode != HierarchicalMode.SelfReferencing)
				{
					list = this.GetCustomChildList(A_1, A_2);
					if (list != null)
					{
						return new BindableList(list);
					}
				}
				object dataRow = A_1.DataRow;
				string a_ = global::a.a("");
				if (A_1.Table == A_2)
				{
					DataHolderRow dataHolderRow = A_1 as DataHolderRow;
					if (dataHolderRow != null)
					{
						return new BindableList(dataHolderRow.a());
					}
					return null;
				}
				else
				{
					a_ = ((IJanusTable)A_2).DataMember;
					DataRowView dataRowView = dataRow as DataRowView;
					if (dataRowView != null)
					{
						JNSP jnsp = this.a(dataRowView, a_);
						if (jnsp != null)
						{
							list = jnsp.a(dataRowView);
						}
					}
					if (list == null)
					{
						if (A_2.a() && A_2.a() != null)
						{
							list = (A_1.a(A_2.a(), ((IJanusField)A_2.a()).DataMember) as IList);
						}
						else if (A_1 is DataHolderRow)
						{
							list = ((DataHolderRow)A_1).a(A_2);
						}
						else
						{
							list = A_2.a(dataRow);
						}
					}
					if (list != null)
					{
						return new BindableList(list);
					}
					return null;
				}
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000044F0 File Offset: 0x000034F0
		protected virtual IList GetCustomChildList(JanusRow row, JanusTableBase childTable)
		{
			return null;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000044F4 File Offset: 0x000034F4
		internal void c(JanusTableBase A_1)
		{
			if (this.a != null)
			{
				if (this.a != null)
				{
					this.a.SuspendIndex();
				}
				this.a.RefreshFilter(A_1);
				if (this.a != null)
				{
					this.a.ResumeIndex();
				}
			}
			if (this.b != null)
			{
				this.b.RefreshFilter(A_1);
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0000454F File Offset: 0x0000354F
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004557 File Offset: 0x00003557
		public bool Hierarchical
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004560 File Offset: 0x00003560
		protected virtual JanusTableBase CreateJanusTable()
		{
			return new JanusTableBase();
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004567 File Offset: 0x00003567
		protected virtual JanusFieldBase CreateJanusField()
		{
			return new JanusFieldBase();
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000456E File Offset: 0x0000356E
		protected virtual void OnRowChanged(JanusRow row)
		{
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004570 File Offset: 0x00003570
		internal void a(JanusRowManager A_1)
		{
			if (A_1 == this.a)
			{
				this.OnRowManagerChange();
				return;
			}
			if (A_1 == this.b)
			{
				this.OnNonGroupRowManagerChange();
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004591 File Offset: 0x00003591
		protected virtual void OnRowManagerChange()
		{
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004593 File Offset: 0x00003593
		protected virtual void OnNonGroupRowManagerChange()
		{
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004595 File Offset: 0x00003595
		// (set) Token: 0x0600009E RID: 158 RVA: 0x000045A0 File Offset: 0x000035A0
		public GroupTotals GroupTotalRows
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(GroupTotals), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == GroupTotals.Default)
				{
					value = GroupTotals.Never;
				}
				if (value != this.a)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a.Refresh();
						this.OnRowManagerChange();
					}
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000045F9 File Offset: 0x000035F9
		internal bool a(JanusRow A_1)
		{
			if (A_1.IsVirtualRow())
			{
				return true;
			}
			if (A_1.Expanded)
			{
				return this.OnCollapsingRow(A_1);
			}
			return this.OnExpandingRow(A_1);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000461C File Offset: 0x0000361C
		protected virtual bool OnCollapsingRow(JanusRow row)
		{
			return true;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000461F File Offset: 0x0000361F
		protected virtual bool OnExpandingRow(JanusRow row)
		{
			return true;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004622 File Offset: 0x00003622
		protected virtual void OnRowExpanded(JanusRow row)
		{
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00004624 File Offset: 0x00003624
		protected virtual void OnRowCollapsed(JanusRow row)
		{
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00004626 File Offset: 0x00003626
		internal void b(JanusRow A_1)
		{
			if (!A_1.IsVirtualRow())
			{
				if (A_1.Expanded)
				{
					this.OnRowExpanded(A_1);
					return;
				}
				this.OnRowCollapsed(A_1);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00004647 File Offset: 0x00003647
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x0000464F File Offset: 0x0000364F
		public NewRowPosition NewRowPosition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(NewRowPosition), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == NewRowPosition.Default)
				{
					value = NewRowPosition.TopRow;
				}
				if (this.a != value)
				{
					this.a = value;
					this.d();
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000468A File Offset: 0x0000368A
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00004692 File Offset: 0x00003692
		public bool AllowAddNew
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
					this.d();
				}
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000046AC File Offset: 0x000036AC
		internal void a(JanusRow A_1, RowChangeType A_2, JanusRootRow A_3)
		{
			if (A_3 == this.RootRow)
			{
				if (this.a != null)
				{
					this.a.a(A_1, A_2);
				}
				this.OnRowChange(A_1, A_2);
				return;
			}
			if (A_3 == this.NonGroupedRootRow)
			{
				if (this.b != null)
				{
					this.b.a(A_1, A_2);
				}
				this.OnRowChange(A_1, A_2);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004706 File Offset: 0x00003706
		public virtual void SourceListReset(object parentDataRow, JanusTableBase table)
		{
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00004708 File Offset: 0x00003708
		internal bool a()
		{
			return this.IncludeTotalRowInRowManager();
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00004710 File Offset: 0x00003710
		protected virtual bool IncludeTotalRowInRowManager()
		{
			return true;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00004713 File Offset: 0x00003713
		protected virtual void OnRowChange(JanusRow row, RowChangeType change)
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00004715 File Offset: 0x00003715
		// (set) Token: 0x060000AF RID: 175 RVA: 0x0000471D File Offset: 0x0000371D
		public bool TableTotalRows
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					this.d();
				}
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004735 File Offset: 0x00003735
		internal void c(JanusRow A_1)
		{
			this.OnFetchExternalData(A_1);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000473E File Offset: 0x0000373E
		protected virtual void OnFetchExternalData(JanusRow row)
		{
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004740 File Offset: 0x00003740
		internal void d(JanusRow A_1)
		{
			this.OnReleaseExternalData(A_1);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004749 File Offset: 0x00003749
		protected virtual void OnReleaseExternalData(JanusRow row)
		{
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000474B File Offset: 0x0000374B
		public JanusRow FindDataRow(object dataRow)
		{
			return this.a(dataRow, (JanusTableBase)this.a);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004760 File Offset: 0x00003760
		private JanusRow a(object A_1, JanusTableBase A_2)
		{
			if (A_2 == null || this.a == null || A_1 == null)
			{
				return null;
			}
			JanusRow janusRow = null;
			janusRow = this.a.a(A_1, A_2);
			if (janusRow == null)
			{
				foreach (object obj in ((IJanusTable)A_2).ChildTables)
				{
					JanusTableBase a_ = (JanusTableBase)obj;
					JanusRow janusRow2 = this.a(A_1, a_);
					if (janusRow2 != null)
					{
						return janusRow2;
					}
				}
				return janusRow;
			}
			return janusRow;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000047F0 File Offset: 0x000037F0
		public JanusRow[] FindAll(JanusConditionBase condition)
		{
			ArrayList arrayList = new ArrayList();
			JanusRow janusRow = null;
			for (;;)
			{
				janusRow = this.a(condition, janusRow);
				if (janusRow == null)
				{
					break;
				}
				arrayList.Add(janusRow);
			}
			JanusRow[] array = new JanusRow[arrayList.Count];
			arrayList.CopyTo(array);
			return array;
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0000482F File Offset: 0x0000382F
		public JanusRow FindRow(JanusConditionBase condition, JanusRow start, int direction)
		{
			return this.FindRow(condition, start, direction, true);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0000483C File Offset: 0x0000383C
		public JanusRow FindRow(JanusConditionBase condition, JanusRow start, int direction, bool includeFilteredRows)
		{
			if (this.a == null)
			{
				return null;
			}
			JanusTableBase janusTableBase = condition.a();
			bool a_ = false;
			if (janusTableBase != null && janusTableBase.k())
			{
				a_ = true;
			}
			if (((IJanusTable)janusTableBase).ParentTable != null)
			{
				a_ = true;
			}
			JanusRow[] array = this.a.a(janusTableBase, a_, includeFilteredRows, true);
			bool flag = start == null;
			if (direction == 1)
			{
				foreach (JanusRow janusRow in array)
				{
					if (flag)
					{
						if (condition.a(janusRow))
						{
							return janusRow;
						}
					}
					else
					{
						flag = (janusRow == start);
					}
				}
				return null;
			}
			for (int j = array.Length - 1; j >= 0; j--)
			{
				JanusRow janusRow2 = array[j];
				if (flag)
				{
					if (condition.a(janusRow2))
					{
						return janusRow2;
					}
				}
				else
				{
					flag = (janusRow2 == start);
				}
			}
			return null;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000048F0 File Offset: 0x000038F0
		private JanusRow a(JanusConditionBase A_1, JanusRow A_2)
		{
			JanusTableBase janusTableBase = A_1.a();
			JanusRow janusRow;
			if (A_2 == null)
			{
				janusRow = this.a.FirstChild;
			}
			else if (A_2 is JanusDataRow)
			{
				if (A_2.Table.a(janusTableBase))
				{
					janusRow = A_2.NextRow;
				}
				else
				{
					janusRow = A_2.NextRowLoaded;
				}
			}
			else
			{
				janusRow = A_2.NextRow;
			}
			while (janusRow != null)
			{
				if (janusRow is JanusDataRow)
				{
					if (janusRow.Table == null)
					{
						return null;
					}
					if (janusRow.Table == janusTableBase && A_1.a(janusRow))
					{
						return janusRow;
					}
					if (janusRow.Table.a(janusTableBase))
					{
						janusRow = janusRow.NextRow;
					}
					else
					{
						janusRow = janusRow.NextRowLoaded;
					}
				}
				else
				{
					janusRow = janusRow.NextRow;
				}
			}
			return null;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004998 File Offset: 0x00003998
		private JanusRow b(JanusConditionBase A_1, JanusRow A_2)
		{
			JanusTableBase janusTableBase = A_1.a();
			JanusRow janusRow2;
			if (A_2 == null)
			{
				JanusRow janusRow = this.a;
				while (janusRow.LastChild != null)
				{
				}
				janusRow2 = janusRow;
			}
			else
			{
				janusRow2 = A_2.PreviousRow;
			}
			while (janusRow2 != null)
			{
				if (janusRow2 is JanusDataRow)
				{
					if (janusRow2.Table == janusTableBase && A_1.a(janusRow2))
					{
						return janusRow2;
					}
					janusRow2 = janusRow2.PreviousRow;
				}
				else
				{
					janusRow2 = janusRow2.PreviousRow;
				}
			}
			return null;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000049FD File Offset: 0x000039FD
		public JanusDataRow[] GetRowsOfDataRow(object dataRow)
		{
			return this.a.a(dataRow);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004A0B File Offset: 0x00003A0B
		internal void e()
		{
			this.OnSuspendRowManagerIndex();
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004A13 File Offset: 0x00003A13
		internal void f()
		{
			this.OnResumeRowManagerIndex();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004A1B File Offset: 0x00003A1B
		protected virtual void OnSuspendRowManagerIndex()
		{
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004A1D File Offset: 0x00003A1D
		protected virtual void OnResumeRowManagerIndex()
		{
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004A1F File Offset: 0x00003A1F
		public virtual IJanusCondition CreateJanusCondition()
		{
			return new JanusConditionBase();
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00004A26 File Offset: 0x00003A26
		internal void b(DataHolderRow A_1)
		{
			this.OnDataRowRead(A_1);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004A2F File Offset: 0x00003A2F
		internal void c(DataHolderRow A_1)
		{
			this.OnDataRowDelete(A_1);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x00004A38 File Offset: 0x00003A38
		protected virtual void OnDataRowDelete(DataHolderRow row)
		{
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00004A3A File Offset: 0x00003A3A
		protected virtual void OnDataRowRead(DataHolderRow row)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00004A3C File Offset: 0x00003A3C
		public List<JanusRowCache> GetDataSourceCache()
		{
			List<JanusRowCache> list = new List<JanusRowCache>();
			this.a.a(this, list);
			foreach (JanusRowCache janusRowCache in list)
			{
				janusRowCache.a(list);
			}
			return list;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00004AA0 File Offset: 0x00003AA0
		public List<JanusRowCache> GetRowTreeCache()
		{
			List<JanusRowCache> list = new List<JanusRowCache>();
			this.a.a(this, list);
			return list;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00004AC4 File Offset: 0x00003AC4
		internal JanusRowCache a(JanusRow A_1)
		{
			JanusRowCache janusRowCache = this.CreateRowCache();
			janusRowCache.a(this.a);
			if (A_1 != null)
			{
				janusRowCache.a(A_1);
			}
			return janusRowCache;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004AEF File Offset: 0x00003AEF
		protected virtual JanusRowCache CreateRowCache()
		{
			return new JanusRowCache();
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004AF8 File Offset: 0x00003AF8
		public void LoadCacheLight(IList treeRows)
		{
			if (this.a != null)
			{
				this.a.a(true);
				this.a = null;
			}
			JanusRowCache a_ = (JanusRowCache)treeRows[0];
			this.a(treeRows, a_, 1, 0);
			this.a.a(this, a_);
			this.a = new JanusRowManager(this.a, 0);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004B58 File Offset: 0x00003B58
		public void LoadRowCache(IList dataRows, IList treeRows)
		{
			if (dataRows.Count > 0)
			{
				JanusRowCache janusRowCache = (JanusRowCache)dataRows[0];
				this.a(dataRows, janusRowCache, 1, 0);
				JanusRowCache a_ = (JanusRowCache)treeRows[0];
				this.a(treeRows, a_, 1, 0);
				this.a = new JNSQ(this, this.a);
				object[] array = new object[dataRows.Count];
				this.a.a(janusRowCache, array);
				this.a = new JanusRootRow(this, false);
				this.a.a(this, a_, array);
				this.a = new JanusRowManager(this.a, 0);
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00004BFC File Offset: 0x00003BFC
		private int a(IList A_1, JanusRowCache A_2, int A_3, int A_4)
		{
			int i = A_3;
			while (i < A_1.Count)
			{
				JanusRowCache janusRowCache = A_1[i] as JanusRowCache;
				if (janusRowCache.d() != A_4)
				{
					break;
				}
				if (janusRowCache.RowType == 5)
				{
					if (A_2.b == null)
					{
						A_2.b = new List<JanusRowCache>();
					}
					A_2.b.Add(janusRowCache);
					i++;
				}
				else
				{
					if (A_2.a == null)
					{
						A_2.a = new List<JanusRowCache>();
					}
					A_2.a.Add(janusRowCache);
					janusRowCache.a = null;
					i = this.a(A_1, janusRowCache, i + 1, janusRowCache.e());
				}
			}
			return i;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00004C97 File Offset: 0x00003C97
		protected virtual JanusValueItemCollectionBase CreateValueList()
		{
			throw new NotImplementedException();
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00004C9E File Offset: 0x00003C9E
		public IJanusValueItemCollection GetNonDuplicatedList(JanusTableBase table, JanusFieldBase field)
		{
			return this.GetNonDuplicatedList(table, field, false);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004CAC File Offset: 0x00003CAC
		public IJanusValueItemCollection GetNonDuplicatedList(JanusTableBase table, JanusFieldBase field, bool excludeNonVisible)
		{
			IJanusValueItemCollection janusValueItemCollection = this.CreateValueList();
			if (this.RootRow != null && janusValueItemCollection != null)
			{
				JanusRow[] dataRows = this.RootRow.GetDataRows(table, !excludeNonVisible);
				JNSR jnsr = new JNSR(this.CurrentCulture);
				if (((IJanusField)field).DataTypeCode == TypeCode.DateTime)
				{
					foreach (JanusRow a_ in dataRows)
					{
						object obj = field.a(a_);
						if (obj is DateTime)
						{
							obj = ((DateTime)obj).Date;
						}
						jnsr.a(obj);
					}
				}
				else
				{
					foreach (JanusRow a_2 in dataRows)
					{
						jnsr.a(field.a(a_2));
					}
				}
				foreach (object obj2 in jnsr)
				{
					if (obj2 != null)
					{
						janusValueItemCollection.Add(obj2, field.a(obj2));
					}
				}
				if (((IJanusField)field).CompareTarget == CompareTarget.Text)
				{
					janusValueItemCollection.Sort();
				}
			}
			return janusValueItemCollection;
		}

		// Token: 0x04000018 RID: 24
		private bool a;

		// Token: 0x04000019 RID: 25
		private CheckedBehavior a;

		// Token: 0x0400001A RID: 26
		private GroupMode a;

		// Token: 0x0400001B RID: 27
		private JNSQ a;

		// Token: 0x0400001C RID: 28
		private JanusRootRow a;

		// Token: 0x0400001D RID: 29
		private JanusRootRow b;

		// Token: 0x0400001E RID: 30
		private IJanusTable a;

		// Token: 0x0400001F RID: 31
		private BindableList a;

		// Token: 0x04000020 RID: 32
		private JNSV a;

		// Token: 0x04000021 RID: 33
		private Hashtable a;

		// Token: 0x04000022 RID: 34
		private bool b;

		// Token: 0x04000023 RID: 35
		private JanusRowManager a;

		// Token: 0x04000024 RID: 36
		private JanusRowManager b;

		// Token: 0x04000025 RID: 37
		private NewRowPosition a;

		// Token: 0x04000026 RID: 38
		private GroupTotals a;

		// Token: 0x04000027 RID: 39
		private bool c;

		// Token: 0x04000028 RID: 40
		private bool d;

		// Token: 0x04000029 RID: 41
		private bool e;

		// Token: 0x0400002A RID: 42
		private bool f;

		// Token: 0x0400002B RID: 43
		private bool g;

		// Token: 0x0400002C RID: 44
		private BoundMode a;

		// Token: 0x0400002D RID: 45
		private bool h;

		// Token: 0x0400002E RID: 46
		private bool i;

		// Token: 0x0400002F RID: 47
		private List<JanusUnboundDataRow> a;

		// Token: 0x04000030 RID: 48
		private bool j;
	}
}
