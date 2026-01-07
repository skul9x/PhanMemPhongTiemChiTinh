using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000023 RID: 35
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedquaythuoc_InDonthuocA5 : Component, ICachedReport
	{
		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600022B RID: 555 RVA: 0x00005880 File Offset: 0x00003A80
		// (set) Token: 0x0600022C RID: 556 RVA: 0x00005893 File Offset: 0x00003A93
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

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00005898 File Offset: 0x00003A98
		// (set) Token: 0x0600022E RID: 558 RVA: 0x000058AB File Offset: 0x00003AAB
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

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600022F RID: 559 RVA: 0x000058B0 File Offset: 0x00003AB0
		// (set) Token: 0x06000230 RID: 560 RVA: 0x000058C7 File Offset: 0x00003AC7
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

		// Token: 0x06000231 RID: 561 RVA: 0x000058CC File Offset: 0x00003ACC
		public virtual ReportDocument CreateReport()
		{
			return new quaythuoc_InDonthuocA5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000232 RID: 562 RVA: 0x000058F4 File Offset: 0x00003AF4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
