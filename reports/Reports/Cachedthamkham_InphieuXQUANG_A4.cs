using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200001F RID: 31
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuXQUANG_A4 : Component, ICachedReport
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00005220 File Offset: 0x00003420
		// (set) Token: 0x060001EC RID: 492 RVA: 0x00005233 File Offset: 0x00003433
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060001ED RID: 493 RVA: 0x00005238 File Offset: 0x00003438
		// (set) Token: 0x060001EE RID: 494 RVA: 0x0000524B File Offset: 0x0000344B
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

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060001EF RID: 495 RVA: 0x00005250 File Offset: 0x00003450
		// (set) Token: 0x060001F0 RID: 496 RVA: 0x00005267 File Offset: 0x00003467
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

		// Token: 0x060001F1 RID: 497 RVA: 0x0000526C File Offset: 0x0000346C
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuXQUANG_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00005294 File Offset: 0x00003494
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
