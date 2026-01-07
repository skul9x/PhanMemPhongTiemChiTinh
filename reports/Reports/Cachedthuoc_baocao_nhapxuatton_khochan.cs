using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000133 RID: 307
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_baocao_nhapxuatton_khochan : Component, ICachedReport
	{
		// Token: 0x17000C97 RID: 3223
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x0001F3CC File Offset: 0x0001D5CC
		// (set) Token: 0x06001287 RID: 4743 RVA: 0x0001F3DF File Offset: 0x0001D5DF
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

		// Token: 0x17000C98 RID: 3224
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x0001F3E4 File Offset: 0x0001D5E4
		// (set) Token: 0x06001289 RID: 4745 RVA: 0x0001F3F7 File Offset: 0x0001D5F7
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

		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0001F3FC File Offset: 0x0001D5FC
		// (set) Token: 0x0600128B RID: 4747 RVA: 0x0001F413 File Offset: 0x0001D613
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

		// Token: 0x0600128C RID: 4748 RVA: 0x0001F418 File Offset: 0x0001D618
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_baocao_nhapxuatton_khochan
			{
				Site = this.Site
			};
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x0001F440 File Offset: 0x0001D640
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
