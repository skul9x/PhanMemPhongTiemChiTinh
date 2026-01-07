using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200011B RID: 283
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaothuochethan_theokho : Component, ICachedReport
	{
		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0001CA50 File Offset: 0x0001AC50
		// (set) Token: 0x060010F0 RID: 4336 RVA: 0x0001CA63 File Offset: 0x0001AC63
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

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0001CA68 File Offset: 0x0001AC68
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0001CA7B File Offset: 0x0001AC7B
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

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0001CA80 File Offset: 0x0001AC80
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0001CA97 File Offset: 0x0001AC97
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

		// Token: 0x060010F5 RID: 4341 RVA: 0x0001CA9C File Offset: 0x0001AC9C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaothuochethan_theokho
			{
				Site = this.Site
			};
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0001CAC4 File Offset: 0x0001ACC4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
