using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D7 RID: 215
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_BHYT_A5_new : Component, ICachedReport
	{
		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x00016300 File Offset: 0x00014500
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x00016313 File Offset: 0x00014513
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

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x00016318 File Offset: 0x00014518
		// (set) Token: 0x06000CD6 RID: 3286 RVA: 0x0001632B File Offset: 0x0001452B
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

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x00016330 File Offset: 0x00014530
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x00016347 File Offset: 0x00014547
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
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

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0001634C File Offset: 0x0001454C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_BHYT_A5_new
			{
				Site = this.Site
			};
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x00016374 File Offset: 0x00014574
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
