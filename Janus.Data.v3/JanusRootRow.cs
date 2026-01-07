using System;

namespace Janus.Data
{
	// Token: 0x0200000E RID: 14
	public class JanusRootRow : JanusTableRow
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00004DFB File Offset: 0x00003DFB
		internal JanusRootRow(DataSourceManager manager, bool preventGroups) : base((JanusTableBase)manager.RootTable, preventGroups)
		{
			this.a = manager;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00004E16 File Offset: 0x00003E16
		public override bool CanHaveChildren()
		{
			return true;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00004E19 File Offset: 0x00003E19
		protected override TableListHolderRow BaseList
		{
			get
			{
				if (this.a != null)
				{
					return this.a.a();
				}
				return null;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00004E30 File Offset: 0x00003E30
		public override DataSourceManager DataSourceManager
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004E38 File Offset: 0x00003E38
		protected override void OnRowChange(JanusRow row, RowChangeType change)
		{
			base.OnRowChange(row, change);
			if (this.DataSourceManager != null)
			{
				this.DataSourceManager.a(row, change, this);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004E58 File Offset: 0x00003E58
		public override JanusNewRowPosition NewRowPosition
		{
			get
			{
				JanusNewRowPosition newRowPosition = base.NewRowPosition;
				if (newRowPosition == JanusNewRowPosition.Bottom)
				{
					return newRowPosition;
				}
				return JanusNewRowPosition.None;
			}
		}

		// Token: 0x04000039 RID: 57
		private new DataSourceManager a;
	}
}
