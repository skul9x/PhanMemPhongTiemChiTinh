using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000141 RID: 321
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieucapphat_thuockhoa_PHIEUCAPPHATTHUOCKHOA : Component, ICachedReport
	{
		// Token: 0x17000D1B RID: 3355
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x00020704 File Offset: 0x0001E904
		// (set) Token: 0x06001351 RID: 4945 RVA: 0x00020717 File Offset: 0x0001E917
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

		// Token: 0x17000D1C RID: 3356
		// (get) Token: 0x06001352 RID: 4946 RVA: 0x0002071C File Offset: 0x0001E91C
		// (set) Token: 0x06001353 RID: 4947 RVA: 0x0002072F File Offset: 0x0001E92F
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

		// Token: 0x17000D1D RID: 3357
		// (get) Token: 0x06001354 RID: 4948 RVA: 0x00020734 File Offset: 0x0001E934
		// (set) Token: 0x06001355 RID: 4949 RVA: 0x0002074B File Offset: 0x0001E94B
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

		// Token: 0x06001356 RID: 4950 RVA: 0x00020750 File Offset: 0x0001E950
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieucapphat_thuockhoa_PHIEUCAPPHATTHUOCKHOA
			{
				Site = this.Site
			};
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00020778 File Offset: 0x0001E978
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
