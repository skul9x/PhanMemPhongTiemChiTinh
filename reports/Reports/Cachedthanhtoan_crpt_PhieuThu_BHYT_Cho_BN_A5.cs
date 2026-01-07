using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E5 RID: 229
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5 : Component, ICachedReport
	{
		// Token: 0x17000956 RID: 2390
		// (get) Token: 0x06000DBF RID: 3519 RVA: 0x00017B00 File Offset: 0x00015D00
		// (set) Token: 0x06000DC0 RID: 3520 RVA: 0x00017B13 File Offset: 0x00015D13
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

		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06000DC1 RID: 3521 RVA: 0x00017B18 File Offset: 0x00015D18
		// (set) Token: 0x06000DC2 RID: 3522 RVA: 0x00017B2B File Offset: 0x00015D2B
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

		// Token: 0x17000958 RID: 2392
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x00017B30 File Offset: 0x00015D30
		// (set) Token: 0x06000DC4 RID: 3524 RVA: 0x00017B47 File Offset: 0x00015D47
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

		// Token: 0x06000DC5 RID: 3525 RVA: 0x00017B4C File Offset: 0x00015D4C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x00017B74 File Offset: 0x00015D74
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
