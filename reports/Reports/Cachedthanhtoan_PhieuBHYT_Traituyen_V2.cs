using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F3 RID: 243
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_Traituyen_V2 : Component, ICachedReport
	{
		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06000E9D RID: 3741 RVA: 0x00019108 File Offset: 0x00017308
		// (set) Token: 0x06000E9E RID: 3742 RVA: 0x0001911B File Offset: 0x0001731B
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

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06000E9F RID: 3743 RVA: 0x00019120 File Offset: 0x00017320
		// (set) Token: 0x06000EA0 RID: 3744 RVA: 0x00019133 File Offset: 0x00017333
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

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06000EA1 RID: 3745 RVA: 0x00019138 File Offset: 0x00017338
		// (set) Token: 0x06000EA2 RID: 3746 RVA: 0x0001914F File Offset: 0x0001734F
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

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00019154 File Offset: 0x00017354
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_Traituyen_V2
			{
				Site = this.Site
			};
		}

		// Token: 0x06000EA4 RID: 3748 RVA: 0x0001917C File Offset: 0x0001737C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
