using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000081 RID: 129
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_25A_CT_MAU2 : Component, ICachedReport
	{
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x0000EF98 File Offset: 0x0000D198
		// (set) Token: 0x0600080E RID: 2062 RVA: 0x0000EFAB File Offset: 0x0000D1AB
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

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600080F RID: 2063 RVA: 0x0000EFB0 File Offset: 0x0000D1B0
		// (set) Token: 0x06000810 RID: 2064 RVA: 0x0000EFC3 File Offset: 0x0000D1C3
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

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x0000EFC8 File Offset: 0x0000D1C8
		// (set) Token: 0x06000812 RID: 2066 RVA: 0x0000EFDF File Offset: 0x0000D1DF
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

		// Token: 0x06000813 RID: 2067 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_25A_CT_MAU2
			{
				Site = this.Site
			};
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0000F00C File Offset: 0x0000D20C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
