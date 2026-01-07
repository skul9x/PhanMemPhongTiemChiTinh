using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000095 RID: 149
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedqhe_PhieuinGiaCLStheodoituong : Component, ICachedReport
	{
		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x00010FE4 File Offset: 0x0000F1E4
		// (set) Token: 0x06000951 RID: 2385 RVA: 0x00010FF7 File Offset: 0x0000F1F7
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

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x00010FFC File Offset: 0x0000F1FC
		// (set) Token: 0x06000953 RID: 2387 RVA: 0x0001100F File Offset: 0x0000F20F
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00011014 File Offset: 0x0000F214
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0001102B File Offset: 0x0000F22B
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

		// Token: 0x06000956 RID: 2390 RVA: 0x00011030 File Offset: 0x0000F230
		public virtual ReportDocument CreateReport()
		{
			return new qhe_PhieuinGiaCLStheodoituong
			{
				Site = this.Site
			};
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00011058 File Offset: 0x0000F258
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
