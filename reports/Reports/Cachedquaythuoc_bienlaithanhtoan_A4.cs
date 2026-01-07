using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000025 RID: 37
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedquaythuoc_bienlaithanhtoan_A4 : Component, ICachedReport
	{
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00005C88 File Offset: 0x00003E88
		// (set) Token: 0x06000252 RID: 594 RVA: 0x00005C9B File Offset: 0x00003E9B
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00005CA0 File Offset: 0x00003EA0
		// (set) Token: 0x06000254 RID: 596 RVA: 0x00005CB3 File Offset: 0x00003EB3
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

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00005CB8 File Offset: 0x00003EB8
		// (set) Token: 0x06000256 RID: 598 RVA: 0x00005CCF File Offset: 0x00003ECF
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

		// Token: 0x06000257 RID: 599 RVA: 0x00005CD4 File Offset: 0x00003ED4
		public virtual ReportDocument CreateReport()
		{
			return new quaythuoc_bienlaithanhtoan_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00005CFC File Offset: 0x00003EFC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
