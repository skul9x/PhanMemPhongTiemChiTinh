using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000077 RID: 119
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_14A_CU : Component, ICachedReport
	{
		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x0000DFF0 File Offset: 0x0000C1F0
		// (set) Token: 0x06000770 RID: 1904 RVA: 0x0000E003 File Offset: 0x0000C203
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

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x0000E008 File Offset: 0x0000C208
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x0000E01B File Offset: 0x0000C21B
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

		// Token: 0x1700052E RID: 1326
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x0000E020 File Offset: 0x0000C220
		// (set) Token: 0x06000774 RID: 1908 RVA: 0x0000E037 File Offset: 0x0000C237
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

		// Token: 0x06000775 RID: 1909 RVA: 0x0000E03C File Offset: 0x0000C23C
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_14A_CU
			{
				Site = this.Site
			};
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0000E064 File Offset: 0x0000C264
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
