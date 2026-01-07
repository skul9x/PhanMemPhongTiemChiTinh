using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200002F RID: 47
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthamkham_InphieuHinhAnh_A4 : Component, ICachedReport
	{
		// Token: 0x17000213 RID: 531
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00006CE4 File Offset: 0x00004EE4
		// (set) Token: 0x060002F5 RID: 757 RVA: 0x00006CF7 File Offset: 0x00004EF7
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

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00006CFC File Offset: 0x00004EFC
		// (set) Token: 0x060002F7 RID: 759 RVA: 0x00006D0F File Offset: 0x00004F0F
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

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x00006D14 File Offset: 0x00004F14
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x00006D2B File Offset: 0x00004F2B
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

		// Token: 0x060002FA RID: 762 RVA: 0x00006D30 File Offset: 0x00004F30
		public virtual ReportDocument CreateReport()
		{
			return new thamkham_InphieuHinhAnh_A4
			{
				Site = this.Site
			};
		}

		// Token: 0x060002FB RID: 763 RVA: 0x00006D58 File Offset: 0x00004F58
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
