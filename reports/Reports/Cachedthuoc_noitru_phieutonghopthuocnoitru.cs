using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200003B RID: 59
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_noitru_phieutonghopthuocnoitru : Component, ICachedReport
	{
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00007FBC File Offset: 0x000061BC
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x00007FCF File Offset: 0x000061CF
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

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00007FD4 File Offset: 0x000061D4
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x00007FE7 File Offset: 0x000061E7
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

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060003B6 RID: 950 RVA: 0x00007FEC File Offset: 0x000061EC
		// (set) Token: 0x060003B7 RID: 951 RVA: 0x00008003 File Offset: 0x00006203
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

		// Token: 0x060003B8 RID: 952 RVA: 0x00008008 File Offset: 0x00006208
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_noitru_phieutonghopthuocnoitru
			{
				Site = this.Site
			};
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00008030 File Offset: 0x00006230
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
