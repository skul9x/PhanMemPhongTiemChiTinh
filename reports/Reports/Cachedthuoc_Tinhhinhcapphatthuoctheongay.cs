using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200014D RID: 333
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_Tinhhinhcapphatthuoctheongay : Component, ICachedReport
	{
		// Token: 0x17000D87 RID: 3463
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x000216C4 File Offset: 0x0001F8C4
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x000216D7 File Offset: 0x0001F8D7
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

		// Token: 0x17000D88 RID: 3464
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x000216DC File Offset: 0x0001F8DC
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x000216EF File Offset: 0x0001F8EF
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

		// Token: 0x17000D89 RID: 3465
		// (get) Token: 0x060013FC RID: 5116 RVA: 0x000216F4 File Offset: 0x0001F8F4
		// (set) Token: 0x060013FD RID: 5117 RVA: 0x0002170B File Offset: 0x0001F90B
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

		// Token: 0x060013FE RID: 5118 RVA: 0x00021710 File Offset: 0x0001F910
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_Tinhhinhcapphatthuoctheongay
			{
				Site = this.Site
			};
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00021738 File Offset: 0x0001F938
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
