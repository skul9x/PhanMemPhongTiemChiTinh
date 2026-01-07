using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000033 RID: 51
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_BHYT_A5_miengiam : Component, ICachedReport
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x0600033E RID: 830 RVA: 0x000074AC File Offset: 0x000056AC
		// (set) Token: 0x0600033F RID: 831 RVA: 0x000074BF File Offset: 0x000056BF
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

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000340 RID: 832 RVA: 0x000074C4 File Offset: 0x000056C4
		// (set) Token: 0x06000341 RID: 833 RVA: 0x000074D7 File Offset: 0x000056D7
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000342 RID: 834 RVA: 0x000074DC File Offset: 0x000056DC
		// (set) Token: 0x06000343 RID: 835 RVA: 0x000074F3 File Offset: 0x000056F3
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

		// Token: 0x06000344 RID: 836 RVA: 0x000074F8 File Offset: 0x000056F8
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_BHYT_A5_miengiam
			{
				Site = this.Site
			};
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00007520 File Offset: 0x00005720
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
