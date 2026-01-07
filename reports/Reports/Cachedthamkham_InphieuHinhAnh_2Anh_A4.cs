using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200002B RID: 43
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuHinhAnh_2Anh_A4 : Component, ICachedReport
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x000066A8 File Offset: 0x000048A8
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x000066BB File Offset: 0x000048BB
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

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000066C0 File Offset: 0x000048C0
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x000066D3 File Offset: 0x000048D3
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

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x000066D8 File Offset: 0x000048D8
		// (set) Token: 0x060002BA RID: 698 RVA: 0x000066EF File Offset: 0x000048EF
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

		// Token: 0x060002BB RID: 699 RVA: 0x000066F4 File Offset: 0x000048F4
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuHinhAnh_2Anh_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000671C File Offset: 0x0000491C
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
