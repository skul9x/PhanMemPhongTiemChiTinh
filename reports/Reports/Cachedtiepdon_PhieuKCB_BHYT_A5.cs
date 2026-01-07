using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200015F RID: 351
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedtiepdon_PhieuKCB_BHYT_A5 : Component, ICachedReport
	{
		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x00022B94 File Offset: 0x00020D94
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x00022BA7 File Offset: 0x00020DA7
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

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x00022BAC File Offset: 0x00020DAC
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x00022BBF File Offset: 0x00020DBF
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

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x00022BC4 File Offset: 0x00020DC4
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x00022BDB File Offset: 0x00020DDB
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

		// Token: 0x060014E6 RID: 5350 RVA: 0x00022BE0 File Offset: 0x00020DE0
		public virtual ReportDocument CreateReport()
		{
			return new tiepdon_PhieuKCB_BHYT_A5
			{
				Site = this.Site
			};
		}

		// Token: 0x060014E7 RID: 5351 RVA: 0x00022C08 File Offset: 0x00020E08
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
