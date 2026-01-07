using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000AF RID: 175
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_Inphieuchidinhtach_A5 : Component, ICachedReport
	{
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x0001300C File Offset: 0x0001120C
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x0001301F File Offset: 0x0001121F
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00013024 File Offset: 0x00011224
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x00013037 File Offset: 0x00011237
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0001303C File Offset: 0x0001123C
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x00013053 File Offset: 0x00011253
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

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00013058 File Offset: 0x00011258
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_Inphieuchidinhtach_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00013080 File Offset: 0x00011280
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
