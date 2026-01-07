using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000091 RID: 145
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedCRPT_PHIEU_CAPPHATNOITRU_NEW : Component, ICachedReport
	{
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x00010B10 File Offset: 0x0000ED10
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x00010B23 File Offset: 0x0000ED23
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

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x00010B28 File Offset: 0x0000ED28
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x00010B3B File Offset: 0x0000ED3B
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

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x00010B40 File Offset: 0x0000ED40
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x00010B57 File Offset: 0x0000ED57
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

		// Token: 0x06000921 RID: 2337 RVA: 0x00010B5C File Offset: 0x0000ED5C
		public virtual ReportDocument CreateReport()
		{
			return new CRPT_PHIEU_CAPPHATNOITRU_NEW
			{
				Site = this.Site
			};
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00010B84 File Offset: 0x0000ED84
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
