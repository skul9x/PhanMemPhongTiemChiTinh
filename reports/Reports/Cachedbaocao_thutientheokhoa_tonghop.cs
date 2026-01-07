using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000005 RID: 5
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_thutientheokhoa_tonghop : Component, ICachedReport
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600003A RID: 58 RVA: 0x0000264C File Offset: 0x0000084C
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000265F File Offset: 0x0000085F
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

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002664 File Offset: 0x00000864
		// (set) Token: 0x0600003D RID: 61 RVA: 0x00002677 File Offset: 0x00000877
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

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600003E RID: 62 RVA: 0x0000267C File Offset: 0x0000087C
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002693 File Offset: 0x00000893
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

		// Token: 0x06000040 RID: 64 RVA: 0x00002698 File Offset: 0x00000898
		public virtual ReportDocument CreateReport()
		{
			return new baocao_thutientheokhoa_tonghop
			{
				Site = this.Site
			};
		}

		// Token: 0x06000041 RID: 65 RVA: 0x000026C0 File Offset: 0x000008C0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
