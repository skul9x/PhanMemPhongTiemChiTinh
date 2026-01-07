using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000DF RID: 223
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_Dichvu_Comiengiam_A5 : Component, ICachedReport
	{
		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x000171DC File Offset: 0x000153DC
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x000171EF File Offset: 0x000153EF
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

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x06000D64 RID: 3428 RVA: 0x000171F4 File Offset: 0x000153F4
		// (set) Token: 0x06000D65 RID: 3429 RVA: 0x00017207 File Offset: 0x00015407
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

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0001720C File Offset: 0x0001540C
		// (set) Token: 0x06000D67 RID: 3431 RVA: 0x00017223 File Offset: 0x00015423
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

		// Token: 0x06000D68 RID: 3432 RVA: 0x00017228 File Offset: 0x00015428
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_Dichvu_Comiengiam_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x00017250 File Offset: 0x00015450
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
