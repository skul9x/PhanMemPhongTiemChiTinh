using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A5 RID: 165
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuchidinhCLS_A4 : Component, ICachedReport
	{
		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x00012160 File Offset: 0x00010360
		// (set) Token: 0x06000A18 RID: 2584 RVA: 0x00012173 File Offset: 0x00010373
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

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06000A19 RID: 2585 RVA: 0x00012178 File Offset: 0x00010378
		// (set) Token: 0x06000A1A RID: 2586 RVA: 0x0001218B File Offset: 0x0001038B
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

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06000A1B RID: 2587 RVA: 0x00012190 File Offset: 0x00010390
		// (set) Token: 0x06000A1C RID: 2588 RVA: 0x000121A7 File Offset: 0x000103A7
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

		// Token: 0x06000A1D RID: 2589 RVA: 0x000121AC File Offset: 0x000103AC
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuchidinhCLS_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x000121D4 File Offset: 0x000103D4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
