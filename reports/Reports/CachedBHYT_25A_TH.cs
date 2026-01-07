using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000083 RID: 131
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_25A_TH : Component, ICachedReport
	{
		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600082C RID: 2092 RVA: 0x0000F2A4 File Offset: 0x0000D4A4
		// (set) Token: 0x0600082D RID: 2093 RVA: 0x0000F2B7 File Offset: 0x0000D4B7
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

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600082E RID: 2094 RVA: 0x0000F2BC File Offset: 0x0000D4BC
		// (set) Token: 0x0600082F RID: 2095 RVA: 0x0000F2CF File Offset: 0x0000D4CF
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

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06000830 RID: 2096 RVA: 0x0000F2D4 File Offset: 0x0000D4D4
		// (set) Token: 0x06000831 RID: 2097 RVA: 0x0000F2EB File Offset: 0x0000D4EB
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

		// Token: 0x06000832 RID: 2098 RVA: 0x0000F2F0 File Offset: 0x0000D4F0
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_25A_TH
			{
				Site = this.Site
			};
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0000F318 File Offset: 0x0000D518
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
