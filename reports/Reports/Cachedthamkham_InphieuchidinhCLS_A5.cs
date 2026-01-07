using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A7 RID: 167
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuchidinhCLS_A5 : Component, ICachedReport
	{
		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x00012424 File Offset: 0x00010624
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x00012437 File Offset: 0x00010637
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

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0001243C File Offset: 0x0001063C
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x0001244F File Offset: 0x0001064F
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

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x00012454 File Offset: 0x00010654
		// (set) Token: 0x06000A39 RID: 2617 RVA: 0x0001246B File Offset: 0x0001066B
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

		// Token: 0x06000A3A RID: 2618 RVA: 0x00012470 File Offset: 0x00010670
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuchidinhCLS_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x00012498 File Offset: 0x00010698
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
