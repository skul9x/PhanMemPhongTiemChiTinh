using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B9 RID: 185
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InPhieutomtatdieutringoaitru_A5 : Component, ICachedReport
	{
		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00013C30 File Offset: 0x00011E30
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00013C43 File Offset: 0x00011E43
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

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06000B35 RID: 2869 RVA: 0x00013C48 File Offset: 0x00011E48
		// (set) Token: 0x06000B36 RID: 2870 RVA: 0x00013C5B File Offset: 0x00011E5B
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

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06000B37 RID: 2871 RVA: 0x00013C60 File Offset: 0x00011E60
		// (set) Token: 0x06000B38 RID: 2872 RVA: 0x00013C77 File Offset: 0x00011E77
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

		// Token: 0x06000B39 RID: 2873 RVA: 0x00013C7C File Offset: 0x00011E7C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InPhieutomtatdieutringoaitru_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00013CA4 File Offset: 0x00011EA4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
