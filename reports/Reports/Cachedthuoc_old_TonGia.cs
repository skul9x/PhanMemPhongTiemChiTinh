using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000155 RID: 341
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_TonGia : Component, ICachedReport
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x00022000 File Offset: 0x00020200
		// (set) Token: 0x06001460 RID: 5216 RVA: 0x00022013 File Offset: 0x00020213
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

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x00022018 File Offset: 0x00020218
		// (set) Token: 0x06001462 RID: 5218 RVA: 0x0002202B File Offset: 0x0002022B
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

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x00022030 File Offset: 0x00020230
		// (set) Token: 0x06001464 RID: 5220 RVA: 0x00022047 File Offset: 0x00020247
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

		// Token: 0x06001465 RID: 5221 RVA: 0x0002204C File Offset: 0x0002024C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_TonGia
			{
				Site = this.Site
			};
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x00022074 File Offset: 0x00020274
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
