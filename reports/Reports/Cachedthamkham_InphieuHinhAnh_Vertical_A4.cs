using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200002D RID: 45
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuHinhAnh_Vertical_A4 : Component, ICachedReport
	{
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x000069B4 File Offset: 0x00004BB4
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x000069C7 File Offset: 0x00004BC7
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

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x000069CC File Offset: 0x00004BCC
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x000069DF File Offset: 0x00004BDF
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

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x000069E4 File Offset: 0x00004BE4
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x000069FB File Offset: 0x00004BFB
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

		// Token: 0x060002DA RID: 730 RVA: 0x00006A00 File Offset: 0x00004C00
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuHinhAnh_Vertical_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00006A28 File Offset: 0x00004C28
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
