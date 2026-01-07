using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000093 RID: 147
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedKYDONG_CRPT_TKE_THOP_THUOC : Component, ICachedReport
	{
		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x00010D68 File Offset: 0x0000EF68
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x00010D7B File Offset: 0x0000EF7B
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

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00010D80 File Offset: 0x0000EF80
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x00010D93 File Offset: 0x0000EF93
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

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00010D98 File Offset: 0x0000EF98
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x00010DAF File Offset: 0x0000EFAF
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

		// Token: 0x0600093B RID: 2363 RVA: 0x00010DB4 File Offset: 0x0000EFB4
		public virtual ReportDocument CreateReport()
		{
			return new KYDONG_CRPT_TKE_THOP_THUOC
			{
				Site = this.Site
			};
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00010DDC File Offset: 0x0000EFDC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
