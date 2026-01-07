using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D9 RID: 217
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_Dichvu_A4 : Component, ICachedReport
	{
		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06000CF5 RID: 3317 RVA: 0x00016678 File Offset: 0x00014878
		// (set) Token: 0x06000CF6 RID: 3318 RVA: 0x0001668B File Offset: 0x0001488B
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

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06000CF7 RID: 3319 RVA: 0x00016690 File Offset: 0x00014890
		// (set) Token: 0x06000CF8 RID: 3320 RVA: 0x000166A3 File Offset: 0x000148A3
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

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06000CF9 RID: 3321 RVA: 0x000166A8 File Offset: 0x000148A8
		// (set) Token: 0x06000CFA RID: 3322 RVA: 0x000166BF File Offset: 0x000148BF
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

		// Token: 0x06000CFB RID: 3323 RVA: 0x000166C4 File Offset: 0x000148C4
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_Dichvu_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000CFC RID: 3324 RVA: 0x000166EC File Offset: 0x000148EC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
