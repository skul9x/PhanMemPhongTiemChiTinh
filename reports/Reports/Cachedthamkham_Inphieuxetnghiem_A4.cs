using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000BB RID: 187
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_Inphieuxetnghiem_A4 : Component, ICachedReport
	{
		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x00013E88 File Offset: 0x00012088
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00013E9B File Offset: 0x0001209B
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

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x00013EA0 File Offset: 0x000120A0
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00013EB3 File Offset: 0x000120B3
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

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00013EB8 File Offset: 0x000120B8
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00013ECF File Offset: 0x000120CF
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

		// Token: 0x06000B53 RID: 2899 RVA: 0x00013ED4 File Offset: 0x000120D4
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_Inphieuxetnghiem_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00013EFC File Offset: 0x000120FC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
