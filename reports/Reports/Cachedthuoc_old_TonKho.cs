using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000157 RID: 343
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_TonKho : Component, ICachedReport
	{
		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x06001474 RID: 5236 RVA: 0x000221A4 File Offset: 0x000203A4
		// (set) Token: 0x06001475 RID: 5237 RVA: 0x000221B7 File Offset: 0x000203B7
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

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x000221BC File Offset: 0x000203BC
		// (set) Token: 0x06001477 RID: 5239 RVA: 0x000221CF File Offset: 0x000203CF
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

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x000221D4 File Offset: 0x000203D4
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x000221EB File Offset: 0x000203EB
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

		// Token: 0x0600147A RID: 5242 RVA: 0x000221F0 File Offset: 0x000203F0
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_TonKho
			{
				Site = this.Site
			};
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x00022218 File Offset: 0x00020418
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
