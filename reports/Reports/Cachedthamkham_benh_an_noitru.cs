using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200009B RID: 155
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_benh_an_noitru : Component, ICachedReport
	{
		// Token: 0x17000699 RID: 1689
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x000114F4 File Offset: 0x0000F6F4
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x00011507 File Offset: 0x0000F707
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

		// Token: 0x1700069A RID: 1690
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0001150C File Offset: 0x0000F70C
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0001151F File Offset: 0x0000F71F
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

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x00011524 File Offset: 0x0000F724
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x0001153B File Offset: 0x0000F73B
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

		// Token: 0x06000996 RID: 2454 RVA: 0x00011540 File Offset: 0x0000F740
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_benh_an_noitru
			{
				Site = this.Site
			};
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00011568 File Offset: 0x0000F768
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
