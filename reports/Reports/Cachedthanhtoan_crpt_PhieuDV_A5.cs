using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E3 RID: 227
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_crpt_PhieuDV_A5 : Component, ICachedReport
	{
		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06000DA0 RID: 3488 RVA: 0x000177F4 File Offset: 0x000159F4
		// (set) Token: 0x06000DA1 RID: 3489 RVA: 0x00017807 File Offset: 0x00015A07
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

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06000DA2 RID: 3490 RVA: 0x0001780C File Offset: 0x00015A0C
		// (set) Token: 0x06000DA3 RID: 3491 RVA: 0x0001781F File Offset: 0x00015A1F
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

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06000DA4 RID: 3492 RVA: 0x00017824 File Offset: 0x00015A24
		// (set) Token: 0x06000DA5 RID: 3493 RVA: 0x0001783B File Offset: 0x00015A3B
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

		// Token: 0x06000DA6 RID: 3494 RVA: 0x00017840 File Offset: 0x00015A40
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_crpt_PhieuDV_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x00017868 File Offset: 0x00015A68
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
