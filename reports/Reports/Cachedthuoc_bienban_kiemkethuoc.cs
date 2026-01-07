using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000121 RID: 289
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_bienban_kiemkethuoc : Component, ICachedReport
	{
		// Token: 0x17000BBA RID: 3002
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0001D3E0 File Offset: 0x0001B5E0
		// (set) Token: 0x06001150 RID: 4432 RVA: 0x0001D3F3 File Offset: 0x0001B5F3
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

		// Token: 0x17000BBB RID: 3003
		// (get) Token: 0x06001151 RID: 4433 RVA: 0x0001D3F8 File Offset: 0x0001B5F8
		// (set) Token: 0x06001152 RID: 4434 RVA: 0x0001D40B File Offset: 0x0001B60B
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

		// Token: 0x17000BBC RID: 3004
		// (get) Token: 0x06001153 RID: 4435 RVA: 0x0001D410 File Offset: 0x0001B610
		// (set) Token: 0x06001154 RID: 4436 RVA: 0x0001D427 File Offset: 0x0001B627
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

		// Token: 0x06001155 RID: 4437 RVA: 0x0001D42C File Offset: 0x0001B62C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_bienban_kiemkethuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x06001156 RID: 4438 RVA: 0x0001D454 File Offset: 0x0001B654
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
