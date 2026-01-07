using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000101 RID: 257
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuKCB : Component, ICachedReport
	{
		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0001A3F8 File Offset: 0x000185F8
		// (set) Token: 0x06000F66 RID: 3942 RVA: 0x0001A40B File Offset: 0x0001860B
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

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0001A410 File Offset: 0x00018610
		// (set) Token: 0x06000F68 RID: 3944 RVA: 0x0001A423 File Offset: 0x00018623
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

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0001A428 File Offset: 0x00018628
		// (set) Token: 0x06000F6A RID: 3946 RVA: 0x0001A43F File Offset: 0x0001863F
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

		// Token: 0x06000F6B RID: 3947 RVA: 0x0001A444 File Offset: 0x00018644
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuKCB
			{
				Site = this.Site
			};
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0001A46C File Offset: 0x0001866C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
