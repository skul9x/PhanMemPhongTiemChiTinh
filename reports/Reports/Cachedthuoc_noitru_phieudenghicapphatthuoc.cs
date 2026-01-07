using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200013B RID: 315
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_noitru_phieudenghicapphatthuoc : Component, ICachedReport
	{
		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0001FE28 File Offset: 0x0001E028
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x0001FE3B File Offset: 0x0001E03B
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

		// Token: 0x17000CDF RID: 3295
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0001FE40 File Offset: 0x0001E040
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x0001FE53 File Offset: 0x0001E053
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

		// Token: 0x17000CE0 RID: 3296
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0001FE58 File Offset: 0x0001E058
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x0001FE6F File Offset: 0x0001E06F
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

		// Token: 0x060012FB RID: 4859 RVA: 0x0001FE74 File Offset: 0x0001E074
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_noitru_phieudenghicapphatthuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060012FC RID: 4860 RVA: 0x0001FE9C File Offset: 0x0001E09C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
