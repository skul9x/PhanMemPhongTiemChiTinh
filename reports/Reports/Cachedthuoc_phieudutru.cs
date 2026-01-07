using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000051 RID: 81
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieudutru : Component, ICachedReport
	{
		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0000A314 File Offset: 0x00008514
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0000A327 File Offset: 0x00008527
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

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0000A32C File Offset: 0x0000852C
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0000A33F File Offset: 0x0000853F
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

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0000A344 File Offset: 0x00008544
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0000A35B File Offset: 0x0000855B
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

		// Token: 0x0600051A RID: 1306 RVA: 0x0000A360 File Offset: 0x00008560
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieudutru
			{
				Site = this.Site
			};
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000A388 File Offset: 0x00008588
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
