using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A9 RID: 169
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuchidinhCLS_RIENG_A4 : Component, ICachedReport
	{
		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06000A53 RID: 2643 RVA: 0x00012730 File Offset: 0x00010930
		// (set) Token: 0x06000A54 RID: 2644 RVA: 0x00012743 File Offset: 0x00010943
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

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06000A55 RID: 2645 RVA: 0x00012748 File Offset: 0x00010948
		// (set) Token: 0x06000A56 RID: 2646 RVA: 0x0001275B File Offset: 0x0001095B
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

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06000A57 RID: 2647 RVA: 0x00012760 File Offset: 0x00010960
		// (set) Token: 0x06000A58 RID: 2648 RVA: 0x00012777 File Offset: 0x00010977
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

		// Token: 0x06000A59 RID: 2649 RVA: 0x0001277C File Offset: 0x0001097C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuchidinhCLS_RIENG_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x000127A4 File Offset: 0x000109A4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
