using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200005D RID: 93
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_thethuoc_khole : Component, ICachedReport
	{
		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0000B5C8 File Offset: 0x000097C8
		// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0000B5DB File Offset: 0x000097DB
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

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0000B5E0 File Offset: 0x000097E0
		// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0000B5F3 File Offset: 0x000097F3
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

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0000B5F8 File Offset: 0x000097F8
		// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0000B60F File Offset: 0x0000980F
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

		// Token: 0x060005D7 RID: 1495 RVA: 0x0000B614 File Offset: 0x00009814
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_thethuoc_khole
			{
				Site = this.Site
			};
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0000B63C File Offset: 0x0000983C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
