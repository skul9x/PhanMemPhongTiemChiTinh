using System;
using System.Collections;

namespace CrystalDecisions.Web
{
	// Token: 0x02000051 RID: 81
	public class DataSources : CollectionBase
	{
		// Token: 0x17000155 RID: 341
		public virtual DataSourceRef this[int index]
		{
			get
			{
				return (DataSourceRef)base.List[index];
			}
			set
			{
				base.List[index] = value;
				this.OnDataSourceCollectionChanged(EventArgs.Empty);
			}
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001D8FC File Offset: 0x0001C8FC
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.OnDataSourceCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001D914 File Offset: 0x0001C914
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.OnDataSourceCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001D92A File Offset: 0x0001C92A
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.OnDataSourceCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001D944 File Offset: 0x0001C944
		public virtual void Add(DataSourceRef dataSource)
		{
			base.List.Add(dataSource);
			if (dataSource != null)
			{
				dataSource.DataSourceRefChanged += this.OnDataSourceRefChanged;
			}
			this.OnDataSourceCollectionChanged(EventArgs.Empty);
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06000526 RID: 1318 RVA: 0x0001D989 File Offset: 0x0001C989
		// (remove) Token: 0x06000527 RID: 1319 RVA: 0x0001D9A2 File Offset: 0x0001C9A2
		public virtual event EventHandler DataSourceCollectionChanged;

		// Token: 0x06000528 RID: 1320 RVA: 0x0001D9BC File Offset: 0x0001C9BC
		protected virtual void OnDataSourceCollectionChanged(EventArgs e)
		{
			if (this.DataSourceCollectionChanged != null)
			{
				this.DataSourceCollectionChanged(this, e);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001D9E5 File Offset: 0x0001C9E5
		protected virtual void OnDataSourceRefChanged(object s, EventArgs e)
		{
			this.OnDataSourceCollectionChanged(EventArgs.Empty);
		}
	}
}
