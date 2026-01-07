using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000129 RID: 297
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaovanchuyennoibo_theothuoc : Component, ICachedReport
	{
		// Token: 0x17000C0F RID: 3087
		// (get) Token: 0x060011CC RID: 4556 RVA: 0x0001E034 File Offset: 0x0001C234
		// (set) Token: 0x060011CD RID: 4557 RVA: 0x0001E047 File Offset: 0x0001C247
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

		// Token: 0x17000C10 RID: 3088
		// (get) Token: 0x060011CE RID: 4558 RVA: 0x0001E04C File Offset: 0x0001C24C
		// (set) Token: 0x060011CF RID: 4559 RVA: 0x0001E05F File Offset: 0x0001C25F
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

		// Token: 0x17000C11 RID: 3089
		// (get) Token: 0x060011D0 RID: 4560 RVA: 0x0001E064 File Offset: 0x0001C264
		// (set) Token: 0x060011D1 RID: 4561 RVA: 0x0001E07B File Offset: 0x0001C27B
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

		// Token: 0x060011D2 RID: 4562 RVA: 0x0001E080 File Offset: 0x0001C280
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaovanchuyennoibo_theothuoc
			{
				Site = this.Site
			};
		}

		// Token: 0x060011D3 RID: 4563 RVA: 0x0001E0A8 File Offset: 0x0001C2A8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
