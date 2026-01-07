using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000AD RID: 173
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_old_Inphieuchidinhtach_A4 : Component, ICachedReport
	{
		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x06000A90 RID: 2704 RVA: 0x00012D24 File Offset: 0x00010F24
		// (set) Token: 0x06000A91 RID: 2705 RVA: 0x00012D37 File Offset: 0x00010F37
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

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x06000A92 RID: 2706 RVA: 0x00012D3C File Offset: 0x00010F3C
		// (set) Token: 0x06000A93 RID: 2707 RVA: 0x00012D4F File Offset: 0x00010F4F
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

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06000A94 RID: 2708 RVA: 0x00012D54 File Offset: 0x00010F54
		// (set) Token: 0x06000A95 RID: 2709 RVA: 0x00012D6B File Offset: 0x00010F6B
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

		// Token: 0x06000A96 RID: 2710 RVA: 0x00012D70 File Offset: 0x00010F70
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_old_Inphieuchidinhtach_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00012D98 File Offset: 0x00010F98
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
