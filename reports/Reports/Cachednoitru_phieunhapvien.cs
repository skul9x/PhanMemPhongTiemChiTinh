using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000035 RID: 53
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachednoitru_phieunhapvien : Component, ICachedReport
	{
		// Token: 0x17000258 RID: 600
		// (get) Token: 0x06000357 RID: 855 RVA: 0x000076E0 File Offset: 0x000058E0
		// (set) Token: 0x06000358 RID: 856 RVA: 0x000076F3 File Offset: 0x000058F3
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

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000359 RID: 857 RVA: 0x000076F8 File Offset: 0x000058F8
		// (set) Token: 0x0600035A RID: 858 RVA: 0x0000770B File Offset: 0x0000590B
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

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x0600035B RID: 859 RVA: 0x00007710 File Offset: 0x00005910
		// (set) Token: 0x0600035C RID: 860 RVA: 0x00007727 File Offset: 0x00005927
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

		// Token: 0x0600035D RID: 861 RVA: 0x0000772C File Offset: 0x0000592C
		public virtual ReportDocument CreateReport()
		{
			return new noitru_phieunhapvien
			{
				Site = this.Site
			};
		}

		// Token: 0x0600035E RID: 862 RVA: 0x00007754 File Offset: 0x00005954
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
