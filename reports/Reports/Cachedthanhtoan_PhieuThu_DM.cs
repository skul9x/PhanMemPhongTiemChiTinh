using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000105 RID: 261
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_PhieuThu_DM : Component, ICachedReport
	{
		// Token: 0x17000A92 RID: 2706
		// (get) Token: 0x06000F9B RID: 3995 RVA: 0x0001A8F0 File Offset: 0x00018AF0
		// (set) Token: 0x06000F9C RID: 3996 RVA: 0x0001A903 File Offset: 0x00018B03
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

		// Token: 0x17000A93 RID: 2707
		// (get) Token: 0x06000F9D RID: 3997 RVA: 0x0001A908 File Offset: 0x00018B08
		// (set) Token: 0x06000F9E RID: 3998 RVA: 0x0001A91B File Offset: 0x00018B1B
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

		// Token: 0x17000A94 RID: 2708
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x0001A920 File Offset: 0x00018B20
		// (set) Token: 0x06000FA0 RID: 4000 RVA: 0x0001A937 File Offset: 0x00018B37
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

		// Token: 0x06000FA1 RID: 4001 RVA: 0x0001A93C File Offset: 0x00018B3C
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_PhieuThu_DM
			{
				Site = this.Site
			};
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x0001A964 File Offset: 0x00018B64
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
