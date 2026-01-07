using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000021 RID: 33
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedquaythuoc_InDonthuocA4 : Component, ICachedReport
	{
		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00005550 File Offset: 0x00003750
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00005563 File Offset: 0x00003763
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

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600020D RID: 525 RVA: 0x00005568 File Offset: 0x00003768
		// (set) Token: 0x0600020E RID: 526 RVA: 0x0000557B File Offset: 0x0000377B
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

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00005580 File Offset: 0x00003780
		// (set) Token: 0x06000210 RID: 528 RVA: 0x00005597 File Offset: 0x00003797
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

		// Token: 0x06000211 RID: 529 RVA: 0x0000559C File Offset: 0x0000379C
		public virtual ReportDocument CreateReport()
		{
			return new quaythuoc_InDonthuocA4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000055C4 File Offset: 0x000037C4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
