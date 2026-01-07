using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000151 RID: 337
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_tke_xnhan_thuoc_theongay : Component, ICachedReport
	{
		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x0600142E RID: 5166 RVA: 0x00021BBC File Offset: 0x0001FDBC
		// (set) Token: 0x0600142F RID: 5167 RVA: 0x00021BCF File Offset: 0x0001FDCF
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

		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06001430 RID: 5168 RVA: 0x00021BD4 File Offset: 0x0001FDD4
		// (set) Token: 0x06001431 RID: 5169 RVA: 0x00021BE7 File Offset: 0x0001FDE7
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

		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06001432 RID: 5170 RVA: 0x00021BEC File Offset: 0x0001FDEC
		// (set) Token: 0x06001433 RID: 5171 RVA: 0x00021C03 File Offset: 0x0001FE03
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

		// Token: 0x06001434 RID: 5172 RVA: 0x00021C08 File Offset: 0x0001FE08
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_tke_xnhan_thuoc_theongay
			{
				Site = this.Site
			};
		}

		// Token: 0x06001435 RID: 5173 RVA: 0x00021C30 File Offset: 0x0001FE30
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
