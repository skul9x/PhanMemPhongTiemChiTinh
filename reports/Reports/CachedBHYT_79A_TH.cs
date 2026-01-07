using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000087 RID: 135
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBHYT_79A_TH : Component, ICachedReport
	{
		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x06000872 RID: 2162 RVA: 0x0000F9DC File Offset: 0x0000DBDC
		// (set) Token: 0x06000873 RID: 2163 RVA: 0x0000F9EF File Offset: 0x0000DBEF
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

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06000874 RID: 2164 RVA: 0x0000F9F4 File Offset: 0x0000DBF4
		// (set) Token: 0x06000875 RID: 2165 RVA: 0x0000FA07 File Offset: 0x0000DC07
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

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x06000876 RID: 2166 RVA: 0x0000FA0C File Offset: 0x0000DC0C
		// (set) Token: 0x06000877 RID: 2167 RVA: 0x0000FA23 File Offset: 0x0000DC23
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

		// Token: 0x06000878 RID: 2168 RVA: 0x0000FA28 File Offset: 0x0000DC28
		public virtual ReportDocument CreateReport()
		{
			return new BHYT_79A_TH
			{
				Site = this.Site
			};
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x0000FA50 File Offset: 0x0000DC50
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
