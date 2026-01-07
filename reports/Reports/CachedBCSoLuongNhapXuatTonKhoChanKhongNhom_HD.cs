using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200006D RID: 109
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class CachedBCSoLuongNhapXuatTonKhoChanKhongNhom_HD : Component, ICachedReport
	{
		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x060006D2 RID: 1746 RVA: 0x0000D06C File Offset: 0x0000B26C
		// (set) Token: 0x060006D3 RID: 1747 RVA: 0x0000D07F File Offset: 0x0000B27F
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

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0000D084 File Offset: 0x0000B284
		// (set) Token: 0x060006D5 RID: 1749 RVA: 0x0000D097 File Offset: 0x0000B297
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

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0000D09C File Offset: 0x0000B29C
		// (set) Token: 0x060006D7 RID: 1751 RVA: 0x0000D0B3 File Offset: 0x0000B2B3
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

		// Token: 0x060006D8 RID: 1752 RVA: 0x0000D0B8 File Offset: 0x0000B2B8
		public virtual ReportDocument CreateReport()
		{
			return new BCSoLuongNhapXuatTonKhoChanKhongNhom_HD
			{
				Site = this.Site
			};
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0000D0E0 File Offset: 0x0000B2E0
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
