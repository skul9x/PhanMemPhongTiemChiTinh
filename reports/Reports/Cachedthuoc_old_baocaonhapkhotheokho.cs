using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000113 RID: 275
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_old_baocaonhapkhotheokho : Component, ICachedReport
	{
		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x0001BE68 File Offset: 0x0001A068
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x0001BE7B File Offset: 0x0001A07B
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

		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0001BE80 File Offset: 0x0001A080
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0001BE93 File Offset: 0x0001A093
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

		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0001BE98 File Offset: 0x0001A098
		// (set) Token: 0x0600107A RID: 4218 RVA: 0x0001BEAF File Offset: 0x0001A0AF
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

		// Token: 0x0600107B RID: 4219 RVA: 0x0001BEB4 File Offset: 0x0001A0B4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_old_baocaonhapkhotheokho
			{
				Site = this.Site
			};
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0001BEDC File Offset: 0x0001A0DC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
