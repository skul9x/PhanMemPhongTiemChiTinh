using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B1 RID: 177
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuDiennao_A4 : Component, ICachedReport
	{
		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00013360 File Offset: 0x00011560
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00013373 File Offset: 0x00011573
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

		// Token: 0x1700076B RID: 1899
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00013378 File Offset: 0x00011578
		// (set) Token: 0x06000AD2 RID: 2770 RVA: 0x0001338B File Offset: 0x0001158B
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

		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06000AD3 RID: 2771 RVA: 0x00013390 File Offset: 0x00011590
		// (set) Token: 0x06000AD4 RID: 2772 RVA: 0x000133A7 File Offset: 0x000115A7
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

		// Token: 0x06000AD5 RID: 2773 RVA: 0x000133AC File Offset: 0x000115AC
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuDiennao_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x000133D4 File Offset: 0x000115D4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
