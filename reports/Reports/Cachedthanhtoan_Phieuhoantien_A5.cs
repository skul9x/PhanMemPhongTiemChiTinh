using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000FF RID: 255
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Phieuhoantien_A5 : Component, ICachedReport
	{
		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0001A158 File Offset: 0x00018358
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x0001A16B File Offset: 0x0001836B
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

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0001A170 File Offset: 0x00018370
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x0001A183 File Offset: 0x00018383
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

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0001A188 File Offset: 0x00018388
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x0001A19F File Offset: 0x0001839F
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

		// Token: 0x06000F4F RID: 3919 RVA: 0x0001A1A4 File Offset: 0x000183A4
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Phieuhoantien_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x06000F50 RID: 3920 RVA: 0x0001A1CC File Offset: 0x000183CC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
