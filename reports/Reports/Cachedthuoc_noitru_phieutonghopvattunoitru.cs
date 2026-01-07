using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200003D RID: 61
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_noitru_phieutonghopvattunoitru : Component, ICachedReport
	{
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00008280 File Offset: 0x00006480
		// (set) Token: 0x060003D0 RID: 976 RVA: 0x00008293 File Offset: 0x00006493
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

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00008298 File Offset: 0x00006498
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x000082AB File Offset: 0x000064AB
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

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060003D3 RID: 979 RVA: 0x000082B0 File Offset: 0x000064B0
		// (set) Token: 0x060003D4 RID: 980 RVA: 0x000082C7 File Offset: 0x000064C7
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

		// Token: 0x060003D5 RID: 981 RVA: 0x000082CC File Offset: 0x000064CC
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_noitru_phieutonghopvattunoitru
			{
				Site = this.Site
			};
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x000082F4 File Offset: 0x000064F4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
