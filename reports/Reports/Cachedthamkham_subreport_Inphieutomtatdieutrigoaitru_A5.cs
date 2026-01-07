using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000CF RID: 207
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_subreport_Inphieutomtatdieutrigoaitru_A5 : Component, ICachedReport
	{
		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06000C55 RID: 3157 RVA: 0x00015688 File Offset: 0x00013888
		// (set) Token: 0x06000C56 RID: 3158 RVA: 0x0001569B File Offset: 0x0001389B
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

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06000C57 RID: 3159 RVA: 0x000156A0 File Offset: 0x000138A0
		// (set) Token: 0x06000C58 RID: 3160 RVA: 0x000156B3 File Offset: 0x000138B3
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

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06000C59 RID: 3161 RVA: 0x000156B8 File Offset: 0x000138B8
		// (set) Token: 0x06000C5A RID: 3162 RVA: 0x000156CF File Offset: 0x000138CF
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

		// Token: 0x06000C5B RID: 3163 RVA: 0x000156D4 File Offset: 0x000138D4
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_subreport_Inphieutomtatdieutrigoaitru_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x000156FC File Offset: 0x000138FC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
