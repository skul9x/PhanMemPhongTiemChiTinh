using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E9 RID: 233
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_InphieuBHYT_phuthu : Component, ICachedReport
	{
		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x000180D0 File Offset: 0x000162D0
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x000180E3 File Offset: 0x000162E3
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

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06000DFD RID: 3581 RVA: 0x000180E8 File Offset: 0x000162E8
		// (set) Token: 0x06000DFE RID: 3582 RVA: 0x000180FB File Offset: 0x000162FB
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

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06000DFF RID: 3583 RVA: 0x00018100 File Offset: 0x00016300
		// (set) Token: 0x06000E00 RID: 3584 RVA: 0x00018117 File Offset: 0x00016317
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

		// Token: 0x06000E01 RID: 3585 RVA: 0x0001811C File Offset: 0x0001631C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_InphieuBHYT_phuthu
			{
				Site = this.Site
			};
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x00018144 File Offset: 0x00016344
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
