using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000CD RID: 205
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_subreport_Inphieutomtatdieutrigoaitru_A4 : Component, ICachedReport
	{
		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x0001549C File Offset: 0x0001369C
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x000154AF File Offset: 0x000136AF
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

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x000154B4 File Offset: 0x000136B4
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x000154C7 File Offset: 0x000136C7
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

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x000154CC File Offset: 0x000136CC
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x000154E3 File Offset: 0x000136E3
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

		// Token: 0x06000C44 RID: 3140 RVA: 0x000154E8 File Offset: 0x000136E8
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_subreport_Inphieutomtatdieutrigoaitru_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00015510 File Offset: 0x00013710
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
