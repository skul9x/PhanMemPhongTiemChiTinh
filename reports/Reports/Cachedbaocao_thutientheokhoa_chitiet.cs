using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000003 RID: 3
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_thutientheokhoa_chitiet : Component, ICachedReport
	{
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000231C File Offset: 0x0000051C
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000232F File Offset: 0x0000052F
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

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002334 File Offset: 0x00000534
		// (set) Token: 0x0600001D RID: 29 RVA: 0x00002347 File Offset: 0x00000547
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

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000234C File Offset: 0x0000054C
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002363 File Offset: 0x00000563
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

		// Token: 0x06000020 RID: 32 RVA: 0x00002368 File Offset: 0x00000568
		public virtual ReportDocument CreateReport()
		{
			return new baocao_thutientheokhoa_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002390 File Offset: 0x00000590
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
