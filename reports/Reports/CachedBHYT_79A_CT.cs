using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000085 RID: 133
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_79A_CT : Component, ICachedReport
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x0000F640 File Offset: 0x0000D840
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x0000F653 File Offset: 0x0000D853
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool IsCacheable
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x0000F658 File Offset: 0x0000D858
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x0000F66B File Offset: 0x0000D86B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool ShareDBLogonInfo
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x0000F670 File Offset: 0x0000D870
		// (set) Token: 0x06000854 RID: 2132 RVA: 0x0000F687 File Offset: 0x0000D887
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual TimeSpan CacheTimeOut
		{
			get
			{
				return CachedReportConstants.DEFAULT_TIMEOUT;
			}
			set
			{
			}
		}

		// Token: 0x06000855 RID: 2133 RVA: 0x0000F68C File Offset: 0x0000D88C
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_79A_CT
			{
				Site = this.Site
			};
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x0000F6B4 File Offset: 0x0000D8B4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
