using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000137 RID: 311
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_danhmucthuoc : Component, ICachedReport
	{
		// Token: 0x17000CBE RID: 3262
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x0001F978 File Offset: 0x0001DB78
		// (set) Token: 0x060012C2 RID: 4802 RVA: 0x0001F98B File Offset: 0x0001DB8B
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

		// Token: 0x17000CBF RID: 3263
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0001F990 File Offset: 0x0001DB90
		// (set) Token: 0x060012C4 RID: 4804 RVA: 0x0001F9A3 File Offset: 0x0001DBA3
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

		// Token: 0x17000CC0 RID: 3264
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x0001F9A8 File Offset: 0x0001DBA8
		// (set) Token: 0x060012C6 RID: 4806 RVA: 0x0001F9BF File Offset: 0x0001DBBF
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

		// Token: 0x060012C7 RID: 4807 RVA: 0x0001F9C4 File Offset: 0x0001DBC4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_danhmucthuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x0001F9EC File Offset: 0x0001DBEC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
