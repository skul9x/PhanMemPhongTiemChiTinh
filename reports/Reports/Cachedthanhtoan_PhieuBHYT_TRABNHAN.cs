using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000ED RID: 237
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuBHYT_TRABNHAN : Component, ICachedReport
	{
		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x00018754 File Offset: 0x00016954
		// (set) Token: 0x06000E3D RID: 3645 RVA: 0x00018767 File Offset: 0x00016967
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

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0001876C File Offset: 0x0001696C
		// (set) Token: 0x06000E3F RID: 3647 RVA: 0x0001877F File Offset: 0x0001697F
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

		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00018784 File Offset: 0x00016984
		// (set) Token: 0x06000E41 RID: 3649 RVA: 0x0001879B File Offset: 0x0001699B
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

		// Token: 0x06000E42 RID: 3650 RVA: 0x000187A0 File Offset: 0x000169A0
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuBHYT_TRABNHAN
			{
				Site = this.Site
			};
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x000187C8 File Offset: 0x000169C8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
