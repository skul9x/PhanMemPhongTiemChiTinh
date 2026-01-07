using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000FB RID: 251
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuDV : Component, ICachedReport
	{
		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x00019C60 File Offset: 0x00017E60
		// (set) Token: 0x06000F14 RID: 3860 RVA: 0x00019C73 File Offset: 0x00017E73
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

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x00019C78 File Offset: 0x00017E78
		// (set) Token: 0x06000F16 RID: 3862 RVA: 0x00019C8B File Offset: 0x00017E8B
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

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00019C90 File Offset: 0x00017E90
		// (set) Token: 0x06000F18 RID: 3864 RVA: 0x00019CA7 File Offset: 0x00017EA7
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

		// Token: 0x06000F19 RID: 3865 RVA: 0x00019CAC File Offset: 0x00017EAC
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuDV
			{
				Site = this.Site
			};
		}

		// Token: 0x06000F1A RID: 3866 RVA: 0x00019CD4 File Offset: 0x00017ED4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
