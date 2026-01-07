using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000017 RID: 23
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedbaocao_doanhthuphongkham_tonghop : Component, ICachedReport
	{
		// Token: 0x17000104 RID: 260
		// (get) Token: 0x0600016D RID: 365 RVA: 0x000045A8 File Offset: 0x000027A8
		// (set) Token: 0x0600016E RID: 366 RVA: 0x000045BB File Offset: 0x000027BB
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

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600016F RID: 367 RVA: 0x000045C0 File Offset: 0x000027C0
		// (set) Token: 0x06000170 RID: 368 RVA: 0x000045D3 File Offset: 0x000027D3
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

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000171 RID: 369 RVA: 0x000045D8 File Offset: 0x000027D8
		// (set) Token: 0x06000172 RID: 370 RVA: 0x000045EF File Offset: 0x000027EF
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

		// Token: 0x06000173 RID: 371 RVA: 0x000045F4 File Offset: 0x000027F4
		public virtual ReportDocument CreateReport()
		{
			return new baocao_doanhthuphongkham_tonghop
			{
				Site = this.Site
			};
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000461C File Offset: 0x0000281C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
