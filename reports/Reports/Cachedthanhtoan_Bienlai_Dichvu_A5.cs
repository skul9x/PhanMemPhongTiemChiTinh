using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000DB RID: 219
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_Dichvu_A5 : Component, ICachedReport
	{
		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06000D17 RID: 3351 RVA: 0x000169F0 File Offset: 0x00014BF0
		// (set) Token: 0x06000D18 RID: 3352 RVA: 0x00016A03 File Offset: 0x00014C03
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

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x00016A08 File Offset: 0x00014C08
		// (set) Token: 0x06000D1A RID: 3354 RVA: 0x00016A1B File Offset: 0x00014C1B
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

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06000D1B RID: 3355 RVA: 0x00016A20 File Offset: 0x00014C20
		// (set) Token: 0x06000D1C RID: 3356 RVA: 0x00016A37 File Offset: 0x00014C37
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

		// Token: 0x06000D1D RID: 3357 RVA: 0x00016A3C File Offset: 0x00014C3C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_Dichvu_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x00016A64 File Offset: 0x00014C64
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
