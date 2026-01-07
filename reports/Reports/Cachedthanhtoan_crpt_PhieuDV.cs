using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E1 RID: 225
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_crpt_PhieuDV : Component, ICachedReport
	{
		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x06000D81 RID: 3457 RVA: 0x000174E8 File Offset: 0x000156E8
		// (set) Token: 0x06000D82 RID: 3458 RVA: 0x000174FB File Offset: 0x000156FB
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

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06000D83 RID: 3459 RVA: 0x00017500 File Offset: 0x00015700
		// (set) Token: 0x06000D84 RID: 3460 RVA: 0x00017513 File Offset: 0x00015713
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

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06000D85 RID: 3461 RVA: 0x00017518 File Offset: 0x00015718
		// (set) Token: 0x06000D86 RID: 3462 RVA: 0x0001752F File Offset: 0x0001572F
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

		// Token: 0x06000D87 RID: 3463 RVA: 0x00017534 File Offset: 0x00015734
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_crpt_PhieuDV
			{
				Site = this.Site
			};
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0001755C File Offset: 0x0001575C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
