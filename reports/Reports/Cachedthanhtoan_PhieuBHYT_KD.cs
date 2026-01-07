using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000EB RID: 235
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_KD : Component, ICachedReport
	{
		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06000E1D RID: 3613 RVA: 0x00018448 File Offset: 0x00016648
		// (set) Token: 0x06000E1E RID: 3614 RVA: 0x0001845B File Offset: 0x0001665B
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

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06000E1F RID: 3615 RVA: 0x00018460 File Offset: 0x00016660
		// (set) Token: 0x06000E20 RID: 3616 RVA: 0x00018473 File Offset: 0x00016673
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

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x00018478 File Offset: 0x00016678
		// (set) Token: 0x06000E22 RID: 3618 RVA: 0x0001848F File Offset: 0x0001668F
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

		// Token: 0x06000E23 RID: 3619 RVA: 0x00018494 File Offset: 0x00016694
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_KD
			{
				Site = this.Site
			};
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x000184BC File Offset: 0x000166BC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
