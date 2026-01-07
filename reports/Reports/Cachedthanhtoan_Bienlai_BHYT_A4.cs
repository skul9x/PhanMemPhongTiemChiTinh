using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D1 RID: 209
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthanhtoan_Bienlai_BHYT_A4 : Component, ICachedReport
	{
		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x0001594C File Offset: 0x00013B4C
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x0001595F File Offset: 0x00013B5F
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

		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x00015964 File Offset: 0x00013B64
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x00015977 File Offset: 0x00013B77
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

		// Token: 0x1700086F RID: 2159
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x0001597C File Offset: 0x00013B7C
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00015993 File Offset: 0x00013B93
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

		// Token: 0x06000C78 RID: 3192 RVA: 0x00015998 File Offset: 0x00013B98
		public virtual ReportDocument CreateReport()
		{
			return new thanhtoan_Bienlai_BHYT_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x000159C0 File Offset: 0x00013BC0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
