using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000DD RID: 221
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_Dichvu_Comiengiam_A4 : Component, ICachedReport
	{
		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00016DF8 File Offset: 0x00014FF8
		// (set) Token: 0x06000D3E RID: 3390 RVA: 0x00016E0B File Offset: 0x0001500B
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

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06000D3F RID: 3391 RVA: 0x00016E10 File Offset: 0x00015010
		// (set) Token: 0x06000D40 RID: 3392 RVA: 0x00016E23 File Offset: 0x00015023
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

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06000D41 RID: 3393 RVA: 0x00016E28 File Offset: 0x00015028
		// (set) Token: 0x06000D42 RID: 3394 RVA: 0x00016E3F File Offset: 0x0001503F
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

		// Token: 0x06000D43 RID: 3395 RVA: 0x00016E44 File Offset: 0x00015044
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_Dichvu_Comiengiam_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000D44 RID: 3396 RVA: 0x00016E6C File Offset: 0x0001506C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
