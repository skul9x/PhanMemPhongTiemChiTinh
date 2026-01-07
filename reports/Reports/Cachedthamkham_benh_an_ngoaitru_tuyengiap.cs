using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000099 RID: 153
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_benh_an_ngoaitru_tuyengiap : Component, ICachedReport
	{
		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x0600097B RID: 2427 RVA: 0x00011350 File Offset: 0x0000F550
		// (set) Token: 0x0600097C RID: 2428 RVA: 0x00011363 File Offset: 0x0000F563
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

		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x0600097D RID: 2429 RVA: 0x00011368 File Offset: 0x0000F568
		// (set) Token: 0x0600097E RID: 2430 RVA: 0x0001137B File Offset: 0x0000F57B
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

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x0600097F RID: 2431 RVA: 0x00011380 File Offset: 0x0000F580
		// (set) Token: 0x06000980 RID: 2432 RVA: 0x00011397 File Offset: 0x0000F597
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

		// Token: 0x06000981 RID: 2433 RVA: 0x0001139C File Offset: 0x0000F59C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_benh_an_ngoaitru_tuyengiap
			{
				Site = this.Site
			};
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x000113C4 File Offset: 0x0000F5C4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
