using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000BF RID: 191
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuXQ_A4 : Component, ICachedReport
	{
		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00014338 File Offset: 0x00012538
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x0001434B File Offset: 0x0001254B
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

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x00014350 File Offset: 0x00012550
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x00014363 File Offset: 0x00012563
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

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x00014368 File Offset: 0x00012568
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x0001437F File Offset: 0x0001257F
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

		// Token: 0x06000B87 RID: 2951 RVA: 0x00014384 File Offset: 0x00012584
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuXQ_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x000143AC File Offset: 0x000125AC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
