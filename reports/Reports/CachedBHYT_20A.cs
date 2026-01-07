using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200007B RID: 123
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_20A : Component, ICachedReport
	{
		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x060007A9 RID: 1961 RVA: 0x0000E578 File Offset: 0x0000C778
		// (set) Token: 0x060007AA RID: 1962 RVA: 0x0000E58B File Offset: 0x0000C78B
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

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x060007AB RID: 1963 RVA: 0x0000E590 File Offset: 0x0000C790
		// (set) Token: 0x060007AC RID: 1964 RVA: 0x0000E5A3 File Offset: 0x0000C7A3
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

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x060007AD RID: 1965 RVA: 0x0000E5A8 File Offset: 0x0000C7A8
		// (set) Token: 0x060007AE RID: 1966 RVA: 0x0000E5BF File Offset: 0x0000C7BF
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

		// Token: 0x060007AF RID: 1967 RVA: 0x0000E5C4 File Offset: 0x0000C7C4
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_20A
			{
				Site = this.Site
			};
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x0000E5EC File Offset: 0x0000C7EC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
