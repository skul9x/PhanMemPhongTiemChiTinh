using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200013D RID: 317
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_noitru_phieuxacnhan_phatthuoc_benhnhan : Component, ICachedReport
	{
		// Token: 0x17000CF3 RID: 3315
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x00020134 File Offset: 0x0001E334
		// (set) Token: 0x06001315 RID: 4885 RVA: 0x00020147 File Offset: 0x0001E347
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

		// Token: 0x17000CF4 RID: 3316
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x0002014C File Offset: 0x0001E34C
		// (set) Token: 0x06001317 RID: 4887 RVA: 0x0002015F File Offset: 0x0001E35F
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

		// Token: 0x17000CF5 RID: 3317
		// (get) Token: 0x06001318 RID: 4888 RVA: 0x00020164 File Offset: 0x0001E364
		// (set) Token: 0x06001319 RID: 4889 RVA: 0x0002017B File Offset: 0x0001E37B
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

		// Token: 0x0600131A RID: 4890 RVA: 0x00020180 File Offset: 0x0001E380
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_noitru_phieuxacnhan_phatthuoc_benhnhan
			{
				Site = this.Site
			};
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x000201A8 File Offset: 0x0001E3A8
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
