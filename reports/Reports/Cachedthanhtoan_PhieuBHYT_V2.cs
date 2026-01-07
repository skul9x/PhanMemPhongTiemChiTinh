using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F5 RID: 245
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_V2 : Component, ICachedReport
	{
		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x000193F0 File Offset: 0x000175F0
		// (set) Token: 0x06000EBC RID: 3772 RVA: 0x00019403 File Offset: 0x00017603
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

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06000EBD RID: 3773 RVA: 0x00019408 File Offset: 0x00017608
		// (set) Token: 0x06000EBE RID: 3774 RVA: 0x0001941B File Offset: 0x0001761B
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

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06000EBF RID: 3775 RVA: 0x00019420 File Offset: 0x00017620
		// (set) Token: 0x06000EC0 RID: 3776 RVA: 0x00019437 File Offset: 0x00017637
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

		// Token: 0x06000EC1 RID: 3777 RVA: 0x0001943C File Offset: 0x0001763C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_V2
			{
				Site = this.Site
			};
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00019464 File Offset: 0x00017664
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
