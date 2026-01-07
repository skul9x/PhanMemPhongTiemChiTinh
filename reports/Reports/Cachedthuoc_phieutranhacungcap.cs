using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000045 RID: 69
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieutranhacungcap : Component, ICachedReport
	{
		// Token: 0x17000311 RID: 785
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x000091A4 File Offset: 0x000073A4
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x000091B7 File Offset: 0x000073B7
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x000091BC File Offset: 0x000073BC
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x000091CF File Offset: 0x000073CF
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

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x000091D4 File Offset: 0x000073D4
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x000091EB File Offset: 0x000073EB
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

		// Token: 0x06000466 RID: 1126 RVA: 0x000091F0 File Offset: 0x000073F0
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieutranhacungcap
			{
				Site = this.Site
			};
		}

		// Token: 0x06000467 RID: 1127 RVA: 0x00009218 File Offset: 0x00007418
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
