using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000075 RID: 117
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_05A_TH : Component, ICachedReport
	{
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0000DD2C File Offset: 0x0000BF2C
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x0000DD3F File Offset: 0x0000BF3F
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

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x0000DD44 File Offset: 0x0000BF44
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x0000DD57 File Offset: 0x0000BF57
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

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x0000DD73 File Offset: 0x0000BF73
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

		// Token: 0x06000758 RID: 1880 RVA: 0x0000DD78 File Offset: 0x0000BF78
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_05A_TH
			{
				Site = this.Site
			};
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x0000DDA0 File Offset: 0x0000BFA0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
