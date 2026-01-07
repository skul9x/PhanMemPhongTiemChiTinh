using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000029 RID: 41
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuHinhAnh_A4_doc : Component, ICachedReport
	{
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000296 RID: 662 RVA: 0x0000639C File Offset: 0x0000459C
		// (set) Token: 0x06000297 RID: 663 RVA: 0x000063AF File Offset: 0x000045AF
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

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000298 RID: 664 RVA: 0x000063B4 File Offset: 0x000045B4
		// (set) Token: 0x06000299 RID: 665 RVA: 0x000063C7 File Offset: 0x000045C7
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

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600029A RID: 666 RVA: 0x000063CC File Offset: 0x000045CC
		// (set) Token: 0x0600029B RID: 667 RVA: 0x000063E3 File Offset: 0x000045E3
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

		// Token: 0x0600029C RID: 668 RVA: 0x000063E8 File Offset: 0x000045E8
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuHinhAnh_A4_doc
			{
				Site = this.Site
			};
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00006410 File Offset: 0x00004610
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
