using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000103 RID: 259
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuThu : Component, ICachedReport
	{
		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06000F80 RID: 3968 RVA: 0x0001A674 File Offset: 0x00018874
		// (set) Token: 0x06000F81 RID: 3969 RVA: 0x0001A687 File Offset: 0x00018887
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

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06000F82 RID: 3970 RVA: 0x0001A68C File Offset: 0x0001888C
		// (set) Token: 0x06000F83 RID: 3971 RVA: 0x0001A69F File Offset: 0x0001889F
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

		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0001A6A4 File Offset: 0x000188A4
		// (set) Token: 0x06000F85 RID: 3973 RVA: 0x0001A6BB File Offset: 0x000188BB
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

		// Token: 0x06000F86 RID: 3974 RVA: 0x0001A6C0 File Offset: 0x000188C0
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuThu
			{
				Site = this.Site
			};
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x0001A6E8 File Offset: 0x000188E8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
