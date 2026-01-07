using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200014F RID: 335
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_tke_thop_thuocTKE_THOP_THUOC : Component, ICachedReport
	{
		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06001413 RID: 5139 RVA: 0x00021940 File Offset: 0x0001FB40
		// (set) Token: 0x06001414 RID: 5140 RVA: 0x00021953 File Offset: 0x0001FB53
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

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06001415 RID: 5141 RVA: 0x00021958 File Offset: 0x0001FB58
		// (set) Token: 0x06001416 RID: 5142 RVA: 0x0002196B File Offset: 0x0001FB6B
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

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06001417 RID: 5143 RVA: 0x00021970 File Offset: 0x0001FB70
		// (set) Token: 0x06001418 RID: 5144 RVA: 0x00021987 File Offset: 0x0001FB87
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

		// Token: 0x06001419 RID: 5145 RVA: 0x0002198C File Offset: 0x0001FB8C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_tke_thop_thuocTKE_THOP_THUOC
			{
				Site = this.Site
			};
		}

		// Token: 0x0600141A RID: 5146 RVA: 0x000219B4 File Offset: 0x0001FBB4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
