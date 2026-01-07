using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200015D RID: 349
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedtiepdon_PhieuKCB_BHYT_A4 : Component, ICachedReport
	{
		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x000228F4 File Offset: 0x00020AF4
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x00022907 File Offset: 0x00020B07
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

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0002290C File Offset: 0x00020B0C
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x0002291F File Offset: 0x00020B1F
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

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x00022924 File Offset: 0x00020B24
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x0002293B File Offset: 0x00020B3B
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

		// Token: 0x060014CA RID: 5322 RVA: 0x00022940 File Offset: 0x00020B40
		public virtual ReportDocument CreateReport()
		{
			return new tiepdon_PhieuKCB_BHYT_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x060014CB RID: 5323 RVA: 0x00022968 File Offset: 0x00020B68
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
