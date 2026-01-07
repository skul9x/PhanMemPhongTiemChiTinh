using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200008D RID: 141
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedCRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI1 : Component, ICachedReport
	{
		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x060008E4 RID: 2276 RVA: 0x000105F4 File Offset: 0x0000E7F4
		// (set) Token: 0x060008E5 RID: 2277 RVA: 0x00010607 File Offset: 0x0000E807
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

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x060008E6 RID: 2278 RVA: 0x0001060C File Offset: 0x0000E80C
		// (set) Token: 0x060008E7 RID: 2279 RVA: 0x0001061F File Offset: 0x0000E81F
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

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x00010624 File Offset: 0x0000E824
		// (set) Token: 0x060008E9 RID: 2281 RVA: 0x0001063B File Offset: 0x0000E83B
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

		// Token: 0x060008EA RID: 2282 RVA: 0x00010640 File Offset: 0x0000E840
		public virtual ReportDocument CreateReport()
		{
			return new CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI1
			{
				Site = this.Site
			};
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x00010668 File Offset: 0x0000E868
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
