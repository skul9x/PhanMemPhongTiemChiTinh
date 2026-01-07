using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000145 RID: 325
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_phieunhaptrakho : Component, ICachedReport
	{
		// Token: 0x17000D41 RID: 3393
		// (get) Token: 0x0600138A RID: 5002 RVA: 0x00020C8C File Offset: 0x0001EE8C
		// (set) Token: 0x0600138B RID: 5003 RVA: 0x00020C9F File Offset: 0x0001EE9F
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

		// Token: 0x17000D42 RID: 3394
		// (get) Token: 0x0600138C RID: 5004 RVA: 0x00020CA4 File Offset: 0x0001EEA4
		// (set) Token: 0x0600138D RID: 5005 RVA: 0x00020CB7 File Offset: 0x0001EEB7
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

		// Token: 0x17000D43 RID: 3395
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x00020CBC File Offset: 0x0001EEBC
		// (set) Token: 0x0600138F RID: 5007 RVA: 0x00020CD3 File Offset: 0x0001EED3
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

		// Token: 0x06001390 RID: 5008 RVA: 0x00020CD8 File Offset: 0x0001EED8
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_phieunhaptrakho
			{
				Site = this.Site
			};
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00020D00 File Offset: 0x0001EF00
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
