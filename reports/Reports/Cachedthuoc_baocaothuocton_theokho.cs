using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000055 RID: 85
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocaothuocton_theokho : Component, ICachedReport
	{
		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0000A974 File Offset: 0x00008B74
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0000A987 File Offset: 0x00008B87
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

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0000A98C File Offset: 0x00008B8C
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0000A99F File Offset: 0x00008B9F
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

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0000A9BB File Offset: 0x00008BBB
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

		// Token: 0x0600055A RID: 1370 RVA: 0x0000A9C0 File Offset: 0x00008BC0
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocaothuocton_theokho
			{
				Site = this.Site
			};
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0000A9E8 File Offset: 0x00008BE8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
