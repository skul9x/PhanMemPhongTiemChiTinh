using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200011F RID: 287
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaothuochethan_theothuoc : Component, ICachedReport
	{
		// Token: 0x17000BA2 RID: 2978
		// (get) Token: 0x0600112D RID: 4397 RVA: 0x0001D068 File Offset: 0x0001B268
		// (set) Token: 0x0600112E RID: 4398 RVA: 0x0001D07B File Offset: 0x0001B27B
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

		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x0600112F RID: 4399 RVA: 0x0001D080 File Offset: 0x0001B280
		// (set) Token: 0x06001130 RID: 4400 RVA: 0x0001D093 File Offset: 0x0001B293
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

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x06001131 RID: 4401 RVA: 0x0001D098 File Offset: 0x0001B298
		// (set) Token: 0x06001132 RID: 4402 RVA: 0x0001D0AF File Offset: 0x0001B2AF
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

		// Token: 0x06001133 RID: 4403 RVA: 0x0001D0B4 File Offset: 0x0001B2B4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaothuochethan_theothuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0001D0DC File Offset: 0x0001B2DC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
