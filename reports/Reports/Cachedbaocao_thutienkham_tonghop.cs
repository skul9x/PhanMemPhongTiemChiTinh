using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000007 RID: 7
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_thutienkham_tonghop : Component, ICachedReport
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002934 File Offset: 0x00000B34
		// (set) Token: 0x06000059 RID: 89 RVA: 0x00002947 File Offset: 0x00000B47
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

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600005A RID: 90 RVA: 0x0000294C File Offset: 0x00000B4C
		// (set) Token: 0x0600005B RID: 91 RVA: 0x0000295F File Offset: 0x00000B5F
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

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002964 File Offset: 0x00000B64
		// (set) Token: 0x0600005D RID: 93 RVA: 0x0000297B File Offset: 0x00000B7B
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

		// Token: 0x0600005E RID: 94 RVA: 0x00002980 File Offset: 0x00000B80
		public virtual ReportDocument CreateReport()
		{
			return new baocao_thutienkham_tonghop
			{
				Site = this.Site
			};
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000029A8 File Offset: 0x00000BA8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
