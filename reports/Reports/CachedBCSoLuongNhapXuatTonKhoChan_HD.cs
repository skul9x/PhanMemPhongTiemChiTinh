using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200006F RID: 111
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBCSoLuongNhapXuatTonKhoChan_HD : Component, ICachedReport
	{
		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x0000D39C File Offset: 0x0000B59C
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x0000D3AF File Offset: 0x0000B5AF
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

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x0000D3B4 File Offset: 0x0000B5B4
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0000D3C7 File Offset: 0x0000B5C7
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

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0000D3CC File Offset: 0x0000B5CC
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0000D3E3 File Offset: 0x0000B5E3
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

		// Token: 0x060006F8 RID: 1784 RVA: 0x0000D3E8 File Offset: 0x0000B5E8
		public virtual ReportDocument CreateReport()
		{
			return new BCSoLuongNhapXuatTonKhoChan_HD
			{
				Site = this.Site
			};
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0000D410 File Offset: 0x0000B610
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
