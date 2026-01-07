using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200009F RID: 159
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_benh_an_thuong : Component, ICachedReport
	{
		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x060009BA RID: 2490 RVA: 0x0001183C File Offset: 0x0000FA3C
		// (set) Token: 0x060009BB RID: 2491 RVA: 0x0001184F File Offset: 0x0000FA4F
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

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x060009BC RID: 2492 RVA: 0x00011854 File Offset: 0x0000FA54
		// (set) Token: 0x060009BD RID: 2493 RVA: 0x00011867 File Offset: 0x0000FA67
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

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x060009BE RID: 2494 RVA: 0x0001186C File Offset: 0x0000FA6C
		// (set) Token: 0x060009BF RID: 2495 RVA: 0x00011883 File Offset: 0x0000FA83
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

		// Token: 0x060009C0 RID: 2496 RVA: 0x00011888 File Offset: 0x0000FA88
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_benh_an_thuong
			{
				Site = this.Site
			};
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x000118B0 File Offset: 0x0000FAB0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
