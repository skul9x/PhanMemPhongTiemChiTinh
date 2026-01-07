using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200009D RID: 157
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_benh_an_noitru_sub : Component, ICachedReport
	{
		// Token: 0x170006A4 RID: 1700
		// (get) Token: 0x060009A5 RID: 2469 RVA: 0x00011698 File Offset: 0x0000F898
		// (set) Token: 0x060009A6 RID: 2470 RVA: 0x000116AB File Offset: 0x0000F8AB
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

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x060009A7 RID: 2471 RVA: 0x000116B0 File Offset: 0x0000F8B0
		// (set) Token: 0x060009A8 RID: 2472 RVA: 0x000116C3 File Offset: 0x0000F8C3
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

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x060009A9 RID: 2473 RVA: 0x000116C8 File Offset: 0x0000F8C8
		// (set) Token: 0x060009AA RID: 2474 RVA: 0x000116DF File Offset: 0x0000F8DF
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

		// Token: 0x060009AB RID: 2475 RVA: 0x000116E4 File Offset: 0x0000F8E4
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_benh_an_noitru_sub
			{
				Site = this.Site
			};
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0001170C File Offset: 0x0000F90C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
