using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000165 RID: 357
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedtiepdon_PHIEUKHAM_NHIET : Component, ICachedReport
	{
		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x00023350 File Offset: 0x00021550
		// (set) Token: 0x06001534 RID: 5428 RVA: 0x00023363 File Offset: 0x00021563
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

		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x00023368 File Offset: 0x00021568
		// (set) Token: 0x06001536 RID: 5430 RVA: 0x0002337B File Offset: 0x0002157B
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

		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x00023380 File Offset: 0x00021580
		// (set) Token: 0x06001538 RID: 5432 RVA: 0x00023397 File Offset: 0x00021597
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

		// Token: 0x06001539 RID: 5433 RVA: 0x0002339C File Offset: 0x0002159C
		public virtual ReportDocument CreateReport()
		{
			return new tiepdon_PHIEUKHAM_NHIET
			{
				Site = this.Site
			};
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x000233C4 File Offset: 0x000215C4
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
