using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000185 RID: 389
	public class ReportObject
	{
		// Token: 0x06000709 RID: 1801 RVA: 0x0001B744 File Offset: 0x0001A744
		internal ReportObject()
		{
			this.m_OffsetInSection = default(TwipPoint);
			this.m_Size = default(TwipSize);
			this.m_Margins = default(PageMargins);
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0001B79C File Offset: 0x0001A79C
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x0001B7B4 File Offset: 0x0001A7B4
		internal TwipPoint OffsetInSection
		{
			get
			{
				return this.m_OffsetInSection;
			}
			set
			{
				this.m_OffsetInSection = value;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0001B7C0 File Offset: 0x0001A7C0
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x0001B7D8 File Offset: 0x0001A7D8
		internal TwipSize Size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0001B7E4 File Offset: 0x0001A7E4
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x0001B7FC File Offset: 0x0001A7FC
		internal PageMargins Margins
		{
			get
			{
				return this.m_Margins;
			}
			set
			{
				this.m_Margins = value;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x0001B808 File Offset: 0x0001A808
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x0001B820 File Offset: 0x0001A820
		internal virtual string ToolTip
		{
			get
			{
				return this.m_ToolTip;
			}
			set
			{
				this.m_ToolTip = value;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x0001B82C File Offset: 0x0001A82C
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x0001B844 File Offset: 0x0001A844
		internal string ObjectName
		{
			get
			{
				return this.m_ObjectName;
			}
			set
			{
				this.m_ObjectName = value;
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x0001B850 File Offset: 0x0001A850
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x0001B868 File Offset: 0x0001A868
		internal ReportPartBookmark ReportPartBookmark
		{
			get
			{
				return this.m_ReportPartBookmark;
			}
			set
			{
				this.m_ReportPartBookmark = value;
			}
		}

		// Token: 0x04000F9C RID: 3996
		protected TwipPoint m_OffsetInSection;

		// Token: 0x04000F9D RID: 3997
		protected TwipSize m_Size;

		// Token: 0x04000F9E RID: 3998
		protected PageMargins m_Margins;

		// Token: 0x04000F9F RID: 3999
		protected string m_ToolTip = null;

		// Token: 0x04000FA0 RID: 4000
		protected string m_ObjectName = null;

		// Token: 0x04000FA1 RID: 4001
		protected ReportPartBookmark m_ReportPartBookmark = null;

		// Token: 0x04000FA2 RID: 4002
		protected bool m_ShowDefaultTooltip = false;
	}
}
