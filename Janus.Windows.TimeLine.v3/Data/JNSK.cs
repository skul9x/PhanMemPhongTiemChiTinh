using System;
using System.Collections;
using Janus.Data;

namespace Janus.Windows.TimeLine.Data
{
	// Token: 0x02000048 RID: 72
	internal class JNSK : JanusTableBase
	{
		// Token: 0x060007FA RID: 2042 RVA: 0x00030255 File Offset: 0x0002E455
		internal JNSK(TimeLine timeLine)
		{
			this.a = timeLine;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00030264 File Offset: 0x0002E464
		internal TimeLine a()
		{
			return this.a;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0003026C File Offset: 0x0002E46C
		internal void a(TimeLine A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00030275 File Offset: 0x0002E475
		protected override JanusFieldCollectionBase CreateFieldCollection()
		{
			return new TimeLineFieldCollection(this);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x0003027D File Offset: 0x0002E47D
		protected override JanusGroupCollectionBase CreateGroupsCollection()
		{
			return new TimeLineGroupCollection(this);
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00030285 File Offset: 0x0002E485
		protected override JanusStoredFilterCollectionBase CreateStoredFiltersCollection()
		{
			return new TimeLineStoredFilterCollection(this);
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x0003028D File Offset: 0x0002E48D
		protected override JanusGroupTotalCollectionBase CreateGroupTotalCollection()
		{
			return new TimeLineGroupHeaderTotalCollection(this);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00030295 File Offset: 0x0002E495
		protected override JanusConditionBase CreateCondition()
		{
			return new TimeLineFilterCondition();
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0003029C File Offset: 0x0002E49C
		protected override int CompareDataRows(JanusDataRow drx, JanusDataRow dry)
		{
			if (drx.RootRow == this.a.ai().NonGroupedRootRow)
			{
				return base.CompareDataRows(drx, dry);
			}
			TimeLineItem timeLineItem = JNSL.a(drx);
			TimeLineItem timeLineItem2 = JNSL.a(dry);
			if (timeLineItem == null || timeLineItem2 == null)
			{
				return base.CompareDataRows(drx, dry);
			}
			DateTime t = timeLineItem.StartTime;
			DateTime dateTime = timeLineItem2.StartTime;
			if (timeLineItem.EstimatedStartTime != DateTime.MinValue && timeLineItem.EstimatedStartTime < t)
			{
				t = timeLineItem.EstimatedStartTime;
			}
			if (timeLineItem2.EstimatedStartTime != DateTime.MinValue && timeLineItem2.EstimatedStartTime < dateTime)
			{
				dateTime = timeLineItem2.EstimatedStartTime;
			}
			int num = t.CompareTo(dateTime);
			if (num != 0)
			{
				return num;
			}
			num = -timeLineItem.EndTime.CompareTo(timeLineItem2.EndTime);
			if (num != 0)
			{
				return num;
			}
			return base.CompareDataRows(drx, dry);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x0003037C File Offset: 0x0002E57C
		private void a(JanusRow A_1, TimeLineGroup A_2)
		{
			JanusGroupRow janusGroupRow = A_1 as JanusGroupRow;
			if (janusGroupRow != null && janusGroupRow.Group == A_2)
			{
				janusGroupRow.Expanded = true;
				return;
			}
			foreach (object obj in ((IEnumerable)A_1.Rows))
			{
				JanusRow a_ = (JanusRow)obj;
				this.a(a_, A_2);
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x000303F4 File Offset: 0x0002E5F4
		protected override void OnGroupSettingsChanged(CollectionChangeType change, JanusGroupBase group)
		{
			base.OnGroupSettingsChanged(change, group);
			if (this.a() != null && this.a().ShowLastGroupAsRowHeader && base.BaseGroups.Count > 0)
			{
				TimeLineGroup timeLineGroup = (TimeLineGroup)((IJanusGroupCollection)base.BaseGroups)[base.BaseGroups.Count - 1];
				if (this.a().GroupMode == GroupMode.Collapsed)
				{
					if (this.a().RowHeaderGroupMode == GroupMode.Expanded)
					{
						this.a(this.a().ai().RootRow, timeLineGroup);
						return;
					}
				}
				else if (this.a().RowHeaderGroupMode == GroupMode.Collapsed)
				{
					this.a().CollapseGroup(timeLineGroup);
				}
			}
		}

		// Token: 0x04000355 RID: 853
		private TimeLine a;
	}
}
