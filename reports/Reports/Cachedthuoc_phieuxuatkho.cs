using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000149 RID: 329
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieuxuatkho : Component, ICachedReport
	{
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x060013C5 RID: 5061 RVA: 0x00021238 File Offset: 0x0001F438
		// (set) Token: 0x060013C6 RID: 5062 RVA: 0x0002124B File Offset: 0x0001F44B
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

		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x060013C7 RID: 5063 RVA: 0x00021250 File Offset: 0x0001F450
		// (set) Token: 0x060013C8 RID: 5064 RVA: 0x00021263 File Offset: 0x0001F463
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

		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x060013C9 RID: 5065 RVA: 0x00021268 File Offset: 0x0001F468
		// (set) Token: 0x060013CA RID: 5066 RVA: 0x0002127F File Offset: 0x0001F47F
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

		// Token: 0x060013CB RID: 5067 RVA: 0x00021284 File Offset: 0x0001F484
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieuxuatkho
			{
				Site = this.Site
			};
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x000212AC File Offset: 0x0001F4AC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
