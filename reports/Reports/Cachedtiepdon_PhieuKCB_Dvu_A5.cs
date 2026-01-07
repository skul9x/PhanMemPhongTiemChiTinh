using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000163 RID: 355
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedtiepdon_PhieuKCB_Dvu_A5 : Component, ICachedReport
	{
		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06001518 RID: 5400 RVA: 0x000230D4 File Offset: 0x000212D4
		// (set) Token: 0x06001519 RID: 5401 RVA: 0x000230E7 File Offset: 0x000212E7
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

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x0600151A RID: 5402 RVA: 0x000230EC File Offset: 0x000212EC
		// (set) Token: 0x0600151B RID: 5403 RVA: 0x000230FF File Offset: 0x000212FF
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

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x0600151C RID: 5404 RVA: 0x00023104 File Offset: 0x00021304
		// (set) Token: 0x0600151D RID: 5405 RVA: 0x0002311B File Offset: 0x0002131B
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

		// Token: 0x0600151E RID: 5406 RVA: 0x00023120 File Offset: 0x00021320
		public virtual ReportDocument CreateReport()
		{
			return new tiepdon_PhieuKCB_Dvu_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x00023148 File Offset: 0x00021348
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
