using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000027 RID: 39
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedquaythuoc_bienlaithanhtoan_A5 : Component, ICachedReport
	{
		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000606C File Offset: 0x0000426C
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000607F File Offset: 0x0000427F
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

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00006084 File Offset: 0x00004284
		// (set) Token: 0x06000279 RID: 633 RVA: 0x00006097 File Offset: 0x00004297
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000609C File Offset: 0x0000429C
		// (set) Token: 0x0600027B RID: 635 RVA: 0x000060B3 File Offset: 0x000042B3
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

		// Token: 0x0600027C RID: 636 RVA: 0x000060B8 File Offset: 0x000042B8
		public virtual ReportDocument CreateReport()
		{
			return new quaythuoc_bienlaithanhtoan_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x0600027D RID: 637 RVA: 0x000060E0 File Offset: 0x000042E0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
