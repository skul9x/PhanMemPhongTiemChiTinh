using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000127 RID: 295
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaovanchuyennoibo_theongay : Component, ICachedReport
	{
		// Token: 0x17000BFA RID: 3066
		// (get) Token: 0x060011AD RID: 4525 RVA: 0x0001DD28 File Offset: 0x0001BF28
		// (set) Token: 0x060011AE RID: 4526 RVA: 0x0001DD3B File Offset: 0x0001BF3B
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

		// Token: 0x17000BFB RID: 3067
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0001DD40 File Offset: 0x0001BF40
		// (set) Token: 0x060011B0 RID: 4528 RVA: 0x0001DD53 File Offset: 0x0001BF53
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

		// Token: 0x17000BFC RID: 3068
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0001DD58 File Offset: 0x0001BF58
		// (set) Token: 0x060011B2 RID: 4530 RVA: 0x0001DD6F File Offset: 0x0001BF6F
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

		// Token: 0x060011B3 RID: 4531 RVA: 0x0001DD74 File Offset: 0x0001BF74
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaovanchuyennoibo_theongay
			{
				Site = this.Site
			};
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x0001DD9C File Offset: 0x0001BF9C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
