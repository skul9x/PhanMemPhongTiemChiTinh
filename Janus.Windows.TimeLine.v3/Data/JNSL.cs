using System;
using System.Collections;
using System.Data;
using System.Windows.Forms;
using Janus.Data;

namespace Janus.Windows.TimeLine.Data
{
	// Token: 0x0200000D RID: 13
	internal class JNSL : DataSourceManager
	{
		// Token: 0x060003CD RID: 973 RVA: 0x0001D403 File Offset: 0x0001B603
		public JNSL(TimeLine timeline)
		{
			this.a = timeline;
			base.DynamicFiltering = true;
			base.HasNonGroupedView = true;
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060003CE RID: 974 RVA: 0x0001D420 File Offset: 0x0001B620
		public override bool InvokeRequired
		{
			get
			{
				return this.a.InvokeRequired;
			}
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0001D430 File Offset: 0x0001B630
		protected override DataTable GetDataTableCore(IList list)
		{
			BindingSource bindingSource = list as BindingSource;
			if (bindingSource != null)
			{
				DataView dataView = bindingSource.List as DataView;
				if (dataView != null)
				{
					return dataView.Table;
				}
			}
			return base.GetDataTableCore(list);
		}

		// Token: 0x060003D0 RID: 976 RVA: 0x0001D464 File Offset: 0x0001B664
		public override void Invoke(Delegate method, params object[] args)
		{
			this.a.Invoke(method, args);
		}

		// Token: 0x060003D1 RID: 977 RVA: 0x0001D474 File Offset: 0x0001B674
		protected override void OnRowChange(JanusRow row, RowChangeType change)
		{
			base.OnRowChange(row, change);
			if (this.a != null && row.RootRow == base.RootRow)
			{
				switch (change)
				{
				case RowChangeType.Change:
				case RowChangeType.Add:
				case RowChangeType.ExpandedChanged:
					this.a.U();
					return;
				case RowChangeType.Delete:
					this.a.U();
					return;
				case RowChangeType.Move:
				case RowChangeType.TotalChanged:
					break;
				case RowChangeType.ChildRowReset:
					this.a.p();
					this.a.U();
					break;
				case RowChangeType.VisibleChanged:
					this.a.U();
					return;
				case RowChangeType.BeforeDelete:
					this.a.a(row);
					this.a.U();
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x0001D521 File Offset: 0x0001B721
		internal void a()
		{
			base.RootTable = new JNSK(this.a);
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x0001D534 File Offset: 0x0001B734
		protected override JanusFieldBase CreateJanusField()
		{
			return new TimeLineField();
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x0001D53B File Offset: 0x0001B73B
		protected override JanusTableBase CreateJanusTable()
		{
			return new JNSK(this.a);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x0001D548 File Offset: 0x0001B748
		protected override void OnDataRowRead(DataHolderRow row)
		{
			if (row.Tag == null)
			{
				row.Tag = new JNSG();
			}
			if (this.a != null)
			{
				this.a.d(row);
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x0001D574 File Offset: 0x0001B774
		protected override void OnDataRowDelete(DataHolderRow row)
		{
			JNSG jnsg = row.Tag as JNSG;
			if (jnsg != null && jnsg.a != null)
			{
				jnsg.a.Selected = false;
				jnsg.a.a = null;
				jnsg.a.a = null;
				row.Tag = null;
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x0001D5C3 File Offset: 0x0001B7C3
		protected override void GroupComputeEnd()
		{
			this.a.U();
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0001D5D0 File Offset: 0x0001B7D0
		internal static TimeLineItem a(JanusRow A_0)
		{
			JanusDataRow janusDataRow = A_0 as JanusDataRow;
			if (janusDataRow != null)
			{
				JNSG jnsg = janusDataRow.DataHolder.Tag as JNSG;
				if (jnsg != null)
				{
					return jnsg.a;
				}
			}
			return null;
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0001D604 File Offset: 0x0001B804
		internal TimeLineGroupRow a(JanusGroupRow A_1)
		{
			JNSH jnsh = A_1.Tag as JNSH;
			if (jnsh == null)
			{
				jnsh = new JNSH();
				A_1.Tag = jnsh;
				jnsh.a = this.a(A_1);
			}
			return jnsh.a;
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0001D640 File Offset: 0x0001B840
		protected override object CreateNewRow(JanusNewDataRow row)
		{
			return this.a.a(row);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0001D650 File Offset: 0x0001B850
		private TimeLineGroupRow a(JanusRow A_1)
		{
			TimeLineGroupRow timeLineGroupRow = new TimeLineGroupRow(A_1 as JanusGroupRow, this.a);
			this.a.a(timeLineGroupRow);
			return timeLineGroupRow;
		}

		// Token: 0x04000166 RID: 358
		private TimeLine a;
	}
}
