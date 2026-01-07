using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000097 RID: 151
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_benh_an_ngoaitru : Component, ICachedReport
	{
		// Token: 0x17000683 RID: 1667
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x000111AC File Offset: 0x0000F3AC
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x000111BF File Offset: 0x0000F3BF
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

		// Token: 0x17000684 RID: 1668
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x000111C4 File Offset: 0x0000F3C4
		// (set) Token: 0x06000969 RID: 2409 RVA: 0x000111D7 File Offset: 0x0000F3D7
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

		// Token: 0x17000685 RID: 1669
		// (get) Token: 0x0600096A RID: 2410 RVA: 0x000111DC File Offset: 0x0000F3DC
		// (set) Token: 0x0600096B RID: 2411 RVA: 0x000111F3 File Offset: 0x0000F3F3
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

		// Token: 0x0600096C RID: 2412 RVA: 0x000111F8 File Offset: 0x0000F3F8
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_benh_an_ngoaitru
			{
				Site = this.Site
			};
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00011220 File Offset: 0x0000F420
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
