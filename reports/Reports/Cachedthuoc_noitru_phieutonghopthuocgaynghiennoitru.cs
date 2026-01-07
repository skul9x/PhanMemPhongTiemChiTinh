using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000039 RID: 57
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_noitru_phieutonghopthuocgaynghiennoitru : Component, ICachedReport
	{
		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00007CF8 File Offset: 0x00005EF8
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00007D0B File Offset: 0x00005F0B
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

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00007D10 File Offset: 0x00005F10
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00007D23 File Offset: 0x00005F23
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

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00007D28 File Offset: 0x00005F28
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00007D3F File Offset: 0x00005F3F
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

		// Token: 0x0600039B RID: 923 RVA: 0x00007D44 File Offset: 0x00005F44
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_noitru_phieutonghopthuocgaynghiennoitru
			{
				Site = this.Site
			};
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00007D6C File Offset: 0x00005F6C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
