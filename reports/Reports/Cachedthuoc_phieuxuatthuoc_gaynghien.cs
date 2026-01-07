using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200014B RID: 331
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieuxuatthuoc_gaynghien : Component, ICachedReport
	{
		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x060013DF RID: 5087 RVA: 0x00021490 File Offset: 0x0001F690
		// (set) Token: 0x060013E0 RID: 5088 RVA: 0x000214A3 File Offset: 0x0001F6A3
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

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x000214A8 File Offset: 0x0001F6A8
		// (set) Token: 0x060013E2 RID: 5090 RVA: 0x000214BB File Offset: 0x0001F6BB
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

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x060013E3 RID: 5091 RVA: 0x000214C0 File Offset: 0x0001F6C0
		// (set) Token: 0x060013E4 RID: 5092 RVA: 0x000214D7 File Offset: 0x0001F6D7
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

		// Token: 0x060013E5 RID: 5093 RVA: 0x000214DC File Offset: 0x0001F6DC
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieuxuatthuoc_gaynghien
			{
				Site = this.Site
			};
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00021504 File Offset: 0x0001F704
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
