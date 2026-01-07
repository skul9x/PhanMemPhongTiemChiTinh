using System;
using System.ComponentModel;
using System.Drawing;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000159 RID: 345
	[ToolboxBitmap(typeof(ExportOptions), "report.bmp")]
	public class Cachedthuoc_YHHQInDSGiaTheoDoiTuong : Component, ICachedReport
	{
		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x0600148F RID: 5263 RVA: 0x00022420 File Offset: 0x00020620
		// (set) Token: 0x06001490 RID: 5264 RVA: 0x00022433 File Offset: 0x00020633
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

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x06001491 RID: 5265 RVA: 0x00022438 File Offset: 0x00020638
		// (set) Token: 0x06001492 RID: 5266 RVA: 0x0002244B File Offset: 0x0002064B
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

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x00022450 File Offset: 0x00020650
		// (set) Token: 0x06001494 RID: 5268 RVA: 0x00022467 File Offset: 0x00020667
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

		// Token: 0x06001495 RID: 5269 RVA: 0x0002246C File Offset: 0x0002066C
		public virtual ReportDocument CreateReport()
		{
			return new thuoc_YHHQInDSGiaTheoDoiTuong
			{
				Site = this.Site
			};
		}

		// Token: 0x06001496 RID: 5270 RVA: 0x00022494 File Offset: 0x00020694
		public virtual string GetCustomizedCacheKey(RequestContext request)
		{
			return null;
		}
	}
}
