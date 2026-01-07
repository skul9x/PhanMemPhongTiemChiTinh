using System;
using CrystalDecisions.CrystalReports.TSLV;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000183 RID: 387
	public class ReportPartBookmark : ReportPartID
	{
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0001B5F4 File Offset: 0x0001A5F4
		public ReportPartBookmarkType BookmarkType
		{
			get
			{
				return this.m_BookmarkType;
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001B60C File Offset: 0x0001A60C
		public override object Clone()
		{
			return new ReportPartBookmark
			{
				DataContext = base.DataContext,
				ObjectName = base.ObjectName,
				ReportUri = base.ReportUri
			};
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001B64C File Offset: 0x0001A64C
		[CLSCompliant(false)]
		public bool load(TSLVReader tslvReader, bool bIsReportPartBookmark, bool bIsReportPartDrillDown)
		{
			bool flag = false;
			if (tslvReader.UnreadBytesForCurRec() > 0)
			{
				base.ReportUri = tslvReader.ReadString(ref flag);
				if (flag)
				{
					return flag;
				}
				base.ObjectName = tslvReader.ReadString(ref flag);
				if (flag)
				{
					return flag;
				}
				base.DataContext = tslvReader.ReadString(ref flag);
				if (bIsReportPartBookmark)
				{
					this.m_BookmarkType = ReportPartBookmarkType.Bookmark;
				}
				else if (bIsReportPartDrillDown)
				{
					this.m_BookmarkType = ReportPartBookmarkType.Drilldown;
				}
			}
			return flag;
		}

		// Token: 0x04000F99 RID: 3993
		private ReportPartBookmarkType m_BookmarkType = ReportPartBookmarkType.Bookmark;
	}
}
