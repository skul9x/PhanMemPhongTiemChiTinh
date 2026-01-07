using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000057 RID: 87
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_thethuoc_chitiet : Component, ICachedReport
	{
		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x0000AC80 File Offset: 0x00008E80
		// (set) Token: 0x06000574 RID: 1396 RVA: 0x0000AC93 File Offset: 0x00008E93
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000575 RID: 1397 RVA: 0x0000AC98 File Offset: 0x00008E98
		// (set) Token: 0x06000576 RID: 1398 RVA: 0x0000ACAB File Offset: 0x00008EAB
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

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000577 RID: 1399 RVA: 0x0000ACB0 File Offset: 0x00008EB0
		// (set) Token: 0x06000578 RID: 1400 RVA: 0x0000ACC7 File Offset: 0x00008EC7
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

		// Token: 0x06000579 RID: 1401 RVA: 0x0000ACCC File Offset: 0x00008ECC
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_thethuoc_chitiet
			{
				Site = this.Site
			};
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0000ACF4 File Offset: 0x00008EF4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
