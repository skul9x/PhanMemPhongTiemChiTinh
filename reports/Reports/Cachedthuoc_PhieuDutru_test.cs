using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000053 RID: 83
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_PhieuDutru_test : Component, ICachedReport
	{
		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0000A5B4 File Offset: 0x000087B4
		// (set) Token: 0x06000531 RID: 1329 RVA: 0x0000A5C7 File Offset: 0x000087C7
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

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000532 RID: 1330 RVA: 0x0000A5CC File Offset: 0x000087CC
		// (set) Token: 0x06000533 RID: 1331 RVA: 0x0000A5DF File Offset: 0x000087DF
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

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x0000A5E4 File Offset: 0x000087E4
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x0000A5FB File Offset: 0x000087FB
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

		// Token: 0x06000536 RID: 1334 RVA: 0x0000A600 File Offset: 0x00008800
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_PhieuDutru_test
			{
				Site = this.Site
			};
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0000A628 File Offset: 0x00008828
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
