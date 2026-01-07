using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200011D RID: 285
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaothuochethan_theongay : Component, ICachedReport
	{
		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0001CD5C File Offset: 0x0001AF5C
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0001CD6F File Offset: 0x0001AF6F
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

		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0001CD74 File Offset: 0x0001AF74
		// (set) Token: 0x06001111 RID: 4369 RVA: 0x0001CD87 File Offset: 0x0001AF87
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

		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0001CD8C File Offset: 0x0001AF8C
		// (set) Token: 0x06001113 RID: 4371 RVA: 0x0001CDA3 File Offset: 0x0001AFA3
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

		// Token: 0x06001114 RID: 4372 RVA: 0x0001CDA8 File Offset: 0x0001AFA8
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaothuochethan_theongay
			{
				Site = this.Site
			};
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0001CDD0 File Offset: 0x0001AFD0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
