using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200015B RID: 347
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_YHHQInDSThuocTheoDoiTuong : Component, ICachedReport
	{
		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060014A9 RID: 5289 RVA: 0x00022678 File Offset: 0x00020878
		// (set) Token: 0x060014AA RID: 5290 RVA: 0x0002268B File Offset: 0x0002088B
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

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060014AB RID: 5291 RVA: 0x00022690 File Offset: 0x00020890
		// (set) Token: 0x060014AC RID: 5292 RVA: 0x000226A3 File Offset: 0x000208A3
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

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060014AD RID: 5293 RVA: 0x000226A8 File Offset: 0x000208A8
		// (set) Token: 0x060014AE RID: 5294 RVA: 0x000226BF File Offset: 0x000208BF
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

		// Token: 0x060014AF RID: 5295 RVA: 0x000226C4 File Offset: 0x000208C4
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_YHHQInDSThuocTheoDoiTuong
			{
				Site = this.Site
			};
		}

		// Token: 0x060014B0 RID: 5296 RVA: 0x000226EC File Offset: 0x000208EC
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
